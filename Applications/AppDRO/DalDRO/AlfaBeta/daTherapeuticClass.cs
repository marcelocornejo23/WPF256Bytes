using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daTherapeuticClass : Bdl256.bdINPC
    {
        public daTherapeuticClass()
        {
            spGetList = "[alf].[uspGetTherapeuticClass]";
            spGetData = "[alf].[uspGetCrudTherapeuticClass]";
            spAddData = "[alf].[uspAddCrudTherapeuticClass]";
            spUpdData = "[alf].[uspUpdCrudTherapeuticClass]";
            spDelData = "[alf].[uspDelCrudTherapeuticClass]";
        }
    }
}

