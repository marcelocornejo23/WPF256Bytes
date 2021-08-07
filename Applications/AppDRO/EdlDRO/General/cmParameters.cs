using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enParameters
    public class enParameters : Edl256.enDocParams
    {
       public DateTime SntDateIni { get; set; }
       public int StockPerCri { get; set; }
       public int ProdUpdDays { get; set; }
    }
    #endregion
}
