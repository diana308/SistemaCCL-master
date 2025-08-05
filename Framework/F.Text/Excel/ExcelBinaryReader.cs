namespace F.Text.Excel
{
    using Excel.Core.BinaryFormat;
    using Excel.Exceptions;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Text;

    public class ExcelBinaryReader : IExcelDataReader, IDataReader, IDisposable, IDataRecord
    {
        private bool _isFirstRowAsColumnNames;
        private const string BOOK = "Book";
        private const string COLUMN = "Column";
        private bool disposed;
        private bool m_canRead;
        private int m_cellOffset;
        private object[] m_cellsValues;
        private bool m_ConvertOADate;
        private uint[] m_dbCellAddrs;
        private int m_dbCellAddrsIndex;
        private readonly Encoding m_Default_Encoding = Encoding.UTF8;
        private int m_depht;
        private Encoding m_encoding;
        private string m_exceptionMessage;
        private Stream m_file;
        private XlsWorkbookGlobals m_globals;
        private XlsHeader m_hdr;
        private bool m_isClosed;
        private bool m_IsFirstRead;
        private bool m_isValid;
        private int m_maxCol;
        private int m_maxRow;
        private int m_SheetIndex;
        private List<XlsWorksheet> m_sheets;
        private XlsBiffStream m_stream;
        private ushort m_version;
        private DataSet m_workbookData;
        private const string WORKBOOK = "Workbook";

        internal ExcelBinaryReader()
        {
            this.m_encoding = this.m_Default_Encoding;
            this.m_version = 0x600;
            this.m_isValid = true;
            this.m_SheetIndex = -1;
            this.m_IsFirstRead = true;
        }

        public DataSet AsDataSet()
        {
            return this.AsDataSet(false);
        }

        public DataSet AsDataSet(bool convertOADateTime)
        {
            if (!this.m_isValid)
            {
                return null;
            }
            if (!this.m_isClosed)
            {
                this.m_ConvertOADate = convertOADateTime;
                this.m_workbookData = new DataSet();
                for (int i = 0; i < this.ResultsCount; i++)
                {
                    DataTable table = this.readWholeWorkSheet(this.m_sheets[i]);
                    if (table != null)
                    {
                        this.m_workbookData.Tables.Add(table);
                    }
                }
                this.m_file.Close();
                this.m_isClosed = true;
            }
            return this.m_workbookData;
        }

        public void Close()
        {
            this.m_file.Close();
            this.m_isClosed = true;
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    if (this.m_workbookData != null)
                    {
                        this.m_workbookData.Dispose();
                    }
                    if (this.m_sheets != null)
                    {
                        this.m_sheets.Clear();
                    }
                }
                this.m_workbookData = null;
                this.m_sheets = null;
                this.m_stream = null;
                this.m_globals = null;
                this.m_encoding = null;
                this.m_hdr = null;
                this.disposed = true;
            }
        }

        private void fail(string message)
        {
            this.m_exceptionMessage = message;
            this.m_isValid = false;
            this.m_file.Close();
            this.m_isClosed = true;
            this.m_workbookData = null;
            this.m_sheets = null;
            this.m_stream = null;
            this.m_globals = null;
            this.m_encoding = null;
            this.m_hdr = null;
        }

        ~ExcelBinaryReader()
        {
            this.Dispose(false);
        }

        private int findFirstDataCellOffset(int startOffset)
        {
            XlsBiffDbCell cell = (XlsBiffDbCell) this.m_stream.ReadAt(startOffset);
            XlsBiffRow row = null;
            int rowAddress = cell.RowAddress;
            do
            {
                row = this.m_stream.ReadAt(rowAddress) as XlsBiffRow;
                if (row == null)
                {
                    return rowAddress;
                }
                rowAddress += row.Size;
            }
            while (row != null);
            return rowAddress;
        }

        public bool GetBoolean(int i)
        {
            if (this.IsDBNull(i))
            {
                return false;
            }
            return bool.Parse(this.m_cellsValues[i].ToString());
        }

        public byte GetByte(int i)
        {
            throw new NotSupportedException();
        }

        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
        {
            throw new NotSupportedException();
        }

        public char GetChar(int i)
        {
            throw new NotSupportedException();
        }

        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
        {
            throw new NotSupportedException();
        }

        public IDataReader GetData(int i)
        {
            throw new NotSupportedException();
        }

        public string GetDataTypeName(int i)
        {
            throw new NotSupportedException();
        }

        public DateTime GetDateTime(int i)
        {
            double num;
            if (this.IsDBNull(i))
            {
                return DateTime.MinValue;
            }
            string s = this.m_cellsValues[i].ToString();
            try
            {
                num = double.Parse(s);
            }
            catch (FormatException)
            {
                return DateTime.Parse(s);
            }
            return DateTime.FromOADate(num);
        }

        public decimal GetDecimal(int i)
        {
            if (this.IsDBNull(i))
            {
                return -79228162514264337593543950335M;
            }
            return decimal.Parse(this.m_cellsValues[i].ToString());
        }

        public double GetDouble(int i)
        {
            if (this.IsDBNull(i))
            {
                return double.MinValue;
            }
            return double.Parse(this.m_cellsValues[i].ToString());
        }

        public Type GetFieldType(int i)
        {
            throw new NotSupportedException();
        }

        public float GetFloat(int i)
        {
            if (this.IsDBNull(i))
            {
                return float.MinValue;
            }
            return float.Parse(this.m_cellsValues[i].ToString());
        }

        public Guid GetGuid(int i)
        {
            throw new NotSupportedException();
        }

        public short GetInt16(int i)
        {
            if (this.IsDBNull(i))
            {
                return -32768;
            }
            return short.Parse(this.m_cellsValues[i].ToString());
        }

        public int GetInt32(int i)
        {
            if (this.IsDBNull(i))
            {
                return -2147483648;
            }
            return int.Parse(this.m_cellsValues[i].ToString());
        }

        public long GetInt64(int i)
        {
            if (this.IsDBNull(i))
            {
                return -9223372036854775808L;
            }
            return long.Parse(this.m_cellsValues[i].ToString());
        }

        public string GetName(int i)
        {
            throw new NotSupportedException();
        }

        public int GetOrdinal(string name)
        {
            throw new NotSupportedException();
        }

        public DataTable GetSchemaTable()
        {
            throw new NotSupportedException();
        }

        public string GetString(int i)
        {
            if (this.IsDBNull(i))
            {
                return null;
            }
            return this.m_cellsValues[i].ToString();
        }

        public object GetValue(int i)
        {
            return this.m_cellsValues[i];
        }

        public int GetValues(object[] values)
        {
            throw new NotSupportedException();
        }

        public void Initialize(Stream fileStream)
        {
            this.m_file = fileStream;
            this.readWorkBookGlobals();
        }

        private void initializeSheetRead()
        {
            if (this.m_SheetIndex != this.ResultsCount)
            {
                XlsBiffIndex index;
                this.m_dbCellAddrs = null;
                this.m_IsFirstRead = false;
                if (this.m_SheetIndex == -1)
                {
                    this.m_SheetIndex = 0;
                }
                if (!this.readWorkSheetGlobals(this.m_sheets[this.m_SheetIndex], out index))
                {
                    this.m_SheetIndex++;
                    this.initializeSheetRead();
                }
                else
                {
                    this.m_dbCellAddrs = index.DbCellAddresses;
                    this.m_dbCellAddrsIndex = 0;
                    this.m_cellOffset = this.findFirstDataCellOffset((int) this.m_dbCellAddrs[this.m_dbCellAddrsIndex]);
                }
            }
        }

        public bool IsDBNull(int i)
        {
            if (this.m_cellsValues[i] != null)
            {
                return (DBNull.Value == this.m_cellsValues[i]);
            }
            return true;
        }

        private bool isV8()
        {
            return (this.m_version >= 0x600);
        }

        private bool moveToNextRecord()
        {
            if (((this.m_dbCellAddrs == null) || (this.m_dbCellAddrsIndex == this.m_dbCellAddrs.Length)) || (this.m_depht == this.m_maxRow))
            {
                return false;
            }
            this.m_canRead = this.readWorkSheetRow();
            if (!this.m_canRead && (this.m_depht > 0))
            {
                this.m_canRead = true;
            }
            if (!this.m_canRead && (this.m_dbCellAddrsIndex < (this.m_dbCellAddrs.Length - 1)))
            {
                this.m_dbCellAddrsIndex++;
                this.m_cellOffset = this.findFirstDataCellOffset((int) this.m_dbCellAddrs[this.m_dbCellAddrsIndex]);
                this.m_canRead = this.readWorkSheetRow();
            }
            return this.m_canRead;
        }

        public bool NextResult()
        {
            if (this.m_SheetIndex >= (this.ResultsCount - 1))
            {
                return false;
            }
            this.m_SheetIndex++;
            this.m_IsFirstRead = true;
            return true;
        }

        private void pushCellValue(XlsBiffBlankCell cell)
        {
            double num;
            switch (cell.ID)
            {
                case BIFFRECORDTYPE.RK:
                    num = ((XlsBiffRKCell) cell).Value;
                    this.m_cellsValues[cell.ColumnIndex] = !this.m_ConvertOADate ? num : tryConvertOADateTime(num, cell.XFormat);
                    return;

                case BIFFRECORDTYPE.FORMULA:
                case BIFFRECORDTYPE.FORMULA_OLD:
                {
                    object obj2 = ((XlsBiffFormulaCell) cell).Value;
                    if ((obj2 != null) && (obj2 is FORMULAERROR))
                    {
                        obj2 = null;
                        return;
                    }
                    this.m_cellsValues[cell.ColumnIndex] = !this.m_ConvertOADate ? obj2 : tryConvertOADateTime(obj2, (ushort) (cell.XFormat + 0x4b));
                    break;
                }
                case BIFFRECORDTYPE.BLANK:
                case BIFFRECORDTYPE.BLANK_OLD:
                case BIFFRECORDTYPE.BOOLERR_OLD:
                case BIFFRECORDTYPE.MULBLANK:
                    break;

                case BIFFRECORDTYPE.INTEGER:
                case BIFFRECORDTYPE.INTEGER_OLD:
                    this.m_cellsValues[cell.ColumnIndex] = ((XlsBiffIntegerCell) cell).Value;
                    return;

                case BIFFRECORDTYPE.NUMBER:
                case BIFFRECORDTYPE.NUMBER_OLD:
                    num = ((XlsBiffNumberCell) cell).Value;
                    this.m_cellsValues[cell.ColumnIndex] = !this.m_ConvertOADate ? num : tryConvertOADateTime(num, cell.XFormat);
                    return;

                case BIFFRECORDTYPE.LABEL:
                case BIFFRECORDTYPE.LABEL_OLD:
                case BIFFRECORDTYPE.RSTRING:
                    this.m_cellsValues[cell.ColumnIndex] = ((XlsBiffLabelCell) cell).Value;
                    return;

                case BIFFRECORDTYPE.LABELSST:
                {
                    string str = this.m_globals.SST.GetString(((XlsBiffLabelSSTCell) cell).SSTIndex);
                    this.m_cellsValues[cell.ColumnIndex] = str;
                    return;
                }
                case BIFFRECORDTYPE.MULRK:
                {
                    XlsBiffMulRKCell cell2 = (XlsBiffMulRKCell) cell;
                    for (ushort i = cell.ColumnIndex; i <= cell2.LastColumnIndex; i = (ushort) (i + 1))
                    {
                        this.m_cellsValues[i] = cell2.GetValue(i);
                    }
                    return;
                }
                default:
                    return;
            }
        }

        public bool Read()
        {
            if (!this.m_isValid)
            {
                return false;
            }
            if (this.m_IsFirstRead)
            {
                this.initializeSheetRead();
            }
            return this.moveToNextRecord();
        }

        private DataTable readWholeWorkSheet(XlsWorksheet sheet)
        {
            XlsBiffIndex index;
            if (!this.readWorkSheetGlobals(sheet, out index))
            {
                return null;
            }
            DataTable table = new DataTable(sheet.Name);
            bool flag = true;
            this.m_dbCellAddrs = index.DbCellAddresses;
            for (int i = 0; i < this.m_dbCellAddrs.Length; i++)
            {
                if (this.m_depht == this.m_maxRow)
                {
                    break;
                }
                this.m_cellOffset = this.findFirstDataCellOffset((int) this.m_dbCellAddrs[i]);
                if (flag)
                {
                    if (this._isFirstRowAsColumnNames && this.readWorkSheetRow())
                    {
                        for (int j = 0; j < this.m_maxCol; j++)
                        {
                            if ((this.m_cellsValues[j] != null) && (this.m_cellsValues[j].ToString().Length > 0))
                            {
                                table.Columns.Add(this.m_cellsValues[j].ToString());
                            }
                            else
                            {
                                table.Columns.Add("Column" + j);
                            }
                        }
                    }
                    else
                    {
                        for (int k = 0; k < this.m_maxCol; k++)
                        {
                            table.Columns.Add();
                        }
                    }
                    flag = false;
                    table.BeginLoadData();
                }
                while (this.readWorkSheetRow())
                {
                    table.Rows.Add(this.m_cellsValues);
                }
                if (this.m_depht > 0)
                {
                    table.Rows.Add(this.m_cellsValues);
                }
            }
            table.EndLoadData();
            return table;
        }

        private void readWorkBookGlobals()
        {
            XlsBiffRecord record;
            bool flag;
            try
            {
                this.m_hdr = XlsHeader.ReadHeader(this.m_file);
            }
            catch (HeaderException exception)
            {
                this.fail(exception.Message);
                return;
            }
            catch (FormatException exception2)
            {
                this.fail(exception2.Message);
                return;
            }
            XlsRootDirectory directory = new XlsRootDirectory(this.m_hdr);
            XlsDirectoryEntry entry = directory.FindEntry("Workbook") ?? directory.FindEntry("Book");
            if (entry != null)
            {
                if (entry.EntryType != STGTY.STGTY_STREAM)
                {
                    this.fail("Error: Workbook directory entry is not a Stream.");
                    return;
                }
                this.m_stream = new XlsBiffStream(this.m_hdr, entry.StreamFirstSector);
                this.m_globals = new XlsWorkbookGlobals();
                this.m_stream.Seek(0, SeekOrigin.Begin);
                XlsBiffBOF fbof = this.m_stream.Read() as XlsBiffBOF;
                if ((fbof == null) || (fbof.Type != BIFFTYPE.WorkbookGlobals))
                {
                    this.fail("Error reading Workbook Globals - Stream has invalid data.");
                    return;
                }
                flag = false;
                this.m_version = fbof.Version;
                this.m_sheets = new List<XlsWorksheet>();
            }
            else
            {
                this.fail("Error: Neither stream 'Workbook' nor 'Book' was found in file.");
                return;
            }
            while ((record = this.m_stream.Read()) != null)
            {
                BIFFRECORDTYPE iD = record.ID;
                if (iD <= BIFFRECORDTYPE.COUNTRY)
                {
                    switch (iD)
                    {
                        case BIFFRECORDTYPE.FORMAT_V23:
                            goto Label_032C;

                        case BIFFRECORDTYPE.FONT:
                            goto Label_0315;

                        case BIFFRECORDTYPE.PROTECT:
                        case BIFFRECORDTYPE.PASSWORD:
                        {
                            continue;
                        }
                        case BIFFRECORDTYPE.EOF:
                            goto Label_039E;

                        case BIFFRECORDTYPE.CODEPAGE:
                            goto Label_02DD;

                        case BIFFRECORDTYPE.XF_V2:
                            goto Label_0340;

                        case BIFFRECORDTYPE.CONTINUE:
                            goto Label_036B;

                        case BIFFRECORDTYPE.BOUNDSHEET:
                        {
                            XlsBiffBoundSheet refSheet = (XlsBiffBoundSheet) record;
                            if (refSheet.Type == XlsBiffBoundSheet.SheetType.Worksheet)
                            {
                                refSheet.IsV8 = this.isV8();
                                refSheet.UseEncoding = this.m_encoding;
                                this.m_sheets.Add(new XlsWorksheet(this.m_globals.Sheets.Count, refSheet));
                                this.m_globals.Sheets.Add(refSheet);
                            }
                            continue;
                        }
                        case BIFFRECORDTYPE.COUNTRY:
                        {
                            this.m_globals.Country = record;
                            continue;
                        }
                    }
                }
                else if (iD <= BIFFRECORDTYPE.EXTSST)
                {
                    switch (iD)
                    {
                        case BIFFRECORDTYPE.SST:
                        {
                            this.m_globals.SST = (XlsBiffSST) record;
                            flag = true;
                            continue;
                        }
                        case BIFFRECORDTYPE.EXTSST:
                        {
                            this.m_globals.ExtSST = record;
                            flag = false;
                            continue;
                        }
                        case BIFFRECORDTYPE.XF:
                            goto Label_0340;

                        case BIFFRECORDTYPE.INTERFACEHDR:
                        {
                            this.m_globals.InterfaceHdr = (XlsBiffInterfaceHdr) record;
                            continue;
                        }
                        case BIFFRECORDTYPE.MMS:
                            goto Label_02B9;
                    }
                }
                else if (iD <= BIFFRECORDTYPE.FONT_V34)
                {
                    if ((iD != BIFFRECORDTYPE.PROT4REVPASSWORD) && (iD == BIFFRECORDTYPE.FONT_V34))
                    {
                        goto Label_0315;
                    }
                }
                else
                {
                    switch (iD)
                    {
                        case BIFFRECORDTYPE.XF_V3:
                        case BIFFRECORDTYPE.XF_V4:
                            goto Label_0340;

                        case BIFFRECORDTYPE.FORMAT:
                            goto Label_032C;
                    }
                }
                continue;
            Label_02B9:
                this.m_globals.MMS = record;
                continue;
            Label_02DD:
                this.m_globals.CodePage = (XlsBiffSimpleValueRecord) record;
                try
                {
                    this.m_encoding = Encoding.GetEncoding(this.m_globals.CodePage.Value);
                }
                catch (ArgumentException)
                {
                }
                continue;
            Label_0315:
                this.m_globals.Fonts.Add(record);
                continue;
            Label_032C:
                this.m_globals.Formats.Add(record);
                continue;
            Label_0340:
                this.m_globals.ExtendedFormats.Add(record);
                continue;
            Label_036B:
                if (flag)
                {
                    XlsBiffContinue fragment = (XlsBiffContinue) record;
                    this.m_globals.SST.Append(fragment);
                }
                continue;
            Label_039E:
                if (this.m_globals.SST != null)
                {
                    this.m_globals.SST.ReadStrings();
                }
                return;
            }
        }

        private bool readWorkSheetGlobals(XlsWorksheet sheet, out XlsBiffIndex idx)
        {
            XlsBiffRecord record;
            this.m_stream.Seek((int) sheet.DataOffset, SeekOrigin.Begin);
            XlsBiffBOF fbof = this.m_stream.Read() as XlsBiffBOF;
            idx = null;
            if ((fbof == null) || (fbof.Type != BIFFTYPE.Worksheet))
            {
                return false;
            }
            idx = this.m_stream.Read() as XlsBiffIndex;
            if (idx == null)
            {
                return false;
            }
            idx.IsV8 = this.isV8();
            XlsBiffDimensions dimensions = null;
            do
            {
                record = this.m_stream.Read();
                if (record.ID == BIFFRECORDTYPE.DIMENSIONS)
                {
                    dimensions = (XlsBiffDimensions) record;
                    break;
                }
            }
            while ((record != null) && (record.ID != BIFFRECORDTYPE.ROW));
            this.m_maxCol = 0x100;
            if (dimensions != null)
            {
                dimensions.IsV8 = this.isV8();
                this.m_maxCol = dimensions.LastColumn - 1;
                sheet.Dimensions = dimensions;
            }
            this.m_maxRow = (int) idx.LastExistingRow;
            if (idx.LastExistingRow <= idx.FirstExistingRow)
            {
                return false;
            }
            this.m_depht = 0;
            return true;
        }

        private bool readWorkSheetRow()
        {
            this.m_cellsValues = new object[this.m_maxCol];
            while (this.m_cellOffset < this.m_stream.Size)
            {
                XlsBiffRecord record = this.m_stream.ReadAt(this.m_cellOffset);
                this.m_cellOffset += record.Size;
                if (record is XlsBiffDbCell)
                {
                    break;
                }
                if (record is XlsBiffEOF)
                {
                    return false;
                }
                XlsBiffBlankCell cell = record as XlsBiffBlankCell;
                if ((cell != null) && (cell.ColumnIndex < this.m_maxCol))
                {
                    if (cell.RowIndex != this.m_depht)
                    {
                        this.m_cellOffset -= record.Size;
                        break;
                    }
                    this.pushCellValue(cell);
                }
            }
            this.m_depht++;
            return (this.m_depht < this.m_maxRow);
        }

        private static object tryConvertOADateTime(double value, ushort XFormat)
        {
            switch (XFormat)
            {
                case 0x3e:
                case 0x40:
                case 0x43:
                case 0x45:
                case 70:
                case 100:
                case 0x1a:
                    return DateTime.FromOADate(value).ToString(CultureInfo.InvariantCulture);

                case 0x3f:
                case 0x44:
                {
                    DateTime time = DateTime.FromOADate(value);
                    if (time.Second == 0)
                    {
                        return time.ToShortTimeString();
                    }
                    return time.ToLongTimeString();
                }
                case 0x41:
                case 0x42:
                    return value;
            }
            return value;
        }

        private static object tryConvertOADateTime(object value, ushort XFormat)
        {
            try
            {
                return tryConvertOADateTime(double.Parse(value.ToString()), XFormat);
            }
            catch (FormatException)
            {
                return value;
            }
        }

        public int Depth
        {
            get
            {
                return this.m_depht;
            }
        }

        public string ExceptionMessage
        {
            get
            {
                return this.m_exceptionMessage;
            }
        }

        public int FieldCount
        {
            get
            {
                return this.m_maxCol;
            }
        }

        public bool IsClosed
        {
            get
            {
                return this.m_isClosed;
            }
        }

        public bool IsFirstRowAsColumnNames
        {
            get
            {
                return this._isFirstRowAsColumnNames;
            }
            set
            {
                this._isFirstRowAsColumnNames = value;
            }
        }

        public bool IsValid
        {
            get
            {
                return this.m_isValid;
            }
        }

        public object this[string name]
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public object this[int i]
        {
            get
            {
                return this.m_cellsValues[i];
            }
        }

        public string Name
        {
            get
            {
                if ((this.m_sheets != null) && (this.m_sheets.Count > 0))
                {
                    return this.m_sheets[this.m_SheetIndex].Name;
                }
                return null;
            }
        }

        public int RecordsAffected
        {
            get
            {
                throw new NotSupportedException();
            }
        }

        public int ResultsCount
        {
            get
            {
                return this.m_globals.Sheets.Count;
            }
        }
    }
}

