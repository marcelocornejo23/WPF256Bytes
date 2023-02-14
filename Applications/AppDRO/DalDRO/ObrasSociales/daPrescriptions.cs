using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO.ObrasSociales
{
    public class daPrescriptions : Bdl256.bdINPC
    {
        public daPrescriptions()
        {
            spGetData = "[med].[uspGetDocsPrescriptions]";
            spAddData = "[med].[uspAddDocsPrescriptions]";
            spUpdData = "[med].[uspUpdDocsPrescriptions]";
            spDelData = "[med].[uspDelDocsPrescriptions]";
            spActData = "[med].[uspActDocsPrescriptions]";
        }
    }
}
