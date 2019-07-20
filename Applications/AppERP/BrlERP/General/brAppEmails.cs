using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brAppCrudEmails
    {
        #region GetList
        public void GetList(Edl256.FullObservableCollection<EdlERP.dgEntityContact> oCollection, string EntityType, int EntityID, string UserLog)
        {
            List<EdlERP.dgEntityContact> oEntities = new List<EdlERP.dgEntityContact>();
            try
            {
                string InfTyp = "";
                string DocTyp = "";
                DalERP.daAppCrudEmail oDal = new DalERP.daAppCrudEmail();
                DataTable dt = oDal.GetList(EntityType, EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityContact oEntity = new EdlERP.dgEntityContact();
                    oEntity.InfTyp = dr["InfTyp"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.InfName = dr["InfName"].ToString().Trim();
                    oEntity.EntityID = Convert.ToInt32(dr["EntityID"].ToString());
                    if (InfTyp != oEntity.InfTyp || DocTyp != oEntity.DocTyp)
                    {
                        InfTyp = oEntity.InfTyp;
                        DocTyp = oEntity.DocTyp;
                        foreach (DataRow dx in dt.Rows)
                        {
                            string inftyp = dx["InfTyp"].ToString().Trim();
                            string doctyp = dx["DocTyp"].ToString().Trim();
                            EdlERP.dgEmailContact oEmail = new EdlERP.dgEmailContact();
                            oEmail.Email = dx["Email"].ToString().Trim();
                            oEmail.Active = Bdl256.fnHelper.ConvertToBool(dx["Active"]);
                            if (!String.IsNullOrEmpty(oEmail.Email) & InfTyp == inftyp & DocTyp == doctyp)
                            {
                                oEntity.Emails.Add(oEmail);
                            }
                        }
                        oEntities.Add(oEntity);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            oCollection.AddRange(oEntities.OrderBy(x => x.InfName).ToList());
        }        
        #endregion
    }
}
