using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256.Srv
{
    #region Notification
    public class Notification
    {
        public string Email { get; set; }
        public bool NotifyOk { get; set; }
        public bool NotifyErr { get; set; }
        public bool NotifyLog { get; set; }
    }
    #endregion

    #region Service
    public class Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public int Prioridad { get; set; }
        public string LogResponse { get; set; }
        public bool Testing { get; set; }
        public bool InProcess { get; set; }
        public bool Automatic { get; set; }

        public List<Notification> Notifications = new List<Notification>();
        public List<ServiceParam> InitParams = new List<ServiceParam>();
    }
    #endregion

    #region ServiceLog
    public class ServiceLog
    {
        public int ServiceID { get; set; }
        public string Params { get; set; }
        public string Response { get; set; }
        public bool ProcOk { get; set; }
        public bool InfLog { get; set; }
        public string Msg { get; set; }
    }
    #endregion

    #region ServiceParam
    public class ServiceParam
    {
        public string ParamName { get; set; }
        public string ParamValue { get; set; }
    }
    #endregion

    #region ServiceProcess
    public class ServiceProcess
    {
        public int ServiceID { get; set; }
        public string ItemID { get; set; }
        public DateTime IniDate { get; set; }
        public DateTime EndDate { get; set; }
        public string State { get; set; }
    }
    #endregion
}
