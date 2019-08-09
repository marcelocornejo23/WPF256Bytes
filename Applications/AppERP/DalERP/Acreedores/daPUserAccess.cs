using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Acreedores
{
    public class daRegsUserAccess : Bdl256.bdRegs
    {
        public daRegsUserAccess()
        {
            spGetData = "[pur].[uspGetRegsUserAccess]";
            spUpdData = "[pur].[uspUpdRegsUserAccess]";
        }
    }
}
