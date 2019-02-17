using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Acreedores
{
    public class daAdjustmentsAcc : Bdl256.bdINPC
    {
        public daAdjustmentsAcc()
        {
            spGetList = "[pur].[uspGetAdjustmentsAcc]";
            spGetData = "[pur].[uspGetDocsAdjustmentsAcc]";
            spAddData = "[pur].[uspAddDocsAdjustmentsAcc]";
            spUpdData = "[pur].[uspUpdDocsAdjustmentsAcc]";
            spDelData = "[pur].[uspDelDocsAdjustmentsAcc]";
            spActData = "[pur].[uspActDocsAdjustmentsAcc]";
            spParData = "[pur].[uspParDocsAdjustmentsAcc]";
        }
    }
}

