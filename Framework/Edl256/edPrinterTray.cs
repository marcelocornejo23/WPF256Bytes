using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class edPrinterTray
    {
        public int PrintTrayID { get; set; }
        public string Printer { get; set; }
        public string PrinterName { get; set; }
        public string Location { get; set; }
        public int Tray { get; set; }
        public string PrinterTrayName { get; set; }
        public bool IsDefault { get; set; }
        public int OrdNum { get; set; }
        public int OrdTray { get; set; }
    }
}
