using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Estadisticas
{
    #region rpSummary
    public class rpSummary
    {
        public string ParentID { get; set; }
        public string ParentName { get; set; }
        public string EntityID { get; set; }
        public string EntityName { get; set; }
        public string EntityDet { get; set; }
        public decimal Total { get; set; }
    }
    #endregion

    #region rpMonthly
    public class rpMonthly
    {
        public string Periodo { get; set; }
        public int OrdNum { get; set; }
        public string Concepto { get; set; }
        public decimal ENE { get; set; }
        public decimal FEB { get; set; }
        public decimal MAR { get; set; }
        public decimal ABR { get; set; }
        public decimal MAY { get; set; }
        public decimal JUN { get; set; }
        public decimal JUL { get; set; }
        public decimal AGO { get; set; }
        public decimal SEP { get; set; }
        public decimal OCT { get; set; }
        public decimal NOV { get; set; }
        public decimal DIC { get; set; }
    }
    #endregion
}
