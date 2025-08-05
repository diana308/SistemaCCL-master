using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml;
using System.IO;
using System.IO.Packaging;

namespace F.Text.Excel
{
    /// <summary>
    /// 
    /// </summary>
    public class NoSheetException: Exception {

    }
    /// <summary>
    /// Excel formating namespaces
    /// </summary>
    internal static class ExcelNamespaces
    {
        internal static XNamespace excelNamespace = XNamespace.Get("http://schemas.openxmlformats.org/spreadsheetml/2006/main");
        internal static XNamespace excelRelationshipsNamepace = XNamespace.Get("http://schemas.openxmlformats.org/officeDocument/2006/relationships");
    }
    /// <summary>
    /// Cell object, that represent a Cell in a Worksheet
    /// </summary>
    public class Cell
    {
        #region Properties
        /// <summary>
        /// Column in the Worksheet (A,B,C,...)
        /// </summary>
        public string Column { get; set; }
        /// <summary>
        /// To be calculated
        /// </summary>
        public int ColumnNumber { get; set; }
        /// <summary>
        /// Row number 1,2,3... N
        /// </summary>
        public int Row { get; set; }
        /// <summary>
        /// Cell content
        /// </summary>
        public string Data { get; set; }
        /// <summary>
        /// Cell content datatype
        /// </summary>
        public string DataType { get; set; }

        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public Cell() { 
        
        }
        /// <summary>
        /// Constructor with all the initializers
        /// </summary>
        /// <param name="columnNumber">Column number</param>
        /// <param name="column">Column Name</param>
        /// <param name="row">Row Number</param>
        /// <param name="data">Cell content</param>
        public Cell(int columnNumber,string column, int row, string data)
        {
            this.Column = column;
            this.Row = row;
            this.Data = data;
            this.ColumnNumber = ColumnNumber;
        }
        /// <summary>
        /// Constructor with file reading initializers
        /// </summary>        
        /// <param name="column">Column Name</param>
        /// <param name="row">Row Number</param>
        /// <param name="data">Cell content</param>
        public Cell(string column, int row, string data)
        {
            this.Column = column;
            this.Row = row;
            this.Data = data;
            ColumnNumber = GetExcelColumnNumber(column);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Overrides the ToString() Object method, in order to expose object content
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Format("{0}:{1} - {2}", Row, Column, Data);
        }

        /// <summary>
        /// Get the a Excel Column based on a column number
        /// </summary>
        /// <param name="ColumnNumber">Column Number</param>
        /// <returns></returns>
        public static string GetExcelColumnName(int ColumnNumber)
        {
            int intDividend = ColumnNumber;
            string strColumnName = String.Empty;
            int intModulo;
            while (intDividend > 0)
            {
                intModulo = (intDividend - 1) % 26;
                strColumnName = Convert.ToChar(65 + intModulo).ToString() + strColumnName;
                intDividend = (int)((intDividend - intModulo) / 26);
            }
            return strColumnName;
        }
        /// <summary>
        /// Get the Excel column number based on a excel column name
        /// </summary>
        /// <param name="ColumnName">Nombre de la columna</param>
        /// <returns></returns>
        public static int GetExcelColumnNumber(string  ColumnName)
        {
            
            int columnNumber=0;
            
            for (int i=0;i<ColumnName.Length ;i++){
            
                columnNumber = 
                    columnNumber * 26 +(Convert.ToInt32  (ColumnName [i]) - 64) 
                    
                    ;
            }
            
            return columnNumber;
        }

        #endregion


    }
    /// <summary>
    /// Row Object that represent a row in a Worksheet and contains a collection of cells
    /// </summary>
    public class Row
    {
        #region Properties
        public int RowNumber { get; set; }
        public List<Cell> Cells { get; set; }
        #endregion

        #region Constructors
        public Row(int row, List<Cell> cells) {
            RowNumber = row;
            Cells = cells;
        }
        /// <summary>
        /// Default constructor
        /// </summary>
        public Row() {

        }

