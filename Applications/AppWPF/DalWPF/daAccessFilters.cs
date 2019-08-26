using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daAccessFilters : Bdl256.bdRegs
    {
        public daAccessFilters()
        {
            spGetList = "[dbo].[uspGetAccessFilters]";
            spGetData = "[dbo].[uspGetRegsAccessFilters]";
            spUpdData = "[dbo].[uspUpdRegsAccessFilters]";
        }
    }
}
