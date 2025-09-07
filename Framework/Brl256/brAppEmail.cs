using Edl256;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brAppDocsEmails
    {
        #region GetData
        public void GetData(cmEntityContact oEntity, string UserLog)
        {
            oEntity.Emails.Clear();
            try
            {
                Dal256.daAppDocsEmail oDal = new Dal256.daAppDocsEmail();
                DataTable dt = oDal.GetData(oEntity.DocTyp, oEntity.EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.dgEmailContact oEmail = new Edl256.dgEmailContact();
                    oEmail.Email = dr["Email"].ToString().Trim();
                    oEmail.Active= Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Emails.Add(oEmail);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int RetVal;
            try
            {
                Dal256.daAppDocsEmail oDal = new Dal256.daAppDocsEmail();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEmails = XmlPath + "/Emails/dgEmailContact";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathEmails, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
