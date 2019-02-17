using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daAdjustmentsAcc : Bdl256.bdINPC
    {
        public daAdjustmentsAcc()
        {
            spGetList = "[sal].[uspGetAdjustmentsAcc]";
            spGetData = "[sal].[uspGetDocsAdjustmentsAcc]";
            spAddData = "[sal].[uspAddDocsAdjustmentsAcc]";
            spUpdData = "[sal].[uspUpdDocsAdjustmentsAcc]";
            spDelData = "[sal].[uspDelDocsAdjustmentsAcc]";
            spActData = "[sal].[uspActDocsAdjustmentsAcc]";
        }
    }
}

