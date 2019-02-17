using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace BrlSRV
{
    public class brServices
    {
        #region GetServiceParams
        public string GetServiceParams(EdlSRV.Service obj, string UserLog)
        {
            string RetVal = "";
            try
            {
                DalSRV.Services oDal = new DalSRV.Services();
                DataTable dt = oDal.GetServiceParams(obj.ServiceID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    obj.ServiceName = dr["Name"].ToString().Trim();
                    obj.Prioridad = Bdl256.fnHelper.ConvertToInt32(dr["Prioridad"]);
                    obj.LogResponse = dr["LogResponse"].ToString().Trim();
                    obj.Testing = Bdl256.fnHelper.ConvertToBool(dr["Testing"]);
                    obj.InProcess = Bdl256.fnHelper.ConvertToBool(dr["InProcess"]);
                    obj.Automatic = Bdl256.fnHelper.ConvertToBool(dr["Automatic"]);
                    bool addemail = true;
                    string email = dr["Email"].ToString().Trim();
                    foreach (EdlSRV.Notification item in obj.Notifications)
                    {
                        if (email == item.Email)
                        {
                            addemail = false;
                            break;
                        }
                    }
                    if (addemail)
                    {
                        obj.Notifications.Add(new EdlSRV.Notification()
                        {
                            Email = email,
                            NotifyOk = Convert.ToBoolean(dr["NotifyOk"]),
                            NotifyErr = Convert.ToBoolean(dr["NotifyErr"]),
                            NotifyLog = Convert.ToBoolean(dr["NotifyLog"])
                        });
                    }
                    bool addparam = true;
                    string paramname = dr["ParamName"].ToString().Trim();
                    foreach (EdlSRV.ServiceParam item in obj.InitParams)
                    {
                        if (paramname == item.ParamName)
                        {
                            addparam = false;
                            break;
                        }
                    }
                    if (addparam)
                    {
                        obj.InitParams.Add(new EdlSRV.ServiceParam()
                        {
                            ParamName = paramname,
                            ParamValue = dr["ParamValue"].ToString().Trim()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdServiceLogs
        public string UpdServiceLog(EdlSRV.Service ObjSrv, EdlSRV.ServiceLog ObjLog, string UserLog)
        {
            string RetVal = "";
            try
            {
                string XmlPath = "ServiceLog";
                string XmlData = Bdl256.bdHelper.SerializeObjectToXML(ObjLog);
                DalSRV.Services oDal = new DalSRV.Services();
                RetVal = oDal.UpdServiceLogs(XmlPath, XmlData, UserLog);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            ObjLog.Msg = ObjLog.Msg + RetVal;
            try
            {
                string ToAddress = "";
                foreach (EdlSRV.Notification item in ObjSrv.Notifications)
                {
                    if (ObjLog.InfLog)
                    {
                        if (item.NotifyLog)
                            ToAddress = ToAddress + item.Email + ";";
                    }
                    else
                    {
                        if ((ObjLog.ProcOk & item.NotifyOk) || (!ObjLog.ProcOk & item.NotifyErr))
                        {
                            ToAddress = ToAddress + item.Email + ";";
                        }
                    }
                }

                string Subject = ObjSrv.ServiceName + " - SERVICIO PROCESADO " + (ObjLog.ProcOk ? "SATISFACTORIAMENTE " : "CON ERRORES ");
                string Body = ObjLog.Params + Environment.NewLine + ObjLog.Response + Environment.NewLine + ObjLog.Msg;
                string Priority = "N";
                switch (ObjSrv.Prioridad)
                {
                    case 1:
                        Priority = "H";
                        break;
                    case 3:
                        Priority = "L";
                        break;
                }

                if (ToAddress.Length > 0)
                {
                    ToAddress = ToAddress.Substring(0, ToAddress.Length - 1);
                    Bdl256.EmailHelper.Send(ToAddress, Subject, Body, Priority);
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region GetServiceProcess
        public List<EdlSRV.ServiceProcess> GetServiceProcess(int ServiceID, string UserLog)
        {
            List<EdlSRV.ServiceProcess> RetVal = new List<EdlSRV.ServiceProcess>();
            try
            {
                DalSRV.Services oDal = new DalSRV.Services();
                DataTable dt = oDal.GetServiceProcess(ServiceID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    RetVal.Add(new EdlSRV.ServiceProcess()
                    {
                        ServiceID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceID"]),
                        ItemID = dr["ItemID"].ToString().Trim()
                    });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region AddServiceProcess
        public string AddServiceProcess(List<EdlSRV.ServiceProcess> oCollection, string UserLog)
        {
            string RetVal = "";
            try
            {
                string XmlPath = "ArrayOfServiceProcess/ServiceProcess";
                string XmlData = Bdl256.bdHelper.SerializeObjectToXML(oCollection);
                DalSRV.Services oDal = new DalSRV.Services();
                RetVal = oDal.AddServiceProcess(XmlPath, XmlData, UserLog);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdServiceProcess
        public string UpdServiceProcess(List<EdlSRV.ServiceProcess> oCollection, string UserLog)
        {
            string RetVal = "";
            try
            {
                string XmlPath = "ArrayOfServiceProcess/ServiceProcess";
                string XmlData = Bdl256.bdHelper.SerializeObjectToXML(oCollection);
                DalSRV.Services oDal = new DalSRV.Services();
                RetVal = oDal.UpdServiceProcess(XmlPath, XmlData, UserLog);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion
    }
}
