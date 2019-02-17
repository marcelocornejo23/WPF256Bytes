using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enParameters
    public class enParameters: Edl256.enParameters
    {
        public int IvaTasaID { get; set; }
        public decimal IvaTasa { get; set; }

        public int IvaTaxIDSal { get; set; }
        public int IvaTaxIDPur { get; set; }

        public bool wsAfipFElect { get; set; }

        public List<enDocNum> DocNums = new List<enDocNum>();
        public List<enIvaTasa> IvaTasas = new List<enIvaTasa>();
        public List<enTaxes> Taxes = new List<enTaxes>();
    }
    #endregion
}
