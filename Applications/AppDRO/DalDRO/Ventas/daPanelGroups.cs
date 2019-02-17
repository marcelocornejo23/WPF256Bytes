using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Ventas
{
    public class daPanelGroups : Bdl256.bdINPC
    {
        public daPanelGroups()
        {
            spGetList = "[sal].[uspGetPanelGroups]";
            spGetData = "[sal].[uspGetCrudPanelGroups]";
            spAddData = "[sal].[uspAddCrudPanelGroups]";
            spUpdData = "[sal].[uspUpdCrudPanelGroups]";
            spDelData = "[sal].[uspDelCrudPanelGroups]";
            spActData = "[sal].[uspActCrudPanelGroups]";
        }
    }
}

