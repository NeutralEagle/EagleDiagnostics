namespace EagleDiagnostics.StatisticsEditor
{
    partial class StatisticsEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            toolStrip = new ToolStrip();
            btnOpen = new ToolStripButton();
            btnSave = new ToolStripButton();
            btnSaveAs = new ToolStripButton();
            btnExport = new ToolStripButton();
            btnEnergyMode = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblFilter = new ToolStripLabel();
            txtFilter = new ToolStripTextBox();
            grid = new DataGridView();
            colIndex = new DataGridViewTextBoxColumn();
            colTimestamp = new DataGridViewTextBoxColumn();
            statusStrip = new StatusStrip();
            lblFile = new ToolStripStatusLabel();
            lblInfo = new ToolStripStatusLabel();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            saveBinaryDialog = new SaveFileDialog();
            toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip
            //
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Items.AddRange(new ToolStripItem[] { btnOpen, btnSave, btnSaveAs, btnExport, btnEnergyMode, toolStripSeparator1, lblFilter, txtFilter });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(900, 25);
            toolStrip.TabIndex = 0;
            //
            // btnOpen
            //
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpen.Name = "btnOpen";
            btnOpen.Text = "Open...";
            btnOpen.Click += BtnOpen_Click;
            //
            // btnSave
            //
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSave.Enabled = false;
            btnSave.Name = "btnSave";
            btnSave.Text = "Save";
            btnSave.ToolTipText = "Write changes back to the binary file (Ctrl+S). A .bak copy is made first.";
            btnSave.Click += BtnSave_Click;
            //
            // btnSaveAs
            //
            btnSaveAs.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSaveAs.Enabled = false;
            btnSaveAs.Name = "btnSaveAs";
            btnSaveAs.Text = "Save As...";
            btnSaveAs.Click += BtnSaveAs_Click;
            //
            // btnExport
            //
            btnExport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnExport.Enabled = false;
            btnExport.Name = "btnExport";
            btnExport.Text = "Export CSV...";
            btnExport.Click += BtnExport_Click;
            //
            // btnEnergyMode
            //
            btnEnergyMode.CheckOnClick = true;
            btnEnergyMode.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEnergyMode.Name = "btnEnergyMode";
            btnEnergyMode.Text = "Energy mode";
            btnEnergyMode.ToolTipText = "For cumulative (always increasing) energy statistics: changing a value shifts the same column in all following rows by the same difference.";
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            //
            // lblFilter
            //
            lblFilter.Name = "lblFilter";
            lblFilter.Text = "Filter:";
            //
            // txtFilter
            //
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(200, 25);
            txtFilter.TextChanged += TxtFilter_TextChanged;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToOrderColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.Columns.AddRange(new DataGridViewColumn[] { colIndex, colTimestamp });
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(0, 25);
            grid.Name = "grid";
            grid.ReadOnly = false;
            grid.CellEndEdit += Grid_CellEndEdit;
            grid.CellValidating += Grid_CellValidating;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.TabIndex = 1;
            //
            // colIndex
            //
            colIndex.HeaderText = "#";
            colIndex.Name = "colIndex";
            colIndex.ReadOnly = true;
            colIndex.Width = 60;
            //
            // colTimestamp
            //
            colTimestamp.HeaderText = "Timestamp";
            colTimestamp.Name = "colTimestamp";
            colTimestamp.ReadOnly = true;
            colTimestamp.Width = 150;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblFile, lblInfo });
            statusStrip.Location = new Point(0, 478);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(900, 22);
            statusStrip.TabIndex = 2;
            //
            // lblFile
            //
            lblFile.Name = "lblFile";
            lblFile.Text = "No file loaded";
            //
            // lblInfo
            //
            lblInfo.Name = "lblInfo";
            lblInfo.Spring = true;
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            //
            // openFileDialog
            //
            openFileDialog.Filter = "All files (*.*)|*.*";
            openFileDialog.Title = "Open statistics file";
            //
            // saveFileDialog
            //
            saveFileDialog.Filter = "CSV file (*.csv)|*.csv";
            saveFileDialog.Title = "Export statistics";
            //
            // saveBinaryDialog
            //
            saveBinaryDialog.Filter = "All files (*.*)|*.*";
            saveBinaryDialog.Title = "Save statistics file";
            //
            // StatisticsEditorForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(grid);
            Controls.Add(toolStrip);
            Controls.Add(statusStrip);
            Name = "StatisticsEditorForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Statistics Editor";
            KeyPreview = true;
            KeyDown += StatisticsEditorForm_KeyDown;
            FormClosing += StatisticsEditorForm_FormClosing;
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton btnOpen;
        private ToolStripButton btnSave;
        private ToolStripButton btnSaveAs;
        private ToolStripButton btnExport;
        private ToolStripButton btnEnergyMode;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblFilter;
        private ToolStripTextBox txtFilter;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colIndex;
        private DataGridViewTextBoxColumn colTimestamp;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblFile;
        private ToolStripStatusLabel lblInfo;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private SaveFileDialog saveBinaryDialog;
    }
}
