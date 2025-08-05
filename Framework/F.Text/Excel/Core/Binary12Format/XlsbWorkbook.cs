namespace F.Text.Excel.Core.Binary12Format
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class XlsbWorkbook
    {
        private XlsbSST _SST;
        private XlsbStyles _Styles;
        private List<XlsbWorksheet> sheets;

        private XlsbWorkbook()
        {
        }

        public XlsbWorkbook(Stream workbookStream, Stream sharedStringsStream, Stream stylesStream)
        {
            if (workbookStream == null)
            {
                throw new ArgumentNullException();
            }
            this.ReadWorkbook(workbookStream);
            this.ReadSharedStrings(sharedStringsStream);
            this.ReadStyles(stylesStream);
        }

        private void ReadSharedStrings(Stream fileStream)
        {
            if (fileStream != null)
            {
                throw new NotImplementedException();
            }
        }

        private void ReadStyles(Stream fileStream)
        {
            throw new NotImplementedException();
        }

        private void ReadWorkbook(Stream fileStream)
        {
            byte[] bytes = new BinaryReader(fileStream).ReadBytes((int) fileStream.Length);
            uint offset = 0;
            while (offset < bytes.Length)
            {
                XlsbRecord record = XlsbRecord.GetRecord(bytes, offset);
                short iD = 0;
                uint length = 0;
                iD = (short) record.ID;
                length = record.GetLength();
                if ((iD != 0) || (length != 0))
                {
                    offset += length;
                }
            }
        }

        public List<XlsbWorksheet> Sheets
        {
            get
            {
                return this.sheets;
            }
            set
            {
                this.sheets = value;
            }
        }

        public XlsbSST SST
        {
            get
            {
                return this._SST;
            }
        }

        public XlsbStyles Styles
        {
            get
            {
                return this._Styles;
            }
        }
    }
}

