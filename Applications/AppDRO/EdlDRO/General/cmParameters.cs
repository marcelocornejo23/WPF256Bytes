using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enParameters
    public class enParameters : Edl256.enParameters
    {
        public string PrintFormName { get; set; }
        public bool PDFPrinter { get; set; }
        public int Copies { get; set; }
        public int CopDif { get; set; }
        public DateTime SntDateIni { get; set; }
    }
    #endregion
}
