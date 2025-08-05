namespace F.Text.Excel.Core.Binary12Format
{
    using System;
    using System.Collections.Generic;

    internal class XlsbStyles
    {
        private List<XlsbXf> _cellXfs = new List<XlsbXf>();
        private List<XlsbNumFmt> _NumFmts = new List<XlsbNumFmt>();

        public List<XlsbXf> CellXfs
        {
            get
            {
                return this._cellXfs;
            }
            set
            {
                this._cellXfs = value;
            }
        }

        public List<XlsbNumFmt> NumFmts
        {
            get
            {
                return this._NumFmts;
            }
            set
            {
                this._NumFmts = value;
            }
        }
    }
}

