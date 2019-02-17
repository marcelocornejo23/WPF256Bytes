using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daAssemblyMenu : Bdl256.bdRegs
    {
        public daAssemblyMenu()
        {
            spGetList = "[dbo].[uspGetAssemblyMenu]";
            spGetData = "[dbo].[uspGetRegsAssemblyMenu]";
            spUpdData = "[dbo].[uspUpdRegsAssemblyMenu]";
        }
    }
}
