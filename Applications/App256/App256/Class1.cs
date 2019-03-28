using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bdl256;
using Wpf256;
using Microsoft.Office.Interop.Excel;

namespace App256
{

    public class enPerRetIBTasasExcel
    {
        public string Cuit { get; set; }
        public decimal AlicuotaPer { get; set; }
        public decimal AlicuotaRet { get; set; }
        public string RazonSocial { get; set; }
    }

    public class Toto
    {
        private void WriteExcel()
        {
            ExportToExcel<enPerRetIBTasasExcel> expXLS = new ExportToExcel<enPerRetIBTasasExcel>();

            //expXLS.excelApp = new Microsoft.Office.Interop.Excel.Application();
            //expXLS.books = (Workbooks)expXLS.excelApp.Workbooks;
            //expXLS.book = (Workbook)(expXLS.books.Add(expXLS.optionalValue));
            //expXLS.sheets = (Sheets)expXLS.book.Worksheets;
        }
    }
}
