namespace F.Text.Excel
{
    using Excel.Core;
    using Excel.Core.Binary12Format;
    using System;
    using System.Data;
    using System.IO;
    using System.Reflection;

    public class ExcelBinary12Reader : IExcelDataReader, IDataReader, IDisposable, IDataRecord
    {
        private object[] _cellsValues;
        private int _depth;
        private int _emptyRowCount;
        private string _exceptionMessage;
        private bool _isClosed;
        private bool _isFirstRead = true;
        private bool _isValid = true;
        private int _resultIndex;
        private object[] _savedCellsValues;
        private Stream _sheetStream;
        private XlsbWorkbook _workbook;
        private ZipWorker _zipWorker;
        private bool disposed;

        internal ExcelBinary12Reader()
        {
        }

        public DataSet AsDataSet()
        {
            return this.AsDataSet(false);
        }

        public DataSet AsDataSet(bool convertOADateTime)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public void Close()
        {
            this._isClosed = true;
            if (this._sheetStream != null)
            {
                this._sheetStream.Close();
            }
            if (this._zipWorker != null)
            {
                this._zipWorker.Dispose();
            }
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
                    if (this._zipWorker != null)
                    {
                        this._zipWorker.Dispose();
                    }
                    if (this._sheetStream != null)
                    {
                        this._sheetStream.Close();
                    }
                }
                this._zipWorker = null;
                this._sheetStream = null;
                this._workbook = null;
                this._cellsValues = null;
                this._savedCellsValues = null;
                this.disposed = true;
            }
        }

        ~ExcelBinary12Reader()
        {
            this.Dispose(false);
        }

        public bool GetBoolean(int i)
        {
            if (this.IsDBNull(i))
            {
                return false;
            }
            return bool.Parse(this._cellsValues[i].ToString());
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
            if (this.IsDBNull(i))
            {
                return DateTime.MinValue;
            }
            try
            {
                return (DateTime) this._cellsValues[i];
            }
            catch (InvalidCastException)
            {
                return DateTime.MinValue;
            }
        }

        public decimal GetDecimal(int i)
        {
            if (this.IsDBNull(i))
            {
                return -79228162514264337593543950335M;
            }
            return decimal.Parse(this._cellsValues[i].ToString());
        }

        public double GetDouble(int i)
        {
            if (this.IsDBNull(i))
            {
                return double.MinValue;
            }
            return double.Parse(this._cellsValues[i].ToString());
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
            return float.Parse(this._cellsValues[i].ToString());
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
            return short.Parse(this._cellsValues[i].ToString());
        }

        public int GetInt32(int i)
        {
            if (this.IsDBNull(i))
            {
                return -2147483648;
            }
            return int.Parse(this._cellsValues[i].ToString());
        }

        public long GetInt64(int i)
        {
            if (this.IsDBNull(i))
            {
                return -9223372036854775808L;
            }
            return long.Parse(this._cellsValues[i].ToString());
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
            return this._cellsValues[i].ToString();
        }

        public object GetValue(int i)
        {
            return this._cellsValues[i];
        }

        public int GetValues(object[] values)
        {
            throw new NotSupportedException();
        }

        public void Initialize(Stream fileStream)
        {
            this._zipWorker = new ZipWorker(true);
            this._zipWorker.Extract(fileStream);
            if (!this._zipWorker.IsValid)
            {
                this._isValid = false;
                this._exceptionMessage = this._zipWorker.ExceptionMessage;
                this.Close();
            }
            else
            {
                this.ReadGlobals();
            }
        }

        public bool IsDBNull(int i)
        {
            if (this._cellsValues[i] != null)
            {
                return (DBNull.Value == this._cellsValues[i]);
            }
            return true;
        }

        public bool NextResult()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public bool Read()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private void ReadGlobals()
        {
            this._workbook = new XlsbWorkbook(this._zipWorker.GetWorkbookStream(), this._zipWorker.GetSharedStringsStream(), this._zipWorker.GetStylesStream());
        }

        public int Depth
        {
            get
            {
                return this._depth;
            }
        }

        public string ExceptionMessage
        {
            get
            {
                return this._exceptionMessage;
            }
        }

        public int FieldCount
        {
            get
            {
                if ((this._resultIndex >= 0) && (this._resultIndex < this.ResultsCount))
                {
                    return this._workbook.Sheets[this._resultIndex].ColumnsCount;
                }
                return -1;
            }
        }

        public bool IsClosed
        {
            get
            {
                return this._isClosed;
            }
        }

        public bool IsFirstRowAsColumnNames
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        public bool IsValid
        {
            get
            {
                return this._isValid;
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
                return this._cellsValues[i];
            }
        }

        public string Name
        {
            get
            {
                if ((this._resultIndex >= 0) && (this._resultIndex < this.ResultsCount))
                {
                    return this._workbook.Sheets[this._resultIndex].Name;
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
                if (this._workbook != null)
                {
                    return this._workbook.Sheets.Count;
                }
                return -1;
            }
        }
    }
}

