using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppWPF
{
    public partial class cnRepsUsers : Wpf256.cnReps
    {
        public cnRepsUsers()
        {
            EdlWPF.rfUser def = new EdlWPF.rfUser();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlWPF.rfUser();
            ReportTypes.Add(new Edl256.edReportType { Name = "USUARIOS" });
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlWPF.rfUser obj = (EdlWPF.rfUser)_oEntContext;
                BrlWPF.brUsers oBiz = new BrlWPF.brUsers();
                List<EdlWPF.cmUser> oCol=oBiz.RepData(obj.Filter, obj.UserGroupID, obj.UserProfileID,
                    Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.UserGroupName).ThenBy(x=>x.UserProfileID).ThenBy(x => x.UserName);
                Reports.dsRepUtilidades.dtUsersDataTable dt = new Reports.dsRepUtilidades.dtUsersDataTable();
                foreach (EdlWPF.cmUser oEnt in SortedList)
                {
                    dt.AdddtUsersRow(Wpf256.BaseHelper.StrZero(oEnt.UserID, 3),
                        oEnt.UserName, 
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                        oEnt.Resolution,
                        oEnt.FormZoom,
                        oEnt.UserGroupName,
                        oEnt.UserProfileName);
                }
                oCF.Clear();
                FormRep.BuildReport(new Reports.rpUsers(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        public override void Debug()
        {
            EdlWPF.rfUser obj = (EdlWPF.rfUser)_oEntContext;
        }
    }
}