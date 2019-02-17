using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daUnitsOfMeasurement : Bdl256.bdINPC
    {
        public daUnitsOfMeasurement()
        {
            spGetList = "[alf].[uspGetUnitsOfMeasurement]";
            spGetData = "[alf].[uspGetCrudUnitsOfMeasurement]";
            spAddData = "[alf].[uspAddCrudUnitsOfMeasurement]";
            spUpdData = "[alf].[uspUpdCrudUnitsOfMeasurement]";
            spDelData = "[alf].[uspDelCrudUnistOfMeasurement]";
        }
    }
}

