using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daSalesManagers : Bdl256.bdRegs
    {
        public daSalesManagers()
        {
            spGetList = "[sal].[uspGetSalesManagers]";
            spGetData = "[sal].[uspGetRegsSalesManagers]";
            spUpdData = "[sal].[uspUpdRegsSalesManagers]";
        }
    }
}
