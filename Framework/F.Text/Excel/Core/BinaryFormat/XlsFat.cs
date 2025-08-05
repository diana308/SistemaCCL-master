namespace F.Text.Excel.Core.BinaryFormat
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class XlsFat
    {
        private readonly List<uint> m_fat;
        private readonly XlsHeader m_hdr;
        private readonly int m_sectors;
        private readonly int m_sectors_for_fat;

        public XlsFat(XlsHeader hdr, List<uint> sectors)
        {
            this.m_hdr = hdr;
            this.m_sectors_for_fat = sectors.Count;
            uint num = 0;
            uint num2 = 0;
            int sectorSize = hdr.SectorSize;
            byte[] buffer = new byte[sectorSize];
            Stream fileStream = hdr.FileStream;
            using (MemoryStream stream2 = new MemoryStream(sectorSize * this.m_sectors_for_fat))
            {
                lock (fileStream)
                {
                    for (int j = 0; j < sectors.Count; j++)
                    {
                        num = sectors[j];
                        if ((num2 == 0) || ((num - num2) != 1))
                        {
                            fileStream.Seek((num + 1) * sectorSize, SeekOrigin.Begin);
                        }
                        num2 = num;
                        fileStream.Read(buffer, 0, sectorSize);
                        stream2.Write(buffer, 0, sectorSize);
                    }
                }
                stream2.Seek(0L, SeekOrigin.Begin);
                BinaryReader reader = new BinaryReader(stream2);
                this.m_sectors = ((int) stream2.Length) / 4;
                this.m_fat = new List<uint>(this.m_sectors);
                for (int i = 0; i < this.m_sectors; i++)
                {
                    this.m_fat.Add(reader.ReadUInt32());
                }
                reader.Close();
                stream2.Close();
            }
        }

        public uint GetNextSector(uint sector)
        {
            uint num=0;
            if (this.m_fat.Count <= sector)
            {
                throw new ArgumentException("Error reading as FAT table : There's no such sector in FAT.");
            }
            
                num = this.m_fat[(int)sector];
            
            
            
            switch (num)
            {
                case 0xfffffffd:
                case 0xfffffffc:                    
                    throw new InvalidOperationException("Error reading stream from FAT area.");
            }
            
            
            return num;
        }

        public XlsHeader Header
        {
            get
            {
                return this.m_hdr;
            }
        }

        public int SectorsCount
        {
            get
            {
                return this.m_sectors;
            }
        }

        public int SectorsForFat
        {
            get
            {
                return this.m_sectors_for_fat;
            }
        }
    }
}

