using System;
using System.Data;

namespace F.Data.Common
{
	/// <summary>
	/// Summary description for Relational.
	/// </summary>
	public sealed class Relational
	{
		#region Enumerates

		/// <summary>
		/// Enumerates relational operators EQ=Equal, LK=Like, GT=Greater Than, LT=Less Than, 
		/// EQGT=Greater Or Equal than, EQLT=Less Or Equal Than, UNEQ=Unequal, IN=Is In, NOTIN=Is Not In 
		/// </summary>
		public enum RelationalOperator
		{
			EQ = 0,
			LK,
			GT,
			LT,
			EQGT,
			EQLT,
			UNEQ,
			IN,
			NOTIN
		}

		/// <summary>
		/// Enumerates Logical operators AND=logical and , OR= Logical or
		/// </summary>
		public enum LogicalOperator
		{
			AND = 0,
			OR
		}

		#endregion

		#region Projection

		/// <summary>
		/// Projections the specified columns.
		/// </summary>
		/// <param name="columns">The columns.</param>
		/// <param name="alias">The alias.</param>
		/// <param name="Table">The table.</param>
		/// <returns></returns>
		public static DataTable Projection(string[] columns, string[] alias, DataTable Table)
		{
			string[] cols = (string[]) columns.Clone();
			DataTable tb = Table.Clone();
			Array.Sort(cols);
			try
			{
				//Drop unused columns
				foreach (DataColumn column  in tb.Columns)
					if (Array.BinarySearch(cols, column.ColumnName) < 0)
						Table.Columns.Remove(column.ColumnName);
				//Check for alias array
				if (alias == null)
					//Projecting Without Alias
					foreach (string column in columns)
						Table.Columns[column].ColumnName = column;
				else
				{
					//Project With Alias
					int col = 0;
					foreach (string column in columns)
					{
						Table.Columns[column].ColumnName = alias[col];
						col += 1;
					}
				}
				return Table;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Projections the specified data table.
		/// </summary>
		/// <param name="pDataTable">The data table.</param>
		/// <param name="ColumnList">The column list.</param>
		/// <returns></returns>
		public static DataTable Projection(DataTable pDataTable, string[] ColumnList)
		{
			try
			{
				int col = 0;
				DataTable ReturnTable = new DataTable(pDataTable.TableName);
				if (ColumnList.Length > 0)
				{
					//Retrive Valid Column List
					foreach (string column in ColumnList)
					{
						DataColumn COL = pDataTable.Columns[column];
						ReturnTable.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					}
					//Retrieve Data
					foreach (DataRow row in pDataTable.Rows)
					{
						object[] values = new object[ColumnList.Length];
						col = 0;
						foreach (string column in ColumnList)
						{
							values[col] = row[column];
							col++;
						}
						ReturnTable.Rows.Add(values);
					}
					//Return Table
					return ReturnTable;
				}
				else
					return pDataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Projections the specified p data table.
		/// </summary>
		/// <param name="pDataTable">The p data table.</param>
		/// <param name="ColumnList">The column list.</param>
		/// <param name="AliasList">The alias list.</param>
		/// <returns></returns>
		public static DataTable Projection(DataTable pDataTable, string[] ColumnList, string[] AliasList)
		{
			try
			{
				int col = 0;
				DataTable ReturnTable = new DataTable(pDataTable.TableName);
				if (ColumnList.Length > 0)
				{
					//Retrive Valid Column List
					col = 0;
					foreach (string column in ColumnList)
					{
						DataColumn COL = pDataTable.Columns[column];
						if (AliasList[col] == null || AliasList[col] == "")
							ReturnTable.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
						else
							ReturnTable.Columns.Add(new DataColumn(AliasList[col], COL.DataType, COL.Expression));
						col++;
					}
					//Retrieve Data
					foreach (DataRow row in pDataTable.Rows)
					{
						object[] values = new object[ColumnList.Length];
						col = 0;
						foreach (string column in ColumnList)
						{
							values[col] = row[column];
							col++;
						}
						ReturnTable.Rows.Add(values);
					}
					//Return Table
					return ReturnTable;
				}
				else
					return pDataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion

		#region Join

		/// <summary>
		/// Joins the specified DS1.
		/// </summary>
		/// <param name="ds1">The DS1.</param>
		/// <param name="ds2">The DS2.</param>
		/// <param name="dsTableIndex1">The ds table index1.</param>
		/// <param name="dsTableIndex2">The ds table index2.</param>
		/// <param name="ParentColumn">The parent column.</param>
		/// <param name="ChildColumn">The child column.</param>
		/// <param name="ParentProjection">The parent projection.</param>
		/// <param name="ChildProjection">The child projection.</param>
		/// <returns></returns>
		public static DataTable Join(
			DataSet ds1,
			DataSet ds2,
			int dsTableIndex1,
			int dsTableIndex2,
			string ParentColumn,
			string ChildColumn,
			string[] ParentProjection,
			string[] ChildProjection,
			string[] ParentAlias,
			string[] ChildAlias,
			bool CreateConstraints
			)
		{
			try
			{
				int col = 0;
				DataTable T1 = new DataTable();
				DataSet join = new DataSet("Join");
				DataColumn COL;

				//Add Tables To Join
				join.Tables.Add(Copy(ds1.Tables[dsTableIndex1]));
				join.Tables[0].TableName = "A";
				join.Tables.Add(Copy(ds2.Tables[dsTableIndex2]));
				join.Tables[1].TableName = "B";
				join.Relations.Add("InnerJoin", join.Tables["A"].Columns[ParentColumn], join.Tables["B"].Columns[ChildColumn], CreateConstraints);


				//Build Projection Columns In Table
				col = 0;
				foreach (string column in ParentProjection)
				{
					COL = join.Tables["A"].Columns[column];
					if (ParentAlias != null)
						T1.Columns.Add(new DataColumn(ParentAlias[col] == "" ? COL.ColumnName : ParentAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}
				col = 0;
				foreach (string column in ChildProjection)
				{
					COL = join.Tables["B"].Columns[column];
					if (ChildAlias != null)
						T1.Columns.Add(new DataColumn(ChildAlias[col] == "" ? COL.ColumnName : ChildAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}


				//Extract records from relationship
				foreach (DataRow ParentRow in join.Tables["A"].Rows)
				{
					col = 0;
					foreach (DataRow ChildRow in ParentRow.GetChildRows("InnerJoin"))
					{
						object[] Values = new object[T1.Columns.Count];
						foreach (string column in ParentProjection)
						{
							Values.SetValue(ParentRow[column], col);
							col++;
						}
						foreach (string column in ChildProjection)
						{
							Values.SetValue(ChildRow[column], col);
							col++;
						}
						T1.Rows.Add(Values);
					}
				}
				return (Copy(T1));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Joins the specified DS1.
		/// </summary>
		/// <param name="ds1">The DS1.</param>
		/// <param name="ds2">The DS2.</param>
		/// <param name="dsTableIndex1">The ds table index1.</param>
		/// <param name="dsTableIndex2">The ds table index2.</param>
		/// <param name="ParentColumns">The parent columns.</param>
		/// <param name="ChildColumns">The child columns.</param>
		/// <param name="ParentProjection">The parent projection.</param>
		/// <param name="ChildProjection">The child projection.</param>
		/// <returns></returns>
		public static DataTable Join(
			DataSet ds1,
			DataSet ds2,
			int dsTableIndex1,
			int dsTableIndex2,
			string[] ParentColumns,
			string[] ChildColumns,
			string[] ParentProjection,
			string[] ChildProjection,
			string[] ParentAlias,
			string[] ChildAlias,
			bool CreateConstraints
			)
		{
			try
			{
				int col = 0;
				DataTable T1 = new DataTable();
				DataSet join = new DataSet("Join");
				DataColumn COL;
				DataColumn[] parentColumns = new DataColumn[ParentColumns.Length];
				DataColumn[] childColumns = new DataColumn[ChildColumns.Length];

				//Add Tables To Join
				join.Tables.Add(Copy(ds1.Tables[dsTableIndex1]));
				join.Tables[0].TableName = "A";
				join.Tables.Add(Copy(ds2.Tables[dsTableIndex2]));
				join.Tables[1].TableName = "B";

				//Build Key Columns Arrays
				foreach (string column in ParentColumns)
				{
					parentColumns.SetValue(join.Tables["A"].Columns[column], col);
					col++;
				}
				col = 0;
				foreach (string column in ChildColumns)
				{
					childColumns.SetValue(join.Tables["B"].Columns[column], col);
					col++;
				}
				join.Relations.Add("InnerJoin", parentColumns, childColumns, CreateConstraints);


				//Build Projection Columns In Table
				col = 0;
				foreach (string column in ParentProjection)
				{
					COL = join.Tables["A"].Columns[column];
					if (ParentAlias != null)
						T1.Columns.Add(new DataColumn(ParentAlias[col] == "" ? COL.ColumnName : ParentAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}
				col = 0;
				foreach (string column in ChildProjection)
				{
					COL = join.Tables["B"].Columns[column];
					if (ChildAlias != null)
						T1.Columns.Add(new DataColumn(ChildAlias[col] == "" ? COL.ColumnName : ChildAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}

				//Extract records from relationship
				foreach (DataRow ParentRow in join.Tables["A"].Rows)
				{
					col = 0;
					foreach (DataRow ChildRow in ParentRow.GetChildRows("InnerJoin"))
					{
						object[] Values = new object[T1.Columns.Count];
						foreach (string column in ParentProjection)
						{
							T1.Columns[col].DataType = join.Tables["A"].Columns[column].DataType;
							Values.SetValue(ParentRow[column], col);
							col++;
						}
						foreach (string column in ChildProjection)
						{
							T1.Columns[col].DataType = join.Tables["B"].Columns[column].DataType;
							Values.SetValue(ChildRow[column], col);
							col++;
						}
						T1.Rows.Add(Values);
					}
				}
				return (Copy(T1));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Joins the specified table1.
		/// </summary>
		/// <param name="Table1">The table1.</param>
		/// <param name="Table2">The table2.</param>
		/// <param name="ParentColumn">The parent column.</param>
		/// <param name="ChildColumn">The child column.</param>
		/// <param name="ParentProjection">The parent projection.</param>
		/// <param name="ChildProjection">The child projection.</param>
		/// <returns></returns>
		public static DataTable Join(
			DataTable Table1,
			DataTable Table2,
			string ParentColumn,
			string ChildColumn,
			string[] ParentProjection,
			string[] ChildProjection,
			string[] ParentAlias,
			string[] ChildAlias,
			bool CreateConstraints
			)
		{
			try
			{
				int col = 0;
				DataTable T1 = new DataTable();
				DataSet join = new DataSet("Join");
				DataColumn COL;
				//Add Tables To Join				
				join.Tables.Add(Copy(Table1));
				join.Tables[0].TableName = "A";
				join.Tables.Add(Copy(Table2));
				join.Tables[1].TableName = "B";
				join.Relations.Add("InnerJoin", join.Tables["A"].Columns[ParentColumn], join.Tables["B"].Columns[ChildColumn], CreateConstraints);

				//Build Projection Columns In Table
				col = 0;
				foreach (string column in ParentProjection)
				{
					COL = join.Tables["A"].Columns[column];
					if (ParentAlias != null)
						T1.Columns.Add(new DataColumn(ParentAlias[col] == "" ? COL.ColumnName : ParentAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}
				col = 0;
				foreach (string column in ChildProjection)
				{
					COL = join.Tables["B"].Columns[column];
					if (ChildAlias != null)
						T1.Columns.Add(new DataColumn(ChildAlias[col] == "" ? COL.ColumnName : ChildAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}


				//Extract records from relationship
				foreach (DataRow ParentRow in join.Tables["A"].Rows)
				{
					col = 0;
					foreach (DataRow ChildRow in ParentRow.GetChildRows("InnerJoin"))
					{
						object[] Values = new object[T1.Columns.Count];
						foreach (string column in ParentProjection)
						{
							T1.Columns[col].DataType = join.Tables["A"].Columns[column].DataType;
							Values.SetValue(ParentRow[column], col);
							col++;
						}
						foreach (string column in ChildProjection)
						{
							T1.Columns[col].DataType = join.Tables["B"].Columns[column].DataType;
							Values.SetValue(ChildRow[column], col);
							col++;
						}
						T1.Rows.Add(Values);
					}
				}
				//Returning Table
				return (Copy(T1));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Joins the specified table1.
		/// </summary>
		/// <param name="Table1">The table1.</param>
		/// <param name="Table2">The table2.</param>
		/// <param name="ParentColumns">The parent columns.</param>
		/// <param name="ChildColumns">The child columns.</param>
		/// <param name="ParentProjection">The parent projection.</param>
		/// <param name="ChildProjection">The child projection.</param>
		/// <returns></returns>
		public static DataTable Join(
			DataTable Table1,
			DataTable Table2,
			string[] ParentColumns,
			string[] ChildColumns,
			string[] ParentProjection,
			string[] ChildProjection,
			string[] ParentAlias,
			string[] ChildAlias,
			bool CreateConstraints
			)
		{
			try
			{
				int col = 0;
				DataTable T1 = new DataTable();
				DataColumn COL;
				DataColumn[] parentColumns = new DataColumn[ParentColumns.Length];
				DataColumn[] childColumns = new DataColumn[ChildColumns.Length];

				//Add Tables To Join
				DataSet join = new DataSet("Join");
				join.Tables.Add(Copy(Table1));
				join.Tables[0].TableName = "A";
				join.Tables.Add(Copy(Table2));
				join.Tables[1].TableName = "B";

				//Build Key Columns Arrays
				foreach (string column in ParentColumns)
				{
					parentColumns.SetValue(join.Tables["A"].Columns[column], col);
					col++;
				}
				col = 0;
				foreach (string column in ChildColumns)
				{
					childColumns.SetValue(join.Tables["B"].Columns[column], col);
					col++;
				}
				join.Relations.Add("InnerJoin", parentColumns, childColumns, CreateConstraints);

				//Build Projection Columns In Table
				col = 0;
				foreach (string column in ParentProjection)
				{
					COL = join.Tables["A"].Columns[column];
					if (ParentAlias != null)
						T1.Columns.Add(new DataColumn(ParentAlias[col] == "" ? COL.ColumnName : ParentAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}
				col = 0;
				foreach (string column in ChildProjection)
				{
					COL = join.Tables["B"].Columns[column];
					if (ChildAlias != null)
						T1.Columns.Add(new DataColumn(ChildAlias[col] == "" ? COL.ColumnName : ChildAlias[col], COL.DataType, COL.Expression));
					else
						T1.Columns.Add(new DataColumn(COL.ColumnName, COL.DataType, COL.Expression));
					col++;
				}

				//Extract records from relationship
				foreach (DataRow ParentRow in join.Tables["A"].Rows)
				{
					col = 0;
					foreach (DataRow ChildRow in ParentRow.GetChildRows("InnerJoin"))
					{
						object[] Values = new object[T1.Columns.Count];
						foreach (string column in ParentProjection)
						{
							T1.Columns[col].DataType = join.Tables["A"].Columns[column].DataType;
							Values.SetValue(ParentRow[column], col);
							col++;
						}
						foreach (string column in ChildProjection)
						{
							T1.Columns[col].DataType = join.Tables["B"].Columns[column].DataType;
							Values.SetValue(ChildRow[column], col);
							col++;
						}
						T1.Rows.Add(Values);
					}
				}
				//Returning the resulting table
				return (Copy(T1));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion

		#region Where Filters

		/// <summary>
		/// Evaluates a Single Comparition on DataRow
		/// </summary>
		/// <param name="Row">DataRow to be Filtered</param>
		/// <param name="Field">Field to Compare<</param>
		/// <param name="OP">Relational Operator for Comparition</param>
		/// <param name="Value">Value To Compare</param>
		/// <returns></returns>
		public static bool EvalRow(DataRow Row, string Field, RelationalOperator OP, object Value)
		{
			string field = Convert.ToString(Row[Field]);
			string val = Convert.ToString(Value);
			int compare = field.CompareTo(val);
			switch (OP)
			{
				case RelationalOperator.EQ:
					return compare == 0;
				case RelationalOperator.LK:
					return field.LastIndexOf(val) >= 0;
				case RelationalOperator.GT:
					return compare > 0;
				case RelationalOperator.LT:
					return compare < 0;
				case RelationalOperator.EQGT:
					return compare >= 0;
				case RelationalOperator.EQLT:
					return compare <= 0;
				case RelationalOperator.UNEQ:
					return compare != 0;
				case RelationalOperator.IN:
					return val.LastIndexOf(field) >= 0;
				case RelationalOperator.NOTIN:
					return val.LastIndexOf(field) == -1;
				default:
					return false;
			}

		}

		/// <summary>
		/// Evaluates a Composed Comparition on DataRow
		/// </summary>
		/// <param name="Row">DataRow to be Filtered</param>
		/// <param name="Field1">First Field to Compare</param>
		/// <param name="OP1">Relational Operator for First Comparition</param>
		/// <param name="Value1">First Value to Compare</param>
		/// <param name="LogicalOP">Logical RelationalOperator</param>
		/// <param name="Field2">Second Field to Compare</param>
		/// <param name="OP2">Relational Operator for Second Comparition</param>
		/// <param name="Value2">Second Value To Compare</param>
		/// <returns></returns>
		public static bool EvalRowConditions(DataRow Row, string Field1, RelationalOperator OP1, object Value1, LogicalOperator LogicalOP, string Field2, RelationalOperator OP2, object Value2)
		{
			switch (LogicalOP)
			{
				case LogicalOperator.AND:
					return (EvalRow(Row, Field1, OP1, Value1) & (EvalRow(Row, Field2, OP2, Value2)));
				case LogicalOperator.OR:
					return (EvalRow(Row, Field1, OP1, Value1) | (EvalRow(Row, Field2, OP2, Value2)));
				default:
					return false;
			}
		}

		/// <summary>
		/// Applies a Binary Filter Condition using two Fields
		/// </summary>
		/// <param name="Table">Source DataTable</param>
		/// <param name="Field1">First Field to Compare</param>
		/// <param name="OP1">Relational  Operator for First Comparition</param>
		/// <param name="Value1">First Value to Compare</param>
		/// <param name="LogicalOP">Logical RelationalOperator</param>
		/// <param name="Field2">Second Field to Compare</param>
		/// <param name="OP2">Relational  Operator for Second Comparition</param>
		/// <param name="Value2">Second Value To Compare</param>
		/// <returns></returns>
		public static DataTable Where(DataTable Table, string Field1, RelationalOperator OP1, object Value1, LogicalOperator LogicalOP, string Field2, RelationalOperator OP2, object Value2)
		{
			try
			{
				DataTable tb = Table.Clone();
				foreach (DataRow row in Table.Rows)
				{
					if (EvalRowConditions(row, Field1, OP1, Value1, LogicalOP, Field2, OP2, Value2))
					{
						tb.Rows.Add(row.ItemArray);
					}
				}
				return tb;
			}
			catch
			{
				return null;
			}

		}

		/// <summary>
		/// Applies a Where Condition over a DataTable By one Field Comparation
		/// </summary>
		/// <param name="Table">Source DataTable</param>
		/// <param name="Field">Field To Compare</param>
		/// <param name="OP">Relational Operator To compare</param>
		/// <param name="Value">Value To Compare</param>
		/// <returns></returns>
		public static DataTable Where(DataTable Table, string Field, RelationalOperator OP, object Value)
		{
			try
			{
				DataTable tb = Table.Clone();
				foreach (DataRow row in Table.Rows)
				{
					if (EvalRow(row, Field, OP, Value))
					{
						tb.Rows.Add(row.ItemArray);
					}
				}
				return tb;
			}
			catch
			{
				return null;
			}

		}

		#endregion

		#region Sort & Filter
			public static DataTable Sort(DataTable Table, string SortExpression){
				try
				{
					DataTable tb=Table.Clone();
					DataRow[] rows=Table.Select(string.Empty ,SortExpression);
					foreach (DataRow row in rows){
						tb.Rows.Add(row.ItemArray);  
					}
					return tb.Copy ();

				}
				catch(Exception ex){
					  throw ex;
				}                 				
			}
			public static DataTable Sort(DataTable Table, string WhereExpression,string SortExpression){
				try
				{
					DataTable tb=Table.Clone();
					DataRow[] rows=Table.Select(WhereExpression ,SortExpression);
					foreach (DataRow row in rows)
					{
						tb.Rows.Add(row.ItemArray);  
					}
					return tb.Copy ();

				}
				catch(Exception ex)
				{
					throw ex;
				} 
			}

			public static DataTable Filter(DataTable Table, string WhereExpression){
				try
				{
					DataTable tb=Table.Clone();
					DataRow[] rows=Table.Select(WhereExpression );
					foreach (DataRow row in rows)
					{
						tb.Rows.Add(row.ItemArray);  
					}
					return tb.Copy ();

				}
				catch(Exception ex)
				{
					throw ex;
				} 
			}
		#endregion

		#region General

		/// <summary>
		/// Copies the specified table.
		/// </summary>
		/// <param name="pTable">The table.</param>
		/// <returns></returns>
		public static DataTable Copy(DataTable pTable)
		{
//			DataTable ReturnTable = new DataTable();
//			DataRow NewRow = null;

			try
			{
				return pTable.Copy();
//				ReturnTable = pTable.Clone ();
//
//				foreach(DataRow OldRow in pTable.Rows)
//				{
//					NewRow = ReturnTable.NewRow(); 
//					NewRow.ItemArray = OldRow.ItemArray; 
//					ReturnTable.Rows.Add(NewRow);
//				}

			}
			catch (Exception ex)
			{
				throw ex;
			}

			//return ReturnTable;
		}


		/// <summary>
		/// Adds the calulated column.
		/// </summary>
		/// <param name="pTable">The table.</param>
		/// <param name="pColumnName">Name of the column.</param>
		/// <param name="pDType">Type of the Data Type.</param>
		/// <param name="pExpression">The expression.</param>
		/// <param name="pValue">The value.</param>
		public static void AddCalulatedColumn(DataTable pTable,
		                                      string pColumnName,
		                                      Type pDType,
		                                      string pExpression,
		                                      object pValue
			)
		{
			DataColumn DC = new DataColumn();
			DC.ColumnName = pColumnName;
			DC.DataType = pDType;
			DC.DefaultValue = pValue;
			DC.Expression = pExpression;
			pTable.Columns.Add(DC);
		}

		/// <summary>
		/// Removes the columns.
		/// </summary>
		/// <param name="pDataTable">The p data table.</param>
		/// <param name="pColumns">The p columns.</param>
		/// <returns></returns>
		public static DataTable RemoveColumns(DataTable pDataTable, string[] pColumns)
		{
			try
			{
				for (int i = 0; i < pColumns.Length; i++)
					if (pDataTable.Columns[pColumns[i]] != null) pDataTable.Columns.Remove(pColumns[i]);
				return pDataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Removes the columns.
		/// </summary>
		/// <param name="pDataSet">The p data set.</param>
		/// <param name="pTableIndex">Index of the p table.</param>
		/// <param name="pColumns">The p columns.</param>
		/// <returns></returns>
		public static DataTable RemoveColumns(DataSet pDataSet, int pTableIndex, string[] pColumns)
		{
			try
			{
				DataTable pDataTable = pDataSet.Tables[pTableIndex];
				for (int i = 0; i < pColumns.Length; i++)
					if (pDataTable.Columns[pColumns[i]] != null) pDataTable.Columns.Remove(pColumns[i]);
				return pDataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static DataTable RenameColumns(DataTable pDataTable, string[] pColumnNames)
		{
			try
			{
				int i;
				for (i = 0; i < pDataTable.Columns.Count; i++)
					if (pColumnNames.Length >= i)
						pDataTable.Columns[i].ColumnName = pColumnNames[i];
					else
						break;
				return pDataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion

		#region Union
			public static DataTable Union(DataSet ds, string name ){
				try
				{
					int i;
					DataTable tb1=new DataTable (name);
					if (ds!=null)					
						if (ds.Tables.Count>0)
						{
							tb1 = ds.Tables[0].Clone ();
							for (i=0;i<ds.Tables.Count;i++)
								foreach (DataRow row in ds.Tables[i].Rows ){
									tb1.Rows.Add(row.ItemArray);  
								}
						}				
					return tb1;
				}
				catch{
					throw;
				}
			}
			
		
		#endregion


	}
}