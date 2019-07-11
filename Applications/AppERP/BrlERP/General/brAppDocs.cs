using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brAppDocs
    {
        #region GetList
        public List<EdlERP.enAppDoc> GetList()
        {
            List<EdlERP.enAppDoc> oEntities = new List<EdlERP.enAppDoc>();
            try
            {
                DalERP.daAppDocs oDal = new DalERP.daAppDocs();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enAppDoc oEntity = new EdlERP.enAppDoc();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CopDif = Bdl256.fnHelper.ConvertToInt32(dr["CopDif"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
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
    public class brCrudAppDocs : Brl256.brINPC
    {
        public brCrudAppDocs()
        {
            _oDal = new DalERP.daAppDocs();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmAppDoc oEntity = new EdlERP.cmAppDoc();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CopDif = Bdl256.fnHelper.ConvertToInt32(dr["CopDif"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetAppDocWFlows
        public void GetAppDocWFlows(Edl256.FullObservableCollection<EdlERP.dgStdWFlow> oCollection, string DocTyp, string UserLog)
        {
            DalERP.daAppDocs oDal = new DalERP.daAppDocs();
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgStdWFlow> oEntities = new Edl256.FullObservableCollection<EdlERP.dgStdWFlow>();
                DataTable dt = oDal.GetAppDocWFlows(DocTyp, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgStdWFlow oEntity = new EdlERP.dgStdWFlow();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.OrdNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daAppDocs oDal = new DalERP.daAppDocs();
            string RetVal = "";
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathStdWFlows = XmlPath + "/StdWFlows/dgStdWFlow";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathStdWFlows, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.daAppDocs oDal = new DalERP.daAppDocs();
            int Flag = -1;
            try
            {
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathStdWFlows = XmlPath + "/StdWFlows/dgStdWFlow";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathStdWFlows, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
