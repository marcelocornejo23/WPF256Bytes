using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    #region rpDocs
    public class rpDocs
    {
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string DocTyp { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string StdID { get; set; }
        public int EntityID { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion
}
