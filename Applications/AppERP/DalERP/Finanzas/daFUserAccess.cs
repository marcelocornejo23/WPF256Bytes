using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Finanzas
{
    public class daRegsUserAccess : Bdl256.bdRegs
    {
        public daRegsUserAccess()
        {
            spGetData = "[fin].[uspGetRegsUserAccess]";
            spUpdData = "[fin].[uspUpdRegsUserAccess]";
        }
    }
}
