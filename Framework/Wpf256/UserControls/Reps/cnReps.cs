using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Threading.Tasks;

namespace Wpf256
{
    public class cnReps : cnChildForm
    {
        public bool _MdiFormVisible = true;
        public List<Edl256.edReportType> ReportTypes=new List<Edl256.edReportType>();
        public List<Edl256.edReportType> SubRepTypes = new List<Edl256.edReportType>();
        public string ReportSTypes = "";
        public string ReportOrders = "";
        public string ReportOrdSub = "";
        public string ReportDetail = "";
        public string ReportGroups = "";
        public string ReportFilter = "";
        public List<Edl256.dtColumnFormat> oCF=new List<Edl256.dtColumnFormat>();
        public Edl256.cmBaseINPC _oDefContext;
        public bool STypesEnabled = true;
        public bool OrdersEnabled = true;
        public bool OrdSubEnabled = true;
        public bool DetailEnabled = true;
        public bool GroupsEnabled = true;
        public bool FilterEnabled = true;
        public string MsgRep = "";
        public cnReps()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            cntIsAsync = true;
            DockPanel dpParent = ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                bcChildWindow ucParent = ControlsHelper.FindParent<bcChildWindow>(dpParent);
                int SubReport = SubRepTypes.Where(x => UserLevelID <= x.UserLevelID).Count();
                if (ucParent != null)
                {
                    ucParent.DataContext = _oEntContext;
                    ucReps Rep = (ucReps)ucParent;
                    DockPanel dks = (DockPanel)ucParent.FindName("dkpSTypes");
                    if (dks != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dks.FindName("STypes");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportSTypes) & SubReport == 0)
                                ctr.Visibility = Visibility.Collapsed;
                            else
                            {
                                if (!String.IsNullOrEmpty(ReportSTypes))
                                    ctr.StrLoaded(ReportSTypes.Split(','));
                            }
                        }
                    }
                    bool SubOrden = false;
                    DockPanel dkb = (DockPanel)ucParent.FindName("dkpOrdSub");
                    if (dkb != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkb.FindName("OrdSub");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportOrdSub))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                            {
                                ctr.StrLoaded(ReportOrdSub.Split(','));
                                SubOrden = true;
                            }
                        }
                    }
                    DockPanel dko = (DockPanel)ucParent.FindName("dkpOrders");
                    if (dko != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Orders");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportOrders))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                            {
                                ctr.StrLoaded(ReportOrders.Split(','));
                                if(SubOrden)
                                {
                                    foreach (Wpf256.CustomControls.bcTextBlock lbl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcTextBlock>(ctr))
                                    {
                                        lbl.Text = "Orden Nivel 1:";
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    DockPanel dkd = (DockPanel)ucParent.FindName("dkpDetail");
                    if (dkd != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Detail");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportDetail))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                                ctr.StrLoaded(ReportDetail.Split(','));
                        }
                    }
                    DockPanel dkg = (DockPanel)ucParent.FindName("dkpGroups");
                    if (dko != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Groups");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportGroups))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                                ctr.StrLoaded(ReportGroups.Split(','));
                        }
                    }
                    DockPanel dkf = (DockPanel)ucParent.FindName("dkpFilter");
                    if (dko != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Filter");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportFilter))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                                ctr.StrLoaded(ReportFilter.Split(','));
                        }
                    }
                    Rep.DataContext = _oEntContext;
                    int UserLevelID = bcApplication._oPermissions.Where(x => x.MenuID == Rep.MenuID).Select(x => x.UserLevelID).First();
                    Rep.ReportTypes = ReportTypes.Where(x => UserLevelID <= x.UserLevelID).ToList();
                    string[] Reports = new string[Rep.ReportTypes.Count];
                    for (int i = 0; i < Rep.ReportTypes.Count; i++)
                    {
                        Reports[i] = Rep.ReportTypes[i].Name;
                    }
                    DockPanel dkprep = (DockPanel)ucParent.FindName("dkpReports");
                    if (dkprep != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkprep.FindName("Report");
                        if (ctr != null)
                        {
                            ctr.StrLoaded(Reports);
                        }
                    }
                    if (SubReport > 0)
                    {
                        Rep.SubRepTypes = SubRepTypes.Where(x => UserLevelID <= x.UserLevelID).ToList();
                        string[] SubReps = new string[Rep.SubRepTypes.Count];
                        for (int i = 0; i < Rep.SubRepTypes.Count; i++)
                        {
                            SubReps[i] = Rep.SubRepTypes[i].Name;
                        }
                        DockPanel dkpsub = (DockPanel)ucParent.FindName("dkpSTypes");
                        if (dkpsub != null)
                        {
                            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkpsub.FindName("STypes");
                            if (ctr != null)
                            {
                                ctr.StrLoaded(SubReps);
                            }
                        }
                    }
                    CustomControls.ccCboPrinterTrays prn = (CustomControls.ccCboPrinterTrays)ucParent.FindName("PrnTrays");
                    prn.UpdList(MenuID, ReportTypes[0].PrintForm);
                }
                IniReport();
            }
        }
        #endregion
        public virtual void IniReport() { }
        public virtual void SelReport(ucReps FormRep) { }
        public virtual void SetReport(ucReps FormRep) { }
        public virtual async Task SetReport(ucReps FormRep, CancellationToken token) { }
        public virtual void SetFilter() { }
    }
}