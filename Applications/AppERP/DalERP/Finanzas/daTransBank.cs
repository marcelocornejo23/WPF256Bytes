using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Finanzas
{
    public class daTransBank : Bdl256.bdINPC
    {
        public daTransBank()
        {
            spGetList = "[sal].[uspGetTransBank]";
            spGetData = "[sal].[uspGetDocsTransBank]";
            spAddData = "[sal].[uspAddDocsTransBank]";
            spUpdData = "[sal].[uspUpdDocsTransBank]";
            spDelData = "[sal].[uspDelDocsTransBank]";
            spActData = "[sal].[uspActDocsTransBank]";
        }
    }
}
