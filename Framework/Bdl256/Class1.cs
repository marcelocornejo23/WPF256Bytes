using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Interop.Excel;
using Microsoft.Win32;

namespace Bdl256
{
    public class ExportToExcel<T>
    {
        public List<T> dataToPrint;
        // Excel object references.
        private Microsoft.Office.Interop.Excel.Application excelApp = null;
        private Workbooks books = null;
        private Workbook book = null;
        public Sheets sheets = null;
        public Worksheet sheet = null;
        private Range range = null;
        private Font font = null;
        // Optional argument variable
        private object optionalValue = Missing.Value;
        //public SaveFileDialog saveFileDialog = new SaveFileDialog();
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
                        //Mouse.SetCursor(Cursors.Wait);
                        CreateExcelRef();
                        FillSheet();
                        SaveReport();
                        OpenReport();
                        //Mouse.SetCursor(Cursors.Arrow);
                    }
                }
            }
            catch (Exception)
            {
                //MessageBox.Show("Error al generar el archivo.");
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

            book.SaveAs("your-file-name.xls");

            //saveFileDialog.Title = "Guardar Archivo";
            //excelApp.DisplayAlerts = false;

            //if (saveFileDialog.ShowDialog() == true)
            //{
            //    if (saveFileDialog.SafeFileName.Contains(".xlsx"))
            //    {
            //        book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookDefault);
            //    }
            //    else if (saveFileDialog.SafeFileName.Contains(".csv"))
            //    {
            //        book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlCSVWindows);
            //    }
            //    else
            //    {
            //        book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookNormal);
            //    }
            //}
        }

        /// Make Microsoft Excel application visible
        private void OpenReport()
        {
            excelApp.Visible = true;
        }

        /// Populate the Excel sheet
        private void FillSheet()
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
                //MessageBox.Show(ex.Message.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}
