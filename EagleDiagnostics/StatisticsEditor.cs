using System.Globalization;
using System.Text;

namespace EagleDiagnostics.StatisticsEditor
{
    public partial class StatisticsEditorForm : Form
    {
        private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private StatisticsFile? file;
        private string? currentPath;
        private bool dirty;
        private int firstValueColumn;

        public StatisticsEditorForm()
        {
            InitializeComponent();
            firstValueColumn = grid.Columns.Count;
        }

        private static string FormatValue(double v) => v.ToString("R", Inv);

        private static bool TryParseValue(string text, out double value)
        {
            // Accept both "1,5" and "1.5".
            text = text.Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float, Inv, out value) && double.IsFinite(value);
        }

        #region Open / Save

        private void BtnOpen_Click(object? sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges()) return;
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
                LoadFile(openFileDialog.FileName);
        }

        private void LoadFile(string path)
        {
            try
            {
                var parsed = StatisticsFile.Parse(File.ReadAllBytes(path));
                file = parsed;
                currentPath = path;
                lblFile.Text = path;

                while (grid.Columns.Count > firstValueColumn)
                    grid.Columns.RemoveAt(grid.Columns.Count - 1);
                for (int i = 0; i < parsed.DataPointCount; i++)
                {
                    grid.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = $"colValue{i + 1}",
                        HeaderText = parsed.DataPointCount == 1 ? "Value" : $"Value {i + 1}",
                        Width = 130,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    });
                }

                btnExport.Enabled = btnSaveAs.Enabled = true;
                txtFilter.Text = "";
                RefreshGrid();
                SetDirty(false);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e) => Save();

        private void BtnSaveAs_Click(object? sender, EventArgs e) => SaveAs();

        private bool Save() => currentPath == null ? SaveAs() : SaveTo(currentPath);

        private bool SaveAs()
        {
            if (currentPath != null)
            {
                saveBinaryDialog.InitialDirectory = Path.GetDirectoryName(currentPath);
                saveBinaryDialog.FileName = Path.GetFileName(currentPath);
            }
            return saveBinaryDialog.ShowDialog(this) == DialogResult.OK && SaveTo(saveBinaryDialog.FileName);
        }

        private bool SaveTo(string path)
        {
            try
            {
                if (file == null || !CommitPendingEdit()) return false;
                byte[] data = file.Serialize();

                // Keep a backup of the file being overwritten - these are device statistics.
                if (File.Exists(path) && !File.Exists(path + ".bak"))
                    File.Copy(path, path + ".bak");
                File.WriteAllBytes(path, data);

                currentPath = path;
                lblFile.Text = path;
                SetDirty(false);
                lblInfo.Text = $"Saved {data.Length} bytes";
                return true;
            }
            catch (Exception ex)
            {
                ShowError(ex);
                return false;
            }
        }

        private bool CommitPendingEdit() => !grid.IsCurrentCellInEditMode || grid.EndEdit();

        #endregion

        #region Dirty tracking

        private void SetDirty(bool value)
        {
            dirty = value;
            btnSave.Enabled = file != null && value;
            string name = currentPath == null ? "" : $" - {Path.GetFileName(currentPath)}";
            Text = $"Statistics Editor{name}{(dirty ? " *" : "")}";
        }

        private bool ConfirmDiscardChanges()
        {
            if (!dirty) return true;
            var result = MessageBox.Show(this, "Save changes to the statistics file?", "Statistics Editor",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            return result switch
            {
                DialogResult.Yes => Save(),
                DialogResult.No => true,
                _ => false
            };
        }

        private void StatisticsEditorForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscardChanges()) e.Cancel = true;
        }

        private void StatisticsEditorForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S && btnSave.Enabled)
            {
                Save();
                e.Handled = true;
            }
        }

        #endregion

        #region Grid

        private void Grid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex < firstValueColumn) return;
            if (TryParseValue(e.FormattedValue?.ToString() ?? "", out _))
            {
                grid.Rows[e.RowIndex].ErrorText = "";
            }
            else
            {
                e.Cancel = true;
                grid.Rows[e.RowIndex].ErrorText = "Enter a number, e.g. 0.0165";
            }
        }

        private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < firstValueColumn) return;
            if (grid.Rows[e.RowIndex].Tag is not StatisticsEntry entry) return;
            var cell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (!TryParseValue(cell.Value?.ToString() ?? "", out double v)) return;

            int i = e.ColumnIndex - firstValueColumn;
            if (BitConverter.DoubleToInt64Bits(v) != BitConverter.DoubleToInt64Bits(entry.Values[i]))
            {
                if (btnEnergyMode.Checked)
                {
                    if (!ApplyEnergyEdit(entry, i, v))
                    {
                        cell.Value = FormatValue(entry.Values[i]);
                        return;
                    }
                    RefreshDisplayedValues();
                }
                else
                {
                    entry.Values[i] = v;
                }
                SetDirty(true);
            }
            cell.Value = FormatValue(entry.Values[i]);
        }

        /// <summary>
        /// Energy (cumulative) statistics must keep increasing, so changing one entry shifts all
        /// following entries of the same data point: X[n] = X[n] - X[old] + X[new].
        /// Returns false (and changes nothing) if the new value would be lower than the previous entry.
        /// </summary>
        private bool ApplyEnergyEdit(StatisticsEntry entry, int dataPoint, double newValue)
        {
            if (file == null) return false;
            int index = file.Entries.IndexOf(entry);
            if (index < 0) return false;

            if (index > 0 && newValue < file.Entries[index - 1].Values[dataPoint])
            {
                MessageBox.Show(this,
                    $"Energy values must not decrease. The previous entry is {FormatValue(file.Entries[index - 1].Values[dataPoint])}.",
                    "Statistics Editor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            double old = entry.Values[dataPoint];
            int affected = file.Entries.Count - index - 1;
            if (affected > 0 && MessageBox.Show(this,
                    $"Changing {FormatValue(old)} to {FormatValue(newValue)} will also shift the {affected} following entr{(affected == 1 ? "y" : "ies")} by {FormatValue(newValue - old)}.\n\nContinue?",
                    "Energy mode", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            // Decimal arithmetic avoids binary rounding artefacts (110.00000000000001 and similar):
            // doubles convert to decimal at 15 significant digits, the shift is then exact.
            // Fall back to double only for values decimal cannot represent.
            decimal oldD = 0, newD = 0;
            bool useDecimal = TryToDecimal(old, out oldD) && TryToDecimal(newValue, out newD);
            decimal delta = useDecimal ? newD - oldD : 0;

            var shifted = new double[affected];
            for (int n = 0; n < affected; n++)
            {
                double x = file.Entries[index + 1 + n].Values[dataPoint];
                shifted[n] = useDecimal && TryToDecimal(x, out decimal xd) && TryToDouble(xd + delta, out double r)
                    ? r
                    : x - old + newValue;
            }

            // Only write once every row has been calculated, so a failure leaves the data untouched.
            for (int n = 0; n < affected; n++)
                file.Entries[index + 1 + n].Values[dataPoint] = shifted[n];
            entry.Values[dataPoint] = newValue;
            return true;
        }

        private static bool TryToDecimal(double d, out decimal result)
        {
            result = 0;
            if (!double.IsFinite(d) || Math.Abs(d) > 1e27) return false;
            result = (decimal)d;
            return true;
        }

        private static bool TryToDouble(decimal d, out double result)
        {
            result = (double)d;
            return double.IsFinite(result);
        }

        private void RefreshDisplayedValues()
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Tag is not StatisticsEntry en) continue;
                for (int i = 0; i < en.Values.Length; i++)
                    row.Cells[firstValueColumn + i].Value = FormatValue(en.Values[i]);
            }
        }

        private void TxtFilter_TextChanged(object? sender, EventArgs e) => RefreshGrid();

        private void RefreshGrid()
        {
            grid.Rows.Clear();
            if (file == null) return;

            string filter = txtFilter.Text.Trim();
            int shown = 0;
            grid.SuspendLayout();
            for (int n = 0; n < file.Entries.Count; n++)
            {
                var entry = file.Entries[n];
                var cells = new object[firstValueColumn + file.DataPointCount];
                cells[0] = n + 1;
                cells[1] = entry.Time.ToString(TimeFormat, Inv);
                for (int i = 0; i < file.DataPointCount; i++)
                    cells[firstValueColumn + i] = FormatValue(entry.Values[i]);

                if (filter.Length > 0 && !cells.Skip(1).Any(c => c.ToString()!.Contains(filter, StringComparison.OrdinalIgnoreCase)))
                    continue;

                int row = grid.Rows.Add(cells);
                grid.Rows[row].Tag = entry; // edits go straight to the underlying entry, even when filtered
                shown++;
            }
            grid.ResumeLayout();
            lblInfo.Text = $"{file.Name} | {file.DataPointCount} data point(s) | {shown} / {file.Entries.Count} entries";
        }

        #endregion

        #region CSV export

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (file == null || saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                var sb = new StringBuilder("Timestamp");
                for (int i = 1; i <= file.DataPointCount; i++) sb.Append($",Value {i}");
                sb.Append("\r\n");
                foreach (var entry in file.Entries)
                {
                    sb.Append(entry.Time.ToString(TimeFormat, Inv));
                    foreach (double v in entry.Values) sb.Append(',').Append(FormatValue(v));
                    sb.Append("\r\n");
                }
                File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion

        private void ShowError(Exception ex) =>
            MessageBox.Show(this, ex.Message, "Statistics Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
