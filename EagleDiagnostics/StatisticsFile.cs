using System.Buffers.Binary;
using System.Text;

namespace EagleDiagnostics.StatisticsEditor
{
    /// <summary>One recorded sample: a timestamp and one or more float64 data points.</summary>
    public sealed class StatisticsEntry(uint tag, uint timestamp, double[] values)
    {
        /// <summary>First 4 bytes of every entry; derived from the block UUID (data2 &lt;&lt; 16 | data3). Kept as read.</summary>
        public uint Tag { get; } = tag;

        /// <summary>Seconds since the Loxone epoch (2009-01-01 00:00:00).</summary>
        public uint Timestamp { get; set; } = timestamp;

        public double[] Values { get; } = values;

        public DateTime Time => StatisticsFile.LoxoneEpoch.AddSeconds(Timestamp);
    }

    /// <summary>
    /// Decoder/encoder for Loxone Miniserver statistics files (stats/&lt;uuid&gt;.&lt;yyyyMM&gt;).
    ///
    /// Layout (all little endian):
    ///   File header, 32 bytes
    ///     u32  flags/count  - bit 31 set, low bits = number of data points per entry
    ///     u32  unknown      - preserved untouched
    ///     u32  name length  - length of the UTF-8 name that follows
    ///     20 B name         - UTF-8, zero padded
    ///   Entries, repeated until end of file, each 8 + 8 * count bytes
    ///     u32  tag          - identical for every entry (from the block UUID)
    ///     u32  timestamp    - seconds since 2009-01-01 (Loxone epoch)
    ///     f64[count]        - data points
    /// </summary>
    public sealed class StatisticsFile
    {
        public const int HeaderSize = 32;
        private const int NameOffset = 12;
        private const int NameCapacity = HeaderSize - NameOffset;
        private const int MaxDataPoints = 1024;

        public static readonly DateTime LoxoneEpoch = new(2009, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        /// <summary>The raw 32 byte file header, written back unchanged.</summary>
        public byte[] Header { get; }

        public int DataPointCount { get; }

        public List<StatisticsEntry> Entries { get; } = [];

        public string Name
        {
            get
            {
                uint len = BinaryPrimitives.ReadUInt32LittleEndian(Header.AsSpan(8));
                return Encoding.UTF8.GetString(Header, NameOffset, (int)Math.Min(len, NameCapacity));
            }
        }

        private StatisticsFile(byte[] header, int dataPointCount)
        {
            Header = header;
            DataPointCount = dataPointCount;
        }

        public static uint ToLoxoneSeconds(DateTime time) => checked((uint)(time - LoxoneEpoch).TotalSeconds);

        public static StatisticsFile Parse(byte[] data)
        {
            if (data.Length < HeaderSize)
                throw new InvalidDataException("File is too short to be a statistics file.");

            uint flags = BinaryPrimitives.ReadUInt32LittleEndian(data);
            int count = (int)(flags & 0x7FFFFFFF);
            if ((flags & 0x80000000) == 0 || count < 1 || count > MaxDataPoints)
                throw new InvalidDataException($"Unrecognised statistics header (0x{flags:X8}).");

            int entrySize = 8 + 8 * count;
            if ((data.Length - HeaderSize) % entrySize != 0)
                throw new InvalidDataException(
                    $"File size does not match {count} data point(s) per entry ({entrySize} bytes per entry).");

            var file = new StatisticsFile(data[..HeaderSize], count);
            for (int o = HeaderSize; o < data.Length; o += entrySize)
            {
                var values = new double[count];
                for (int i = 0; i < count; i++)
                    values[i] = BitConverter.ToDouble(data, o + 8 + i * 8);
                file.Entries.Add(new StatisticsEntry(
                    BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(o)),
                    BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(o + 4)),
                    values));
            }
            return file;
        }

        public byte[] Serialize()
        {
            int entrySize = 8 + 8 * DataPointCount;
            byte[] data = new byte[HeaderSize + Entries.Count * entrySize];
            Header.CopyTo(data, 0);
            int o = HeaderSize;
            foreach (var e in Entries)
            {
                BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(o), e.Tag);
                BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(o + 4), e.Timestamp);
                for (int i = 0; i < DataPointCount; i++)
                    BinaryPrimitives.WriteDoubleLittleEndian(data.AsSpan(o + 8 + i * 8), e.Values[i]);
                o += entrySize;
            }
            return data;
        }
    }
}
