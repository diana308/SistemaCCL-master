namespace F.Text.Excel.Core.Binary12Format
{
    using System;

    internal class XlsbWorksheet
    {
        private XlsbDimension _dimension;
        private int _id;
        private string _Name;

        public XlsbWorksheet(string name, int id)
        {
            this._Name = name;
            this._id = id;
        }

        public int ColumnsCount
        {
            get
            {
                if (this._dimension != null)
                {
                    return ((this._dimension.LastCol - this._dimension.FirstCol) + 1);
                }
                return -1;
            }
        }

        public XlsbDimension Dimension
        {
            get
            {
                return this._dimension;
            }
            set
            {
                this._dimension = value;
            }
        }

        public int Id
        {
            get
            {
                return this._id;
            }
        }

        public string Name
        {
            get
            {
                return this._Name;
            }
        }

        public int RowsCount
        {
            get
            {
                if (this._dimension != null)
                {
                    return ((this._dimension.LastRow - this._dimension.FirstRow) + 1);
                }
                return -1;
            }
        }
    }
}

