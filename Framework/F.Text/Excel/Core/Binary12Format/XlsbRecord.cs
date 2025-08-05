namespace F.Text.Excel.Core.Binary12Format
{
    using System;
    using System.IO;

    internal class XlsbRecord
    {
        protected byte[] _bytes;
        protected int _offset;

        protected XlsbRecord(byte[] bytes) : this(bytes, 0)
        {
        }

        protected XlsbRecord(byte[] bytes, uint offset)
        {
            if ((bytes.Length - offset) < 4L)
            {
                throw new ArgumentException("Error: Buffer size is less than minimum BIFF record size.");
            }
            this._bytes = bytes;
            this._offset = 4 + ((int) offset);
        }

        private static BIFF12 GetID(byte[] bytes, int offset)
        {
            BitConverter.ToUInt16(bytes, offset - 4);
            BIFF12 rOW = BIFF12.ROW;
            uint num = 0;
            if (offset >= bytes.Length)
            {
                return rOW;
            }
            byte num2 = bytes[offset++];
            num = num2;
            if (((num2 & 0x80) <= 0) || (offset >= bytes.Length))
            {
                return rOW;
            }
            byte num3 = bytes[offset++];
            num = ((uint) (num3 << 8)) | num;
            if ((num3 & 0x80) == 0)
            {
                return (BIFF12) num3;
            }
            if (offset >= bytes.Length)
            {
                return BIFF12.ROW;
            }
            byte num4 = bytes[offset++];
            num = ((uint) (num4 << 0x10)) | num;
            if ((num4 & 0x80) == 0)
            {
                return (BIFF12) num4;
            }
            if (offset >= bytes.Length)
            {
                return BIFF12.ROW;
            }
            byte num5 = bytes[offset++];
            num = ((uint) (num5 << 0x18)) | num;
            return (BIFF12) num5;
        }

        public uint GetLength()
        {
            uint num = 0;
            if (this._offset >= this._bytes.Length)
            {
                return 0;
            }
            byte num2 = this._bytes[this._offset++];
            num = (uint) (num2 & 0x7f);
            if ((num2 & 0x80) == 0)
            {
                return num;
            }
            if (this._offset >= this._bytes.Length)
            {
                return 0;
            }
            byte num3 = this._bytes[this._offset++];
            num = ((uint) ((num3 & 0x7f) << 7)) | num;
            if ((num3 & 0x80) == 0)
            {
                return num;
            }
            if (this._offset >= this._bytes.Length)
            {
                return 0;
            }
            byte num4 = this._bytes[this._offset++];
            num = ((uint) ((num4 & 0x7f) << 14)) | num;
            if ((num4 & 0x80) == 0)
            {
                return num;
            }
            if (this._offset >= this._bytes.Length)
            {
                return 0;
            }
            byte num5 = this._bytes[this._offset++];
            return (((uint) ((num5 & 0x7f) << 0x15)) | num);
        }

        public static XlsbRecord GetRecord(byte[] bytes, uint offset)
        {
            return new XlsbRecord(bytes, offset);
        }

        public byte ReadByte(int offset)
        {
            Buffer.GetByte(this._bytes, this._offset + offset);
            return this._bytes[this._offset + offset];
        }

        public double ReadDouble(int offset)
        {
            double num = 0.0;
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                for (uint i = 0; i < 8; i++)
                {
                    writer.Write(this._bytes[(int) ((IntPtr) ((offset + this._offset) + i))]);
                }
                stream.Seek(0L, SeekOrigin.Begin);
                BinaryReader reader = new BinaryReader(stream);
                num = reader.ReadDouble();
                reader.Close();
                writer.Close();
            }
            BitConverter.ToDouble(this._bytes, this._offset + offset);
            return num;
        }

        public double ReadFloat(int offset)
        {
            double num = 0.0;
            int num2 = this.ReadUInt32(this._offset + offset);
            if ((num2 & 2) != 0)
            {
                num = num2 >> 2;
            }
            else
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    BinaryWriter writer = new BinaryWriter(stream);
                    writer.Write(0);
                    writer.Write((int) (num2 & -4));
                    stream.Seek(0L, SeekOrigin.Begin);
                    BinaryReader reader = new BinaryReader(stream);
                    num = reader.ReadDouble();
                    reader.Close();
                    writer.Close();
                }
            }
            if ((num2 & 1) != 0)
            {
                num /= 100.0;
            }
            BitConverter.ToSingle(this._bytes, this._offset + offset);
            return num;
        }

        public string ReadString(int offset, int len)
        {
            throw new NotImplementedException();
        }

        public ushort ReadUInt16(int offset)
        {
            BitConverter.ToUInt16(this._bytes, this._offset + offset);
            ushort num = (ushort) (this._bytes[(this._offset + offset) + 1] << 8);
            return (ushort) (num + this._bytes[this._offset + offset]);
        }

        public int ReadUInt32(int offset)
        {
            BitConverter.ToUInt32(this._bytes, this._offset + offset);
            uint num = (uint) ((((this._bytes[(this._offset + offset) + 3] << 0x18) + (this._bytes[(this._offset + offset) + 2] << 0x10)) + (this._bytes[(this._offset + offset) + 1] << 8)) + this._bytes[this._offset + offset]);
            return (int) num;
        }

        internal byte[] Bytes
        {
            get
            {
                return this._bytes;
            }
        }

        public BIFF12 ID
        {
            get
            {
                return GetID(this._bytes, this._offset);
            }
        }

        internal int Offset
        {
            get
            {
                return (this._offset - 4);
            }
        }

        public ushort RecordSize
        {
            get
            {
                return BitConverter.ToUInt16(this._bytes, this._offset - 2);
            }
        }

        public int Size
        {
            get
            {
                return (4 + this.RecordSize);
            }
        }
    }
}

