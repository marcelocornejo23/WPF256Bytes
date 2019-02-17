using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpf256.Reports
{
    public class rpSetting
    {
        public byte[] ImgHeader { get; set; }
        public byte[] ImgFooter { get; set; }
        public string CompanyName { get; set; }
        public string AppName { get; set; }
        public string ReportTitle { get; set; }
        public string ReportParams { get; set; }
        public string OtherData1 { get; set; }
        public string OtherData2 { get; set; }
        public string OtherData3 { get; set; }
        public string OtherData4 { get; set; }
        public string OtherData5 { get; set; }
    }
}
