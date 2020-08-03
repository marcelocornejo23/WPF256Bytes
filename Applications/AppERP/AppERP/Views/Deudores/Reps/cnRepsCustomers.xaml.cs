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

namespace AppERP
{
    public partial class cnRepsCustomers : Wpf256.cnReps
    {
        public cnRepsCustomers()
        {
            EdlERP.rfCustomer def = new EdlERP.rfCustomer();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfCustomer();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONDICIONES COMERCIALES", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "DATOS GENERALES", VerticalOrientation = false });
            ReportOrders = "CONDICION COMERCIAL";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfCustomer obj = (EdlERP.rfCustomer)_oEntContext;

            ProvinceID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            CityID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;

            FilComID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            FilPayID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayTypeID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayMethID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            DaysDue.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;

            switch (obj.Report)
            {
                case 0:
                    ReportOrders = "CONDICION COMERCIAL,CONDICION Y PLAZO,CONDICION DE VENTA,FORMA DE PAGO,PLAZO";
                    break;
                default:
                    ReportOrders = "RAZON SOCIAL,REPRESENTANTE COMERCIAL,TIPO DE CLIENTE," +
                        "CODIGO,CUIT,PROVINCIA";
                    break;
            }

            DockPanel dpParent = Wpf256.ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                Wpf256.bcChildWindow ucParent = Wpf256.ControlsHelper.FindParent<Wpf256.bcChildWindow>(dpParent);
                if (ucParent != null)
                {
                    DockPanel dko = (DockPanel)ucParent.FindName("dkpOrders");
                    if (dko != null)
                    {
                        Wpf256.CustomControls.ccLblComboLis ctr = (Wpf256.CustomControls.ccLblComboLis)dko.FindName("Orders");
                        if (ctr != null)
                        {
                            if (String.IsNullOrEmpty(ReportOrders))
                                ctr.Visibility = Visibility.Collapsed;
                            else
                                ctr.StrLoaded(ReportOrders.Split(','));
                        }
                    }
                }
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCustomer obj = (EdlERP.rfCustomer)_oEntContext;
                BrlERP.brCustomers oBiz = new BrlERP.brCustomers();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlERP.rpCustomer> oCol0 = oBiz.RepDataCom(obj.Filter,
                            obj.GroupID, obj.SPersonID, obj.CustTypeID,
                            obj.FilComID, obj.FilPayID, obj.PayTypeID, obj.PayMethID,
                            obj.DaysDue,
                            Wpf256.bcApplication._UserLog);

                        #region Orders
                        var SortedList0 = oCol0.OrderBy(x => x.FilComName).ThenBy(x => x.Name);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.FilPayName).ThenBy(x => x.Name);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.PayTypeName).ThenBy(x => x.Name);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.PayMethName).ThenBy(x => x.Name);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.DaysDue).ThenBy(x => x.Name);
                                break;
                        }
                        #endregion

                        #region Groups
                        AppERP.Reports.Deudores.dsRepDeudores.dtCustomersComDataTable dt0 = new AppERP.Reports.Deudores.dsRepDeudores.dtCustomersComDataTable();
                        foreach (EdlERP.rpCustomer oEnt in SortedList0)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 0:
                                    Grupo = oEnt.FilComName;
                                    break;
                                case 1:
                                    Grupo = oEnt.FilPayName;
                                    break;
                                case 2:
                                    Grupo = oEnt.PayTypeName;
                                    break;
                                case 3:
                                    Grupo = oEnt.PayMethName;
                                    break;
                                case 4:
                                    Grupo = oEnt.DaysDueName;
                                    break;
                            }
                            dt0.AdddtCustomersComRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 5),
                                oEnt.Name,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                                oEnt.ProvCode,
                                oEnt.CityName,
                                "",
                                oEnt.SPersonName,
                                oEnt.CustTypeName,
                                oEnt.FilComName,
                                oEnt.FilPayName,
                                oEnt.PayTypeName,
                                oEnt.PayMethName,
                                oEnt.DaysDueName,
                                "",
                                "",
                                oEnt.LimCredInv,
                                oEnt.LimCredVal,
                                oEnt.LimCredDay,
                                Grupo);
                        }
                        #endregion

                        FormRep.BuildReport(new AppERP.Reports.Deudores.rpCustomersCom(), dt0, oCF);
                        break;
                    default:
                        List<EdlERP.rpCustomer> oCol1 = oBiz.RepDataGen(obj.Filter,
                            obj.GroupID, obj.SPersonID, obj.CustTypeID,
                            obj.ProvinceID, obj.CityID,
                            Wpf256.bcApplication._UserLog);

                        #region Orders
                        var SortedList1 = oCol1.OrderBy(x => x.Name);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.SPersonName).ThenBy(x => x.Name);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.CustTypeName).ThenBy(x => x.Name);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.CustomerID);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.Cuit);
                                break;
                        }
                        #endregion

                        #region Groups
                        Reports.Deudores.dsRepDeudores.dtCustomersDataTable dt1 = new Reports.Deudores.dsRepDeudores.dtCustomersDataTable();
                        foreach (EdlERP.rpCustomer oEnt in SortedList1)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    Grupo = oEnt.SPersonName;
                                    break;
                                case 2:
                                    Grupo = oEnt.CustTypeName;
                                    break;
                                case 5:
                                    Grupo = oEnt.ProvinceName;
                                    break;
                            }
                            dt1.AdddtCustomersRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 5),
                                oEnt.Name,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                                oEnt.ProvCode, oEnt.CityName,
                                oEnt.Cuit, oEnt.IvaName,
                                oEnt.IngBInsc, oEnt.IngBTypeName,
                                oEnt.GciaInsc, oEnt.GciaTypeName,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.AdmDoc),
                                Grupo);
                        }
                        #endregion

                        FormRep.BuildReport(new Reports.Deudores.rpCustomersGen(), dt1, oCF);
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SetFilter
        public override void SetFilter()
        {
            SPersonID.UpdList();
            CustTypeID.UpdList();

            ProvinceID.UpdList();

            FilComID.UpdList();
            FilPayID.UpdList();
            PayTypeID.UpdList();
            PayMethID.UpdList();
            DaysDue.UpdList();
        }
        #endregion

        public override void Debug()
        {
            EdlERP.rfCustomer obj = (EdlERP.rfCustomer)_oEntContext;
        }
    }
}