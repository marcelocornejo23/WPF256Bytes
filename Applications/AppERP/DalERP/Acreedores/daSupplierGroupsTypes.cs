using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daSupplierGroupsTypes : Bdl256.bdINPC
    {
        public daSupplierGroupsTypes()
        {
            spGetList = "[pur].[uspGetSupplierGroupsTypes]";
            spGetData = "[pur].[uspGetCrudSupplierGroupsTypes]";
            spAddData = "[pur].[uspAddCrudSupplierGroupsTypes]";
            spUpdData = "[pur].[uspUpdCrudSupplierGroupsTypes]";
            spDelData = "[pur].[uspDelCrudSupplierGroupsTypes]";
            spActData = "[pur].[uspActCrudSupplierGroupsTypes]";
        }
    }
}
