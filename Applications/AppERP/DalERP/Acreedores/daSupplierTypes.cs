using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daSupplierTypes : Bdl256.bdINPC
    {
        public daSupplierTypes()
        {
            spGetList = "[pur].[uspGetSupplierTypes]";
            spGetData = "[pur].[uspGetCrudSupplierTypes]";
            spAddData = "[pur].[uspAddCrudSupplierTypes]";
            spUpdData = "[pur].[uspUpdCrudSupplierTypes]";
            spDelData = "[pur].[uspDelCrudSupplierTypes]";
            spActData = "[pur].[uspActCrudSupplierTypes]";
        }
    }

    #region SupplierTypesSupp
    public class daSupplierTypesSupp : Bdl256.bdGetCollection
    {
        public daSupplierTypesSupp()
        {
            spGetList = "[pur].[uspGetSupplierTypesSupp]";
        }
    }
    #endregion
}

