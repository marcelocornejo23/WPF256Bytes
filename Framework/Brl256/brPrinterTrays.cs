using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Brl256
{
    public class brPrinterTrays
    {
        #region GetList
        public List<Edl256.edPrinterTray> GetList(string PrintFormName, string ComputerName, 
            int MenuID, string UserLog)
        {
            List<Edl256.edPrinterTray> oEntities = new List<Edl256.edPrinterTray>();
            try
            {
                Dal256.daPrinterTrays oDal = new Dal256.daPrinterTrays();
                DataTable dt = oDal.GetList(PrintFormName, ComputerName, MenuID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edPrinterTray oEntity = new Edl256.edPrinterTray();
                    oEntity.PrintTrayID = Bdl256.fnHelper.ConvertToInt32(dr["PrintTrayID"]);
                    oEntity.Printer = dr["Printer"].ToString().Trim();
                    oEntity.PrinterTrayName = dr["PrinterTrayName"].ToString().Trim();
                    oEntity.PrinterName = dr["PrinterName"].ToString().Trim();
                    oEntity.Location = dr["Location"].ToString().Trim();
                    oEntity.Tray = Bdl256.fnHelper.ConvertToInt32(dr["Tray"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.OrdTray = Bdl256.fnHelper.ConvertToInt32(dr["OrdTray"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }
}
