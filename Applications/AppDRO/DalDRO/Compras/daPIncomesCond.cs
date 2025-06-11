using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Compras
{
    public class daIncomesCond : Bdl256.bdINPC
    {
        public daIncomesCond()
        {
            spGetList = "[pur].[uspGetIncomesCond]";
            spGetData = "[pur].[uspGetCrudIncomesCond]";
            spAddData = "[pur].[uspAddCrudIncomesCond]";
            spUpdData = "[pur].[uspUpdCrudIncomesCond]";
            spDelData = "[pur].[uspDelCrudIncomesCond]";
        }
    }
}

