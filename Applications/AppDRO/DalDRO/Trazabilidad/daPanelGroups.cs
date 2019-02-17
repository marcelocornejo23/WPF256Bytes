using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Trazabilidad
{
    public class daPanelGroups : Bdl256.bdINPC
    {
        public daPanelGroups()
        {
            spGetList = "[snt].[uspGetPanelGroups]";
            spGetData = "[snt].[uspGetCrudPanelGroups]";
            spAddData = "[snt].[uspAddCrudPanelGroups]";
            spUpdData = "[snt].[uspUpdCrudPanelGroups]";
            spDelData = "[snt].[uspDelCrudPanelGroups]";
            spActData = "[snt].[uspActCrudPanelGroups]";
        }
    }
}

