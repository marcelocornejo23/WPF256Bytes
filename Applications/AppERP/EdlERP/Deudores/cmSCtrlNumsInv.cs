using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region rpCtrlNumsInv
    public class rpCtrlNumsInv: Edl256.cmReps
    {
        public int CbteTipo { get; set; }
        public int DocPto { get; set; }
    }
    #endregion

    #region enCtrlNumsInv
    public class enCtrlNumsInv 
    {
        public DateTime DocDate;
        public string Doc;
        public int CbteTipo;
        public int DocPto;
        public int DocNum;
    }
    #endregion
}