        #endregion

        #region Public Methods
        /// <summary>
        /// Overrides the ToString() Object method, in order to expose object content
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string result = string.Empty;

            if (Cells != null && Cells.Count > 0) {
                foreach (Cell c in Cells) {
                    result += "{" +
                    c.ToString() + "};";
                }
            }

            return result;
        }
        #endregion
    }

    /// <summary>
    /// XLSx Utility Class, for Reading and writting purposes
    /// </summary>
    public class Xlsx
    {
        #region Properties
        /// <summary>
        /// 
        /// </summary>
        public bool FirstRowAsColumnsNames
        {
            get;
            set;
        }
        private static string sheetsPath = "/xl/worksheets/sheet{0}.xml";
        /// <summary>
        /// Path in XLSx File to find the sheets, remembering that a XLSx is a packed file
        /// </summary>
        public static string SheetsPath
        {
            get {
                return sheetsPath;
            }
            set{
                sheetsPath = value;
            }
        }
        public static string sharedStringsContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml";
        /// <summary>
        /// XLSx content type to find the shared strings (Excel sheets content)
        /// </summary>
        public static string SharedStringsContentType
        {
            get {
                return sharedStringsContentType;
            }

            set {
                sharedStringsContentType = value;
            }
        }
        #endregion

        #region Prvate Methods
        /// <summary>
        /// Get the shared strings where we can find the Cells data
        /// </summary>
        /// <param name="SharedStringsElement">Shared strings element</param>
        /// <param name="sharedStrings">Shared string indexed output dictionary</param>
        private static void GetSharedStrings(XElement SharedStringsElement, Dictionary<int, string> sharedStrings)
        {
            IEnumerable<XElement> sharedStringsElements = from s in SharedStringsElement.Descendants(ExcelNamespaces.excelNamespace + "t")
                                                          select s;

            int Counter = 0;
            foreach (XElement sharedString in sharedStringsElements)
            {
                sharedStrings.Add(Counter, sharedString.Value);
                Counter++;
            }
        }
        /// <summary>
        /// Obtains the worksheet part of the worksheet number
        /// </summary>
        /// <param name="worksheetID">Workheet ID (number of the sheet)</param>
        /// <param name="allParts">Parts of the file, where we can find the worksheet part</param>
        /// <returns></returns>
        private static XElement GetWorksheet(int worksheetID, PackagePartCollection allParts)
        {
            PackagePart worksheetPart = (from part in allParts
                                         where part.Uri.OriginalString.Equals(String.Format(sheetsPath, worksheetID))
                                         select part).Single();

            return XElement.Load(XmlReader.Create(worksheetPart.GetStream()));
        }
        /// <summary>
        /// Get the index number for a value in the sharedstrings
        /// </summary>
        /// <param name="value">value</param>
        /// <returns></returns>
        private static int IndexOfNumber(string value)
        {
            for (int counter = 0; counter < value.Length; counter++)
            {
                if (char.IsNumber(value[counter]))
                {
                    return counter;
                }
            }

            return 0;
        }
        #endregion 

        #region Public Methods
        /// <summary>
        /// Read a XLSx Worksheet into a Entity Collection, from a file stream
        /// </summary>
        /// <typeparam name="T">Entity Type</typeparam>
        /// <param name="instance">Empty Instance</param>
        /// <param name="inputStram">File Stream</param>
        /// <param name="sheetNumber">Sheet to read</param>
        public List<T> ToCollection<T>(T instance, Stream inputStream, int sheetNumber)
        {

            List<T> result = new List<T>();
            List<Row> rows = ReadSheet(inputStream , sheetNumber);
            XlsxToCollection<T>(instance, result, rows);


            return result;
        }

        /// <summary>
        /// Read a XLSx Worksheet into a Entity Collection
        /// </summary>
        /// <typeparam name="T">Entity Type</typeparam>
        /// <param name="instance">Empty Instance</param>
        /// <param name="fileName">Source Path</param>
        /// <param name="sheetNumber">Sheet to read</param>
        /// <returns></returns>
        public List<T> ToCollection<T>(T instance, string fileName, int sheetNumber) {
            
            List<T> result=new List<T> ();
            List<Row> rows = ReadSheet(fileName, sheetNumber);
            XlsxToCollection<T>(instance, result, rows);
            

            return result;
        }
        /// <summary>
        /// Reads a Xlsx Sheet to a Entity Collection
        /// </summary>
        /// <typeparam name="T">Entity Template</typeparam>
        /// <param name="instance">Entity Empty Instance</param>
        /// <param name="result">List of Entities</param>
        /// <param name="rows">List of Rows</param>
        private static void XlsxToCollection<T>(T instance, List<T> result, List<Row> rows)
        {
            if (rows != null && rows.Count > 0)
            {
                Row header = rows[0];

                for (int r = 1; r < rows.Count; r++)
                {
                    T itm = (T)instance.GetType().Assembly.CreateInstance(instance.GetType().FullName);

                    for (int c = 0; c < header.Cells.Count; c++)
                    {
                        try
                        {
                            Cell CELL = rows[r].Cells.Find(Cl => Cl.Column == header.Cells[c].Column);

                            if (CELL != null)
                            {
                                F.Runtime.Reflection.Reflecter.SetPropertyValue(
                                    itm,
                                    header.Cells[c].Data,
                                    Convert.ChangeType(
                                        CELL.Data,
                                        itm.GetType().GetProperty(header.Cells[c].Data).PropertyType
                                    )
                                );
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    result.Add(itm);
                }

            }
        }
        /// <summary>
        /// Reads a Xlsx File into a DataSet, from a stream
        /// </summary>
        /// <param name="inputstream">InputStream</param>
        /// <param name="sheetNumber">Sheet Number</param>
        /// <returns></returns>
        public System.Data.DataSet  ToDataSet(Stream inputstream)
        {
            System.Data.DataSet ds = new System.Data.DataSet();
            bool hasTables=true;

            for (int i=1;hasTables ;i++){
                try
                {
                    System.Data.DataTable dt = ToDataTable(inputstream, i);


                    if (dt != null)
                    {
                        dt.TableName = "Sheet" + (i).ToString();
                    }
                    ds.Tables.Add(dt);
                }
                catch( NoSheetException Nex)
                {
                    hasTables = false;
                }
                catch (Exception ex)
                {

                }


            }

            return ds;
        
        }

        /// <summary>
        /// Reads a Xlsx File into a DataSet
        /// </summary>
        /// <param name="fileName">File Path</param>
        /// <param name="sheetNumber">Sheet Number</param>
        /// <returns></returns>
        public System.Data.DataSet ToDataSet(string  fileName)
        {
            System.Data.DataSet ds = new System.Data.DataSet();
            bool hasTables = true;
            
            for (int i = 1; hasTables; i++)
            {
                try
                {
                    System.Data.DataTable dt = ToDataTable(fileName, i);


                    if (dt != null)
                    {
                        dt.TableName = "Sheet" + (i).ToString();
                        ds.Tables.Add(dt);
                    }
                    
                }
                catch (NoSheetException Nex)
                {
                    hasTables = false;
                }
                catch (Exception ex) { 
                
                }

            }

            return ds;

        }
        /// <summary>
        /// Read a XLSx Worksheet into a DataTable from Stream
        /// </summary>
        /// <param name="inputstream">File Stream</param>
        /// <param name="sheetNumber">Sheet Number</param>
        /// <returns></returns>
        public System.Data.DataTable ToDataTable(Stream inputstream, int sheetNumber)
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            List<Row> result = ReadSheet(inputstream, sheetNumber);

            XlsToDataTable(dt, result);

            return dt;

        }
        /// <summary>
        /// Read a XLSx Worksheet into a DataTable
        /// </summary>
        /// <param name="fileName">XLSx File Path</param>
        /// <param name="sheetNumber">Number of the Worksheet to read</param>
        /// <returns></returns>
        public System.Data.DataTable ToDataTable(string fileName, int sheetNumber) {
            System.Data.DataTable dt = new System.Data.DataTable();

            List<Row> result= ReadSheet(fileName, sheetNumber);

            XlsToDataTable(dt, result);

            return dt;
        
        }
        /// <summary>
        /// Reads a Xlsx Sheet into a DataTable
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="result"></param>
        private void XlsToDataTable(System.Data.DataTable dt, List<Row> result)
        {
            if (FirstRowAsColumnsNames)
            {

                if (result != null && result.Count > 1)
                {

                    Row header = result[0];
                    Row firstRow = result[1];

                    if (header.Cells != null && header.Cells.Count > 0
                        && firstRow.Cells != null && firstRow.Cells.Count > 0
                        )
                    {
                        foreach (Cell c in header.Cells)
                        {

                            Cell CELL = firstRow.Cells.Find(Cl => Cl.Column == c.Column);

                            if (CELL != null)
                            {
                                dt.Columns.Add(new System.Data.DataColumn()
                                {
                                    ColumnName = c.Data,
                                    DataType = F.Runtime.Reflection.Reflecter.GetClosestDataType(CELL.Data)
                                }
                                );

                            }
                        }

                        for (int r = 1; r < result.Count; r++)
                        {
                            var Values = new object[header.Cells.Count];
                            for (int c = 0; c < header.Cells.Count; c++)
                            {

                                Cell CELL = result[r].Cells.Find(Cl => Cl.Column == header.Cells[c].Column);

                                if (CELL != null)
                                {
                                    try
                                    {
                                        Values[c] = Convert.ChangeType(
                                            CELL.Data,
                                            dt.Columns[header.Cells[c].Data].DataType
                                            );
                                    }
                                    catch {
                                        Values[c] = null;
                                            
                                            
                                    }
                                }
                                else
                                {
                                    Values[c] = null;
                                }

                            }
                            dt.Rows.Add(Values);
                        }
                    }
                }
                else
                    throw new Exception("The ResultSet is not Valid to Build a DataTable. It must have at least two rows.");

            }
            else
            {


                Row header = result[0];


                if (header.Cells != null && header.Cells.Count > 0

                    )
                {
                    for (int c = 0; c < header.Cells.Count; c++)
                    {
                        dt.Columns.Add(new System.Data.DataColumn()
                        {
                            ColumnName = "Column" + (c + 1).ToString(),
                            DataType = F.Runtime.Reflection.Reflecter.GetClosestDataType(header.Cells[c].Data)
                        }
                        );
                    }

                    for (int r = 0; r < result.Count; r++)
                    {
                        var Values = new object[header.Cells.Count];
                        for (int c = 0; c < header.Cells.Count; c++)
                        {
                            Cell CELL = result[r].Cells.Find(Cl => Cl.Column == header.Cells[c].Column);

                            if (CELL != null)
                            {
                                Values[c] = Convert.ChangeType(
                                    CELL.Data,
                                    dt.Columns["Column" + (c + 1).ToString()].DataType
                                    );
                            }
                            else
                            {
                                Values[c] = null;
                            }


                        }
                        dt.Rows.Add(Values);
                    }
                }


            }
        }
        
        /// <summary>
        /// Reads the Xlsx file from a Stream
        /// </summary>
        /// <param name="inputStram">File Stream</param>
        /// <param name="sheetNumber">Sheet Number</param>
        /// <returns></returns>
        public List<Row> ReadSheet(Stream inputStream, int sheetNumber) {
            List<Row> result = new List<Row>();
            List<Cell> sheetCells = new List<Cell>();

            Package xlsxPackage = Package.Open(inputStream);
            ReadXlsxSheet(sheetNumber, result, sheetCells, xlsxPackage);

            return result;
        }
        /// <summary>
        /// Reads a XLSX Worksheet getting a Row Collection
        /// </summary>
        /// <param name="fileName">XLSx File Path</param>
        /// <param name="sheetNumber">Number of the Worksheet to read</param>
        /// <returns></returns>
        public List<Row > ReadSheet(string fileName, int sheetNumber)
        {
            List<Row> result = new List<Row>();
            List<Cell> sheetCells = new List<Cell>();
            
            Package xlsxPackage = Package.Open(fileName, FileMode.Open, FileAccess.ReadWrite);
            ReadXlsxSheet(sheetNumber, result, sheetCells, xlsxPackage);

            return result  ;
        }
        /// <summary>
        /// Reads a XlsXSheet from a Package
        /// </summary>
        /// <param name="sheetNumber">Sheet number</param>
        /// <param name="result">result rows</param>
        /// <param name="sheetCells">sheetCells</param>
        /// <param name="xlsxPackage">Package</param>
        private static void ReadXlsxSheet(int sheetNumber, List<Row> result, List<Cell> sheetCells, Package xlsxPackage)
        {
            try
            {
                #region Get File Parts
                PackagePartCollection allParts = xlsxPackage.GetParts();

                PackagePart sharedStringsPart = (from part in allParts
                                                 where part.ContentType.Equals(sharedStringsContentType)
                                                 select part).Single();

                XElement sharedStringsElement = XElement.Load(XmlReader.Create(sharedStringsPart.GetStream()));

                Dictionary<int, string> sharedStrings = new Dictionary<int, string>();
                GetSharedStrings(sharedStringsElement, sharedStrings);

                #endregion

                #region Read Sheet
                XElement worksheetElement = null;
                try
                {
                    worksheetElement = GetWorksheet(sheetNumber, allParts);
                }
                catch (Exception ex)
                {
                    throw (new NoSheetException() { HelpLink = ex.HelpLink, Source = ex.Source });
                }

                IEnumerable<XElement> cells = from c in worksheetElement.Descendants(ExcelNamespaces.excelNamespace + "c")
                                              select c;


                string cellPosition = string.Empty;
                int index = 0;
                string column = string.Empty;
                int row = 0;

                #region Parse Cells
                foreach (XElement cell in cells)
                {
                    cellPosition = cell.Attribute("r").Value;
                    index = IndexOfNumber(cellPosition);
                    column = cellPosition.Substring(0, index);

                    row = Convert.ToInt32(cellPosition.Substring(index, cellPosition.Length - index));

                    if (cell.HasElements)
                    {

                        if (cell.Attribute("t") != null && cell.Attribute("t").Value == "s")
                        {
                            // Shared value
                            int valueIndex = Convert.ToInt32(cell.Descendants(ExcelNamespaces.excelNamespace + "v").Single().Value);
                            sheetCells.Add(new Cell(column, row, sharedStrings[valueIndex]));
                        }
                        else
                        {
                            string value = cell.Descendants(ExcelNamespaces.excelNamespace + "v").Single().Value;
                            sheetCells.Add(new Cell(column, row, value));
                        }
                    }
                    else
                    {
                        sheetCells.Add(new Cell(column, row, ""));
                    }

                }
                #endregion



                #endregion

            }
            finally
            {
                try
                {
                    xlsxPackage.Close();
                }
                finally
                {

                    #region Transform parsed Cells into rows
                    if (sheetCells != null && sheetCells.Count > 0)
                    {


                        int rows = sheetCells.Max(m => m.Row);
                        for (int r = 1; r <= rows; r++)
                        {

                            Row R = new Row(r, sheetCells.FindAll(p => p.Row == r));
                            result.Add(R);
                        }


                    }
                    #endregion
                }


            }
        }
        #endregion

    }
}
