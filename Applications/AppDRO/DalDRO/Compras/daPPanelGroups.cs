using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Compras
{
    public class daPPanelGroups : Bdl256.bdINPC
    {
        public daPPanelGroups()
        {
            spGetList = "[pur].[uspGetPanelGroups]";
            spGetData = "[pur].[uspGetCrudPanelGroups]";
            spAddData = "[pur].[uspAddCrudPanelGroups]";
            spUpdData = "[pur].[uspUpdCrudPanelGroups]";
            spDelData = "[pur].[uspDelCrudPanelGroups]";
            spActData = "[pur].[uspActCrudPanelGroups]";
        }
    }
}

