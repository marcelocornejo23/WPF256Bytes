using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Deudores
{
    public class daRegsUserAccess : Bdl256.bdRegs
    {
        public daRegsUserAccess()
        {
            spGetData = "[sal].[uspGetRegsUserAccess]";
            spUpdData = "[sal].[uspUpdRegsUserAccess]";
        }
    }
}
