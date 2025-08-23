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
    public partial class cnRepsPermissions : Wpf256.cnReps
    {
        public cnRepsPermissions()
        {
            EdlWPF.rfPermission def = new EdlWPF.rfPermission();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlWPF.rfPermission();
            ReportTypes.Add(new Edl256.edReportType { Name = "PERMISOS DE USUARIOS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "PERMISOS DE GRUPOS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "PERMISOS ESPECIALES", VerticalOrientation = false });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlWPF.rfPermission obj = (EdlWPF.rfPermission)_oEntContext;
            UserID.IsEnabled = obj.Report == 0 ? true : false;
        }
        #endregion

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            EdlWPF.rfPermission obj = (EdlWPF.rfPermission)_oEntContext;
            switch (obj.Report)
            {
                case 0:
                    BrlWPF.brRegsPermissions oBiz0 = new BrlWPF.brRegsPermissions();
                    List<EdlWPF.cmPermission> oCol0 = await oBiz0.RepData(obj.UserID, obj.UserGroupID, obj.UserProfileID,
                        obj.PadID, false, Wpf256.bcApplication._UserLog, token);
                    var SortedList0 = oCol0.OrderBy(x => x.UserGroupName).ThenBy(x => x.UserProfileID).
                        ThenBy(x => x.UserName).ThenBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum);
                    Reports.dsRepUtilidades.dtPermissionsDataTable dt0 = new Reports.dsRepUtilidades.dtPermissionsDataTable();
                    foreach (EdlWPF.cmPermission oEnt in SortedList0)
                    {
                        dt0.AdddtPermissionsRow(oEnt.UserName,
                            oEnt.UserGroupName,
                            oEnt.UserProfileName,
                            oEnt.UserLevelName,
                            oEnt.PadName,
                            oEnt.MenuName,
                            oEnt.TemplateName,
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsShortCut),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsVisible),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabled),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledQ),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledR),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledU),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledD),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledS),
                            oEnt.IsFilter == 0 ? "" : oEnt.IsFilter.ToString(),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsCustom));
                    }
                    FormRep.BuildReport(new Reports.rpPermissions(), dt0, oCF);
                    break;
                case 1:
                    BrlWPF.brRegsPermissionGroups oBiz1 = new BrlWPF.brRegsPermissionGroups();
                    List<EdlWPF.cmPermission> oCol1 = await oBiz1.RepData(obj.UserGroupID, obj.UserProfileID,
                        obj.PadID, Wpf256.bcApplication._UserLog, token);
                    var SortedList1 = oCol1.OrderBy(x => x.UserGroupName).ThenBy(x => x.UserProfileID).
                        ThenBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum);
                    Reports.dsRepUtilidades.dtPermissionGroupsDataTable dt1 = new Reports.dsRepUtilidades.dtPermissionGroupsDataTable();
                    foreach (EdlWPF.cmPermission oEnt in SortedList1)
                    {
                        dt1.AdddtPermissionGroupsRow(oEnt.UserGroupName,
                            oEnt.UserProfileName,
                            oEnt.UserLevelName,
                            oEnt.PadName,
                            oEnt.MenuName,
                            oEnt.TemplateName,
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsShortCut),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsVisible),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabled),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledQ),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledR),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledU),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledD),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledS));
                    }
                    FormRep.BuildReport(new Reports.rpPermissionGroups(), dt1, oCF);
                    break;
                case 2:
                    BrlWPF.brRegsPermissions oBiz2 = new BrlWPF.brRegsPermissions();
                    List<EdlWPF.cmPermission> oCol2 = await oBiz2.RepData(obj.UserID, obj.UserGroupID, obj.UserProfileID,
                        obj.PadID, true, Wpf256.bcApplication._UserLog, token);
                    var SortedList2 = oCol2.OrderBy(x => x.UserGroupName).ThenBy(x => x.UserProfileID).
                        ThenBy(x => x.UserName).ThenBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum);
                    Reports.dsRepUtilidades.dtPermissionsDataTable dt2 = new Reports.dsRepUtilidades.dtPermissionsDataTable();
                    foreach (EdlWPF.cmPermission oEnt in SortedList2)
                    {
                        dt2.AdddtPermissionsRow(oEnt.UserName,
                            oEnt.UserGroupName,
                            oEnt.UserProfileName,
                            oEnt.UserLevelName,
                            oEnt.PadName,
                            oEnt.MenuName,
                            oEnt.TemplateName,
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsShortCut),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsVisible),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabled),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledQ),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledR),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledU),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledD),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsEnabledS),
                            oEnt.IsFilter == 0 ? "" : oEnt.IsFilter.ToString(),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.IsCustom));
                    }
                    FormRep.BuildReport(new Reports.rpPermissions(), dt2, oCF);
                    break;
            }
        }
        #endregion
    }
}