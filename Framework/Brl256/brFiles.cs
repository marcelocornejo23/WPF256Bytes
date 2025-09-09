using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace Brl256
{
    public class brFiles
    {
        #region GetFiles
        public void GetFiles(Edl256.FullObservableCollection<Edl256.dgFile> oCollection, int MenuID, int ParentID, string UserLog)
        {
            oCollection.Clear();
            Dal256.daFiles oDal = new Dal256.daFiles();
            try
            {
                Edl256.FullObservableCollection<Edl256.dgFile> oEntities = new Edl256.FullObservableCollection<Edl256.dgFile>();
                DataTable dt = oDal.GetData(MenuID, ParentID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.dgFile oEntity = new Edl256.dgFile();
                    oEntity.FileID = Bdl256.fnHelper.ConvertToInt32(dr["FileID"]);
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.ParentID = Bdl256.fnHelper.ConvertToInt32(dr["ParentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Extension = dr["Extension"].ToString().Trim();
                    oEntity.DataBinary = (byte[])dr["DataBinary"];
                    oEntity.FileTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FileTypeID"]);
                    oEntity.FileTypeName = dr["FileTypeName"].ToString().Trim();
                    oEntity.SendEmail = Bdl256.fnHelper.ConvertToBool(dr["SendEmail"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.FileName = !String.IsNullOrEmpty(oEntity.Name.ToString()) & !String.IsNullOrEmpty(oEntity.Extension.ToString()) ?
                        oEntity.Name.ToString() + "." + oEntity.Extension.ToString() : "";
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.FileID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdFiles
        public void UpdFiles(Edl256.FullObservableCollection<Edl256.dgFile> oFiles, string UserLog)
        {
            try
            {
                Dal256.daFiles oDal = new Dal256.daFiles();
                foreach (Edl256.dgFile obj in oFiles)
                {
                    if (obj.DataBinary == null)
                    {
                        obj.Name = System.IO.Path.GetFileNameWithoutExtension(obj.FilePath);
                        obj.FileName = System.IO.Path.GetFileName(obj.FilePath);
                        obj.Extension = System.IO.Path.GetExtension(obj.FilePath).Replace(".", "").ToLower();
                        obj.DataBinary = System.IO.File.ReadAllBytes(obj.FilePath);
                    }
                    oDal.UpdData(obj.FileID, obj.Name, obj.Extension, obj.DataBinary, obj.MenuID, 
                        obj.FileTypeID, obj.ParentID, obj.FlagDelete, obj.SendEmail, UserLog);
                }
                foreach (Edl256.dgFile obj in oFiles)
                {
                    if (obj.DeleteAfterSave)
                    {
                        Edl256.Helper.DeleteFile(obj.FilePath);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region ActFiles
        public void ActFiles(Edl256.FullObservableCollection<Edl256.dgFile> oFiles, string UserLog)
        {
            try
            {
                Dal256.daFiles oDal = new Dal256.daFiles();
                foreach (Edl256.dgFile obj in oFiles)
                {
                    oDal.ActData(obj.FileID, obj.SendEmail, UserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetFilesVar
        public void GetFilesVar(Edl256.FullObservableCollection<Edl256.dgFile> oCollection, int MenuID, string ParentIDList, string UserLog)
        {
            oCollection.Clear();
            Dal256.daFiles oDal = new Dal256.daFiles();
            try
            {
                Edl256.FullObservableCollection<Edl256.dgFile> oEntities = new Edl256.FullObservableCollection<Edl256.dgFile>();
                DataTable dt = oDal.GetFilesVar(MenuID, ParentIDList, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.dgFile oEntity = new Edl256.dgFile();
                    oEntity.FileID = Bdl256.fnHelper.ConvertToInt32(dr["FileID"]);
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.ParentID = Bdl256.fnHelper.ConvertToInt32(dr["ParentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Extension = dr["Extension"].ToString().Trim();
                    oEntity.DataBinary = (byte[])dr["DataBinary"];
                    oEntity.FileTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FileTypeID"]);
                    oEntity.FileTypeName = dr["FileTypeName"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.FileName = !String.IsNullOrEmpty(oEntity.Name.ToString()) & !String.IsNullOrEmpty(oEntity.Extension.ToString()) ?
                        oEntity.Name.ToString() + "." + oEntity.Extension.ToString() : "";
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.FileID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdFilesVar
        public void UpdFilesVar(Edl256.FullObservableCollection<Edl256.dgFile> oFiles, string UserLog)
        {
            try
            {
                foreach (Edl256.dgFile obj in oFiles)
                {
                    if (obj.DataBinary == null)
                    {
                        obj.Name = System.IO.Path.GetFileNameWithoutExtension(obj.FilePath);
                        obj.FileName = System.IO.Path.GetFileName(obj.FilePath);
                        obj.Extension = System.IO.Path.GetExtension(obj.FilePath).Replace(".", "").ToLower();
                        obj.DataBinary = File.ReadAllBytes(obj.FilePath);
                    }
                }
                Dal256.daFiles oDal = new Dal256.daFiles();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oFiles);
                string XmlPath = "ArrayOfDgFile/dgFile";
                oDal.UpdFilesVar(XmlPath, XmlCollection, UserLog);
                string errmsg = "";
                int errfiles = 0;
                foreach (Edl256.dgFile obj in oFiles)
                {
                    try
                    {
                        if (obj.DeleteAfterSave)
                            Edl256.Helper.DeleteFile(obj.FilePath);
                    }
                    catch (Exception ex)
                    {
                        errmsg = errmsg + Environment.NewLine + ex.Message;
                        errfiles++;
                    }
                }
                if (errfiles > 0)
                {
                    errmsg = errfiles == 1 ? "SE PRODUJO UN ERRORR AL INTENTAR ELIMINAR UN ARCHIVO" :
                        ("SE PRODUJERON ERRORES AL INTENTAR ELIMINAR " + errfiles.ToString().Trim() +
                        " ARCHIVOS") + errmsg;
                    throw new Exception(errmsg);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}