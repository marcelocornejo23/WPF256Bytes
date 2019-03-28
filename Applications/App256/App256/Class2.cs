using Microsoft.Office.Interop.Excel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace App256
{
    public class ExportToExcel<T>
    {
        public List<T> dataToPrint;
        // Excel object references.
        public Microsoft.Office.Interop.Excel.Application excelApp = null;
        public Workbooks books = null;
        public Workbook book = null;
        public Sheets sheets = null;
        public Worksheet sheet = null;
        public Range range = null;
        private Font font = null;
        // Optional argument variable
        public object optionalValue = Missing.Value;
        public SaveFileDialog saveFileDialog = new SaveFileDialog();
        public bool imprimirEncabezado = true;

        // Si el header viene con datos quiere decir que con ellos cargo el encabezado
        // Para cargar los mismos 
        // List<object> objHeaders = new List<object>
        // objHeaders.Add("NombreEncabezado")
        // header = objHeaders.ToArray();
        public object[] header;

        /// Generate report and sub functions
        public void GenerateReport()
        {
            try
            {
                if (dataToPrint != null)
                {
                    if (dataToPrint.Count != 0)
                    {
                        Mouse.SetCursor(Cursors.Wait);
                        CreateExcelRef();
                        FillSheet();
                        SaveReport();
                        OpenReport();
                        Mouse.SetCursor(Cursors.Arrow);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al generar el archivo.");
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        public void GenerateReport(string FileName)
        {
            try
            {
                if (dataToPrint != null)
                {
                    if (dataToPrint.Count != 0)
                    {
                        //CreateExcelRef();
                        //FillSheet();
                        SaveReport(FileName);
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        /// Guardar archivo Excel
        private void SaveReport()
        {
            DateTime hoy = DateTime.Now;
            saveFileDialog.Title = "Guardar Archivo";
            excelApp.DisplayAlerts = false;

            if (saveFileDialog.ShowDialog() == true)
            {
                if (saveFileDialog.SafeFileName.Contains(".xlsx"))
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookDefault);
                }
                else if (saveFileDialog.SafeFileName.Contains(".csv"))
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlCSVWindows);
                }
                else
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookNormal);
                }
            }
        }

        public void SaveReport(string FileName)
        {
            try
            {
                if (FileName.Contains(".xlsx"))
                {
                    book.SaveAs(FileName, XlFileFormat.xlWorkbookDefault);
                }
                else if (FileName.Contains(".csv"))
                {
                    book.SaveAs(FileName, XlFileFormat.xlCSVWindows);
                }
                else
                {
                    book.SaveAs(FileName, XlFileFormat.xlWorkbookNormal);
                }

                book.Close(true);
            }
            catch (Exception)
            {
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        /// Make Microsoft Excel application visible
        private void OpenReport()
        {
            excelApp.Visible = true;
        }

        /// Populate the Excel sheet
        public void FillSheet()
        {
            if (imprimirEncabezado)
            {
                if (header != null)
                {
                    AddExcelRows("A1", 1, header.Length, header);
                    WriteData();
                }
                else
                {
                    header = CreateHeader();
                    WriteData(header);
                }
            }
            else
            {
                WriteData();
            }
        }

        /// Write data into the Excel sheet
        /// En este caso se utiliza el encabezado por defecto, con los campos de la clase
        private void WriteData(object[] header)
        {
            object[,] objData = new object[dataToPrint.Count, header.Length];

            for (int j = 0; j < dataToPrint.Count; j++)
            {
                var item = dataToPrint[j];
                for (int i = 0; i < header.Length; i++)
                {
                    var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                    objData[j, i] = (y == null) ? "" : y.ToString();
                }
            }

            AddExcelRows("A2", dataToPrint.Count, header.Length, objData);
            AutoFitColumns("A1", dataToPrint.Count + 1, header.Length);
        }

        /// Write data into the Excel sheet
        /// En este caso se valida si el usuario creo un encabezado o si es sin encabezado
        private void WriteData()
        {
            //range.Columns.NumberFormat = "@";
            //sheet.Columns("H").NumberFormat = "@";
            //sheet.Columns("P").NumberFormat = "@";

            if (header != null)
            {
                PropertyInfo[] headerInfo = typeof(T).GetProperties();
                // Create an array for the headers and add it to the
                List<object> objHeaders = new List<object>();
                for (int n = 0; n < headerInfo.Length; n++)
                {
                    objHeaders.Add(headerInfo[n].Name);
                }
                header = objHeaders.ToArray();
                object[,] objData = new object[dataToPrint.Count, header.Length];
                for (int j = 0; j < dataToPrint.Count; j++)
                {
                    var item = dataToPrint[j];
                    for (int i = 0; i < header.Length; i++)
                    {
                        var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                        objData[j, i] = (y == null) ? "" : y.ToString();
                    }
                }
                AddExcelRows("A2", dataToPrint.Count, header.Length, objData);
            }
            else
            {
                PropertyInfo[] headerInfo = typeof(T).GetProperties();
                // Create an array for the headers and add it to the
                List<object> objHeaders = new List<object>();
                for (int n = 0; n < headerInfo.Length; n++)
                {
                    objHeaders.Add(headerInfo[n].Name);
                }
                header = objHeaders.ToArray();
                object[,] objData = new object[dataToPrint.Count, header.Length];
                for (int j = 0; j < dataToPrint.Count; j++)
                {
                    var item = dataToPrint[j];
                    for (int i = 0; i < header.Length; i++)
                    {
                        var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                        objData[j, i] = (y == null) ? "" : y.ToString();
                    }
                }
                AddExcelRows("A1", dataToPrint.Count, header.Length, objData);
            }
            AutoFitColumns("A1", dataToPrint.Count, header.Length);
        }

        /// Method to make columns auto fit according to data
        private void AutoFitColumns(string startRange, int rowCount, int colCount)
        {
            range = sheet.get_Range(startRange, optionalValue);
            range = range.get_Resize(rowCount, colCount);
            range.Columns.AutoFit();
        }

        /// Create header from the properties
        private object[] CreateHeader()
        {
            PropertyInfo[] headerInfo = typeof(T).GetProperties();
            // Create an array for the headers and add it to the
            // worksheet starting at cell A1.
            List<object> objHeaders = new List<object>();
            for (int n = 0; n < headerInfo.Length; n++)
            {
                objHeaders.Add(headerInfo[n].Name);
            }
            var headerToAdd = objHeaders.ToArray();
            AddExcelRows("A1", 1, headerToAdd.Length, headerToAdd);
            SetHeaderStyle();
            return headerToAdd;
        }

        /// Set Header style as bold
        private void SetHeaderStyle()
        {
            font = range.Font;
            font.Bold = true;
        }

        /// Method to add an excel rows
        private void AddExcelRows(string startRange, int rowCount, int colCount, object values)
        {
            range = sheet.get_Range(startRange, optionalValue);
            range = range.get_Resize(rowCount, colCount);
            //range.Columns["H:H"].NumberFormat = "@";
            //range.Columns["P:P"].NumberFormat = "@";
            range.Columns.NumberFormat = "@";
            range.set_Value(optionalValue, values);
        }

        /// Create Excel application parameters instances
        private void CreateExcelRef()
        {
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            books = (Workbooks)excelApp.Workbooks;
            book = (Workbook)(books.Add(optionalValue));
            sheets = (Sheets)book.Worksheets;
            sheet = (Worksheet)(sheets.get_Item(1));
        }

        /// Release unused COM objects
        private void ReleaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show(ex.Message.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }

    public class ExcelADO<T>
    {
        public List<T> dataToPrint;

        public OleDbConnectionStringBuilder cb = new OleDbConnectionStringBuilder();

        public void Conexion(string FileName)
        {
            //Creamos la cadena de conexión con el fichero excel
            cb.DataSource = FileName;

            if (Path.GetExtension(FileName).ToUpper() == ".XLS")
            {
                cb.Provider = "Microsoft.Jet.OLEDB.4.0";
                cb.Add("Extended Properties", "Excel 8.0;HDR=YES;IMEX=0;");
            }
            else if (Path.GetExtension(FileName).ToUpper() == ".XLSX")
            {
                cb.Provider = "Microsoft.ACE.OLEDB.12.0";
                cb.Add("Extended Properties", "Excel 12.0 Xml;HDR=YES;IMEX=0;");
            }
        }

        public void Read(string file)
        {
            OleDbDataAdapter da = new OleDbDataAdapter();
            OleDbConnection conexion = new OleDbConnection();

            System.Data.DataTable dt = new System.Data.DataTable();

            string ext = Path.GetExtension(file).ToLower();
            if (ext.Trim() == ".xls")
            {
                conexion = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + file + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"");
            }
            else if (ext.Trim() == ".xlsx")
            {
                conexion = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + file + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"");
            }

            #region Buscar 1º Hoja Excel
            conexion.Open();
            string Sheet1 = "";
            System.Data.DataTable dtSchema = conexion.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            foreach (DataRow item in dtSchema.Rows)
            {
                if (item["TABLE_NAME"].ToString().Contains("$"))//checks whether row contains '_xlnm#_FilterDatabase' or sheet name(i.e. sheet name always ends with $ sign)
                {
                    Sheet1 = item["TABLE_NAME"].ToString();
                    break;
                }
            }

            da = new System.Data.OleDb.OleDbDataAdapter("SELECT * FROM [" + Sheet1 + "]", conexion);
            #endregion Buscar 1º Hoja Excel

            da.Fill(dt);
        }

        public void CreateSheet(string Hoja, object[] header)
        {
            using (OleDbConnection conn = new OleDbConnection(cb.ConnectionString))
            {
                //Abrimos la conexión
                conn.Open();

                //Creamos la ficha
                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"CREATE TABLE [" + Hoja + "]" + "(" + header + ")";
                    cmd.ExecuteNonQuery();
                }

                //Cerramos la conexión
                conn.Close();
            }
        }

        public void InsertData(string Hoja, List<T> Coleccion)
        {
            using (OleDbConnection conn = new OleDbConnection(cb.ConnectionString))
            {
                //Abrimos la conexión
                conn.Open();

                //Creamos la ficha
                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    foreach (var item in Coleccion)
                    {
                        //cmd.CommandText = @"INSERT INTO [" + Hoja + "]" +
                        //    "VALUES (" + 
                        //     "   @IdCoche,
                        //        @Marca,
                        //        @Modelo,
                        //        @FxCompra,
                        //    )";
                        cmd.CommandText = @"INSERT INTO [Coches$]
                            (
                                IdCoche,
                                Marca,
                                Modelo,
                                FxCompra   
                            ) VALUES
                            (
                                @IdCoche,
                                @Marca,
                                @Modelo,
                                @FxCompra,
                            )";
                    }

                    cmd.Parameters.AddWithValue("@IdCoche", 1);
                    cmd.Parameters.AddWithValue("@Marca", "Ferrari");
                    cmd.Parameters.AddWithValue("@Modelo", "599 GTB");
                    cmd.Parameters.AddWithValue("@FxCompra", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }


                //Cerramos la conexión
                conn.Close();
            }
        }
    }
}
