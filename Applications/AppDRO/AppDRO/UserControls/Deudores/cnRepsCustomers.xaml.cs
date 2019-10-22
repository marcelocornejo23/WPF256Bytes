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

namespace AppDRO
{
    public partial class cnRepsCustomers : Wpf256.cnReps
    {
        public cnRepsCustomers()
        {
            EdlDRO.rfCustomer def = new EdlDRO.rfCustomer();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfCustomer();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONDICIONES COMERCIALES", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "DATOS GENERALES", VerticalOrientation = false });
            ReportOrders = "RAZON SOCIAL,CODIGO,REPRESENTANTE COMERCIAL,TIPO DE CLIENTE";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlDRO.rfCustomer obj = (EdlDRO.rfCustomer)_oEntContext;

            SManagerID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            AManagerID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            ATypeID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            ProvinceID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            CityID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;

            FilComID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            FilPayID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayTypeID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayMethID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            DaysExp.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            FDiscount.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PListID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;

            switch(obj.Report)
            {
                case 0:
                    ReportOrders = "RAZON SOCIAL,TIPO DE VENTA,REPRESENTANTE COMERCIAL,TIPO DE CLIENTE," +
                        "CONDICION COMERCIAL,CONDICION Y PLAZO,CONDICION DE VENTA,FORMA DE PAGO,PLAZO,DESCTO FINANCIERO,LISTA DE PRECIO";
                    break;
                default:
                    ReportOrders = "RAZON SOCIAL,TIPO DE VENTA,REPRESENTANTE COMERCIAL,TIPO DE CLIENTE," +
                        "CODIGO,CUIT,PROVINCIA,AGENTE DE VENTA, AGENTE DE CUENTA,AGENTE LOGISTICO";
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
                EdlDRO.rfCustomer obj = (EdlDRO.rfCustomer)_oEntContext;
                BrlDRO.brCustomers oBiz = new BrlDRO.brCustomers();
                switch(obj.Report)
                {
                    case 0:
                        List<EdlDRO.rpCustomer> oCol0 = oBiz.RepDataCom(obj.Filter,
                            obj.InvTypeID, obj.GroupID, obj.SPersonID, obj.CustTypeID,
                            obj.FilComID, obj.FilPayID, obj.PayTypeID, obj.PayMethID,
                            obj.DaysExp, obj.FDiscount, obj.PListID,
                            Wpf256.bcApplication._UserLog);

                        #region Orders
                        var SortedList0 = oCol0.OrderBy(x => x.Name);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.Name);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.SPersonName).ThenBy(x => x.Name);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.Name);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.FilComName).ThenBy(x => x.Name);
                                break;
                            case 5:
                                SortedList0 = oCol0.OrderBy(x => x.FilPayName).ThenBy(x => x.Name);
                                break;
                            case 6:
                                SortedList0 = oCol0.OrderBy(x => x.PayTypeName).ThenBy(x => x.Name);
                                break;
                            case 7:
                                SortedList0 = oCol0.OrderBy(x => x.PayMethName).ThenBy(x => x.Name);
                                break;
                            case 8:
                                SortedList0 = oCol0.OrderBy(x => x.DaysExp).ThenBy(x => x.Name);
                                break;
                            case 9:
                                SortedList0 = oCol0.OrderBy(x => x.FDiscount).ThenBy(x => x.Name);
                                break;
                            case 10:
                                SortedList0 = oCol0.OrderBy(x => x.PListName).ThenBy(x => x.Name);
                                break;
                        }
                        #endregion

                        #region Groups
                        AppERP.Reports.Deudores.dsRepDeudores.dtCustomersComDataTable dt0 = new AppERP.Reports.Deudores.dsRepDeudores.dtCustomersComDataTable();
                        foreach (EdlDRO.rpCustomer oEnt in SortedList0)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    Grupo = oEnt.InvTypeName;
                                    break;
                                case 2:
                                    Grupo = oEnt.SPersonName;
                                    break;
                                case 3:
                                    Grupo = oEnt.CustTypeName;
                                    break;
                                case 4:
                                    Grupo = oEnt.FilComName;
                                    break;
                                case 5:
                                    Grupo = oEnt.FilPayName;
                                    break;
                                case 6:
                                    Grupo = oEnt.PayTypeName;
                                    break;
                                case 7:
                                    Grupo = oEnt.PayMethName;
                                    break;
                                case 8:
                                    Grupo = oEnt.DaysExp.ToString();
                                    break;
                                case 9:
                                    Grupo = oEnt.FDiscount.ToString();
                                    break;
                                case 11:
                                    Grupo = oEnt.PListName;
                                    break;
                            }
                            dt0.AdddtCustomersComRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 5),
                                oEnt.Name,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                                oEnt.ProvCode, 
                                oEnt.CityName,
                                oEnt.InvTypeName,
                                oEnt.SPersonName,
                                oEnt.CustTypeName,
                                oEnt.FilComName,
                                oEnt.FilPayName,
                                oEnt.PayTypeName,
                                oEnt.PayMethName,
                                oEnt.DaysExpName,
                                oEnt.FDiscountName,
                                oEnt.PListName,
                                Grupo);
                        }
                        #endregion

                        FormRep.BuildReport(new AppERP.Reports.Deudores.rpCustomersCom(), dt0, oCF);
                        break;
                    default:
                        List<EdlDRO.rpCustomer> oCol1 = oBiz.RepDataGen(obj.Filter,
                            obj.InvTypeID, obj.GroupID, obj.SPersonID, obj.CustTypeID,
                            obj.ProvinceID, obj.CityID, 
                            obj.SManagerID, obj.AManagerID, obj.ATypeID,
                            Wpf256.bcApplication._UserLog);

                        #region Orders
                        var SortedList1 = oCol1.OrderBy(x => x.Name);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.Name);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.SPersonName).ThenBy(x => x.Name);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.CustTypeName).ThenBy(x => x.Name);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.CustomerID);
                                break;
                            case 5:
                                SortedList1 = oCol1.OrderBy(x => x.Cuit);
                                break;
                            case 6:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                                break;
                            case 7:
                                SortedList1 = oCol1.OrderBy(x => x.SManagerName).ThenBy(x => x.Name);
                                break;
                            case 8:
                                SortedList1 = oCol1.OrderBy(x => x.AManagerName).ThenBy(x => x.Name);
                                break;
                            case 9:
                                SortedList1 = oCol1.OrderBy(x => x.ATypeName).ThenBy(x => x.Name);
                                break;
                        }
                        #endregion

                        #region Groups
                        Reports.Deudores.dsRepDeudores.dtCustomersDataTable dt1 = new Reports.Deudores.dsRepDeudores.dtCustomersDataTable();
                        foreach (EdlDRO.rpCustomer oEnt in SortedList1)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    Grupo = oEnt.InvTypeName;
                                    break;
                                case 2:
                                    Grupo = oEnt.SPersonName;
                                    break;
                                case 3:
                                    Grupo = oEnt.CustTypeName;
                                    break;
                                case 6:
                                    Grupo = oEnt.ProvinceName;
                                    break;
                                case 7:
                                    Grupo = oEnt.SManagerName;
                                    break;
                                case 8:
                                    Grupo = oEnt.AManagerName;
                                    break;
                                case 9:
                                    Grupo = oEnt.ATypeName;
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
                                oEnt.Gln,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.GlnActive),
                                oEnt.ATypeName, Grupo);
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
            InvTypeID.UpdList();
            SPersonID.UpdList();
            CustTypeID.UpdList();

            SManagerID.UpdList();
            AManagerID.UpdList();
            ATypeID.UpdList();
            ProvinceID.UpdList();

            FilComID.UpdList();
            FilPayID.UpdList();
            PayTypeID.UpdList();
            PayMethID.UpdList();
            DaysExp.UpdList();
            FDiscount.UpdList();
            PListID.UpdList();
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.rfCustomer obj = (EdlDRO.rfCustomer)_oEntContext;
        }
    }
}