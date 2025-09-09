using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brAppDocTyp
    {
        #region GetList
        public List<EdlERP.enAppDocTyp> GetList(string DocTyp, string Doc, string UserLog)
        {
            List<EdlERP.enAppDocTyp> oEntities = new List<EdlERP.enAppDocTyp>();
            try
            {
                DalERP.daAppDocTyp oDal = new DalERP.daAppDocTyp();
                DataTable dt = oDal.GetList(DocTyp, Doc, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enAppDocTyp oEntity = new EdlERP.enAppDocTyp();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dr["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dr["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dr["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dr["PosCopies"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterUpdate"]);
                    oEntity.EmailAttachments = Bdl256.fnHelper.ConvertToBool(dr["EmailAttachments"]);
                    oEntity.EmailSubject = dr["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dr["EmailBody"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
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
    public class brAppDocs
    {
        #region GetList
        public List<EdlERP.enAppDoc> GetList(string UserLog)
        {
            List<EdlERP.enAppDoc> oEntities = new List<EdlERP.enAppDoc>();
            try
            {
                DalERP.daAppDocs oDal = new DalERP.daAppDocs();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enAppDoc oEntity = new EdlERP.enAppDoc();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dr["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dr["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dr["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dr["PosCopies"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterUpdate"]);
                    oEntity.EmailAttachments = Bdl256.fnHelper.ConvertToBool(dr["EmailAttachments"]);
                    oEntity.EmailSubject = dr["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dr["EmailBody"].ToString().Trim();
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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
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
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dr["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dr["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dr["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dr["PosCopies"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterUpdate"]);
                    oEntity.EmailAttachments = Bdl256.fnHelper.ConvertToBool(dr["EmailAttachments"]);
                    oEntity.EmailSubject = dr["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dr["EmailBody"].ToString().Trim();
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
        //revisar aqui tuve que usar override y brcash new
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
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
        //revisar aqui tuve que usar override y brcash new
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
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

    public class brRegsAppDocs
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlERP.dgAppDoc> oCollection, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlERP.dgAppDoc> oEntities = new Edl256.FullObservableCollection<EdlERP.dgAppDoc>();
                DalERP.daRegsAppDocs oDal = new DalERP.daRegsAppDocs();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgAppDoc oEntity = new EdlERP.dgAppDoc();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
                    oEntity.PrintFormName = dr["PrintFormName"].ToString().Trim();
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dr["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dr["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dr["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dr["PosCopies"]);
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dr["PDFPrinter"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dr["PrintPreview"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["PrintAfterUpdate"]);
                    oEntity.EmailAfterInsert = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterInsert"]);
                    oEntity.EmailAfterUpdate = Bdl256.fnHelper.ConvertToBool(dr["EmailAfterUpdate"]);
                    oEntity.EmailAttachments = Bdl256.fnHelper.ConvertToBool(dr["EmailAttachments"]);
                    oEntity.EmailSubject = dr["EmailSubject"].ToString().Trim();
                    oEntity.EmailBody = dr["EmailBody"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocType).ThenBy(x => x.DocTyp));
                string doctype = "";
                int alternationindex = 1;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if (oCollection[i].DocType != doctype)
                    {
                        doctype = oCollection[i].DocType;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oCollection[i].AlternationIndex = alternationindex;
                }
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.FullObservableCollection<EdlERP.dgAppDoc> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.daRegsAppDocs oDal = new DalERP.daRegsAppDocs();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgAppDoc/dgAppDoc";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
