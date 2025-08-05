namespace F.Text.Excel.Core.Binary12Format
{
    using Excel.Core.OpenXmlFormat;
    using System;

    internal class XlsbXf : XlsxXf
    {
        public XlsbXf(int id, int numFmtId, string applyNumberFormat) : base(id, numFmtId, applyNumberFormat)
        {
        }
    }
}

