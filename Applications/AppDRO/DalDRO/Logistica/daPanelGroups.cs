using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Logistica
{
    public class daPanelGroups : Bdl256.bdINPC
    {
        public daPanelGroups()
        {
            spGetList = "[log].[uspGetPanelGroups]";
            spGetData = "[log].[uspGetCrudPanelGroups]";
            spAddData = "[log].[uspAddCrudPanelGroups]";
            spUpdData = "[log].[uspUpdCrudPanelGroups]";
            spDelData = "[log].[uspDelCrudPanelGroups]";
            spActData = "[log].[uspActCrudPanelGroups]";
        }
    }
}

