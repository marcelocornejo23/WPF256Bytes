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
       public int StockCri { get; set; }
       public int InfDays { get; set; }
       public string RevLet { get; set; }
       public int RevPto { get; set; }
       public int FavPto { get; set; }
       public string FavLet { get; set; }
    }
    #endregion
}
