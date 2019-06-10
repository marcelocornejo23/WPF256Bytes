using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daParGanancias : Bdl256.bdRegs
    {
        public daParGanancias()
        {
            spGetData = "[acc].[uspGetRegsParGanancias]";
            spUpdData = "[acc].[uspUpdRegsParGanancias]";
        }
    }
}
