using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public class xcnCRUD : cnChildForm
    {
        public bool _QueryFormVisible = true;
        public List<Edl256.edReportType> ReportTypes = new List<Edl256.edReportType>();
        public string ReportOrders = "";
        public string ReportDetail = "";
        public string ReportGroups = "";
        public string ReportFilter = "";
        public List<Edl256.dtColumnFormat> oCF = new List<Edl256.dtColumnFormat>();
        public Edl256.cmBaseINPC _oDefContext;
        public bool OrdersEnabled = true;
        public bool DetailEnabled = true;
        public bool GroupsEnabled = true;
        public bool FilterEnabled = true;
        public xcnCRUD()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DockPanel dpParent = ControlsHelper.FindParent<DockPanel>(this);
            //if (dpParent != null)
            //{
            //    bcChildWindow ucParent = ControlsHelper.FindParent<bcChildWindow>(dpParent);
            //    if (ucParent != null)
            //    {
            //        ucParent.DataContext = _oEntContext;
            //        ucReps Rep = (ucReps)ucParent;
            //        DockPanel dko = (DockPanel)ucParent.FindName("dkpOrders");
            //        if (dko != null)
            //        {
            //            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Orders");
            //            if (ctr != null)
            //            {
            //                if (String.IsNullOrEmpty(ReportOrders))
            //                    ctr.Visibility = Visibility.Collapsed;
            //                else
            //                    ctr.StrLoaded(ReportOrders.Split(','));
            //            }
            //        }
            //        DockPanel dkd = (DockPanel)ucParent.FindName("dkpDetail");
            //        if (dkd != null)
            //        {
            //            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Detail");
            //            if (ctr != null)
            //            {
            //                if (String.IsNullOrEmpty(ReportDetail))
            //                    ctr.Visibility = Visibility.Collapsed;
            //                else
            //                    ctr.StrLoaded(ReportDetail.Split(','));
            //            }
            //        }
            //        DockPanel dkg = (DockPanel)ucParent.FindName("dkpGroups");
            //        if (dko != null)
            //        {
            //            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Groups");
            //            if (ctr != null)
            //            {
            //                if (String.IsNullOrEmpty(ReportGroups))
            //                    ctr.Visibility = Visibility.Collapsed;
            //                else
            //                    ctr.StrLoaded(ReportGroups.Split(','));
            //            }
            //        }
            //        DockPanel dkf = (DockPanel)ucParent.FindName("dkpFilter");
            //        if (dko != null)
            //        {
            //            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dko.FindName("Filter");
            //            if (ctr != null)
            //            {
            //                if (String.IsNullOrEmpty(ReportFilter))
            //                    ctr.Visibility = Visibility.Collapsed;
            //                else
            //                    ctr.StrLoaded(ReportFilter.Split(','));
            //            }
            //        }
            //        Rep.DataContext = _oEntContext;
            //        int UserLevelID = bcApplication._oPermissions.Where(x => x.MenuID == Rep._MenuID).Select(x => x.UserLevelID).First();
            //        Rep.ReportTypes = ReportTypes.Where(x => UserLevelID <= x.UserLevelID).ToList();
            //        string[] Reports=new string[Rep.ReportTypes.Count];
            //        for (int i = 0; i < Rep.ReportTypes.Count; i++)
            //        {
            //            Reports[i] = Rep.ReportTypes[i].Name;
            //        }
            //        CustomControls.ccCboPrinterTrays prn = (CustomControls.ccCboPrinterTrays)ucParent.FindName("PrnTrays");
            //        prn.UpdList(ReportTypes[0].PrintForm);
            //        DockPanel dkp = (DockPanel)ucParent.FindName("dkpReports");
            //        if (dkp != null)
            //        {
            //            CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkp.FindName("Report");
            //            if (ctr != null)
            //            {
            //                ctr.StrLoaded(Reports);
            //            }
            //        }
            //    }
            //    IniReport();
            //}
        }
        #endregion
        public virtual void IniReport() { }
        public virtual void SelReport(ucReps FormRep) { }
        public virtual void SetReport(ucReps FormRep) { }
    }
    public class cnReps : cnChildForm
    {
        public bool _QueryFormVisible = true;
        public List<Edl256.edReportType> ReportTypes=new List<Edl256.edReportType>();
        public string ReportSTypes = "";
        public string ReportOrders = "";
        public string ReportDetail = "";
        public string ReportGroups = "";
        public string ReportFilter = "";
        public List<Edl256.dtColumnFormat> oCF=new List<Edl256.dtColumnFormat>();
        public Edl256.cmBaseINPC _oDefContext;
        public bool STypesEnabled = true;
        public bool OrdersEnabled = true;
        public bool DetailEnabled = true;
        public bool GroupsEnabled = true;
        public bool FilterEnabled = true;
        public cnReps()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DockPanel dpParent = ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                bcChildWindow ucParent = ControlsHelper.FindParent<bcChildWindow>(dpParent);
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
                            if (String.IsNullOrEmpty(ReportSTypes))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                                ctr.StrLoaded(ReportSTypes.Split(','));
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
                                ctr.StrLoaded(ReportOrders.Split(','));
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
                    int UserLevelID = bcApplication._oPermissions.Where(x => x.MenuID == Rep._MenuID).Select(x => x.UserLevelID).First();
                    Rep.ReportTypes = ReportTypes.Where(x => UserLevelID <= x.UserLevelID).ToList();
                    string[] Reports = new string[Rep.ReportTypes.Count];
                    for (int i = 0; i < Rep.ReportTypes.Count; i++)
                    {
                        Reports[i] = Rep.ReportTypes[i].Name;
                    }
                    CustomControls.ccCboPrinterTrays prn = (CustomControls.ccCboPrinterTrays)ucParent.FindName("PrnTrays");
                    prn.UpdList(ReportTypes[0].PrintForm);
                    DockPanel dkp = (DockPanel)ucParent.FindName("dkpReports");
                    if (dkp != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkp.FindName("Report");
                        if (ctr != null)
                        {
                            ctr.StrLoaded(Reports);
                        }
                    }
                }
                IniReport();
            }
        }
        #endregion
        public virtual void IniReport() { }
        public virtual void SelReport(ucReps FormRep) { }
        public virtual void SetReport(ucReps FormRep) { }
    }
}