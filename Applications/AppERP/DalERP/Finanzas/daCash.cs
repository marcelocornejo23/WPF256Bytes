using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daCash : Bdl256.bdINPC
    {
        public daCash()
        {
            spGetList = "[fin].[uspGetCash]";
            spGetData = "[fin].[uspGetCrudCash]";
            spAddData = "[fin].[uspAddCrudCash]";
            spUpdData = "[fin].[uspUpdCrudCash]";
            spDelData = "[fin].[uspDelCrudCash]";
            spActData = "[fin].[uspActCrudCash]";
        }
    }

    public class daDocCash : Bdl256.bdDocEnt
    {
        public daDocCash()
        {
            spGetData = "[fin].[uspGetCrudCash]";
            spUpdData = "[fin].[uspUpdDocsCash]";
        }
    }
}

