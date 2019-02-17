using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daSalesPersons : Bdl256.bdRegs
    {
        public daSalesPersons()
        {
            spGetList = "[sal].[uspGetSalesPersons]";
            spGetData = "[sal].[uspGetRegsSalesPersons]";
            spUpdData = "[sal].[uspUpdRegsSalesPersons]";
        }
    }
}
