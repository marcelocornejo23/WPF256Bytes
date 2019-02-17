using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daAdministrationMethods : Bdl256.bdINPC
    {
        public daAdministrationMethods()
        {
            spGetList = "[alf].[uspGetAdministrationMethods]";
            spGetData = "[alf].[uspGetCrudAdministrationMethods]";
            spAddData = "[alf].[uspAddCrudAdministrationMethods]";
            spUpdData = "[alf].[uspUpdCrudAdministrationMethods]";
            spDelData = "[alf].[uspDelCrudAdministrationMethods]";
        }
    }
}

