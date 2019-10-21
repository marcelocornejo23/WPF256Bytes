using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP
{
    public class daSalesPersons : Bdl256.bdINPC
    {
        public daSalesPersons()
        {
            spGetList = "[sal].[uspGetSalesPersons]";
            spGetData = "[sal].[uspGetCrudSalesPersons]";
            spAddData = "[sal].[uspAddCrudSalesPersons]";
            spUpdData = "[sal].[uspUpdCrudSalesPersons]";
            spDelData = "[sal].[uspDelCrudSalesPersons]";
            spActData = "[sal].[uspCustCrudSalesPersons]";
        }
    }

    #region SalesPersonsCust
    public class daSalesPersonsCust : Bdl256.bdGetCollection
    {
        public daSalesPersonsCust()
        {
            spGetList = "[sal].[uspGetSalesPersonsCust]";
        }
    }
    #endregion
}
