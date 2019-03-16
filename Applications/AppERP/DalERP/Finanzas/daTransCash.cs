using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Finanzas
{
    public class daTransCash : Bdl256.bdINPC
    {
        public daTransCash()
        {
            spGetList = "[sal].[uspGetTransCash]";
            spGetData = "[sal].[uspGetDocsTransCash]";
            spAddData = "[sal].[uspAddDocsTransCash]";
            spUpdData = "[sal].[uspUpdDocsTransCash]";
            spDelData = "[sal].[uspDelDocsTransCash]";
            spActData = "[sal].[uspActDocsTransCash]";
        }
    }
}
