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
    public partial class cnRepsSuppliers : Wpf256.cnReps
    {
        public cnRepsSuppliers()
        {
            EdlDRO.rfSupplier def = new EdlDRO.rfSupplier();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfSupplier();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONDICIONES COMERCIALES", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "DATOS GENERALES", VerticalOrientation = false });
            ReportOrders = "CONDICION COMERCIAL";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlDRO.rfSupplier obj = (EdlDRO.rfSupplier)_oEntContext;

            ProvinceID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            CityID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;
            ATypeID.Visibility = obj.Report == 0 ? Visibility.Collapsed : Visibility.Visible;

            FilComID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            FilPayID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayTypeID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            PayMethID.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;
            DaysDue.Visibility = obj.Report == 0 ? Visibility.Visible : Visibility.Collapsed;

            switch (obj.Report)
            {
                case 0:
                    ReportOrders = "CONDICION COMERCIAL,CONDICION Y PLAZO,CONDICION DE COMPRA,FORMA DE PAGO,PLAZO";
                    break;
                default:
                    ReportOrders = "RAZON SOCIAL,TIPO DE COMPRA,TIPO DE PROVEEDOR," +
                        "CODIGO,CUIT,PROVINCIA,AGENTE LOGISTICO";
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
                EdlDRO.rfSupplier obj = (EdlDRO.rfSupplier)_oEntContext;
                BrlDRO.brSuppliers oBiz = new BrlDRO.brSuppliers();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlDRO.rpSupplier> oCol0 = oBiz.RepDataCom(obj.Filter,
                            obj.InvTypeID, obj.GroupID, obj.SuppTypeID,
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
                        foreach (EdlDRO.rpSupplier oEnt in SortedList0)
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
                            dt0.AdddtCustomersComRow(Wpf256.BaseHelper.StrZero(oEnt.SupplierID, 5),
                                oEnt.Name,
                                Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                                oEnt.ProvCode,
                                oEnt.CityName,
                                oEnt.InvTypeName,
                                "",
                                oEnt.SuppTypeName,
                                oEnt.FilComName,
                                oEnt.FilPayName,
                                oEnt.PayTypeName,
                                oEnt.PayMethName,
                                oEnt.DaysDueName,
                                "",
                                "",
                                0,0,0,
                                Grupo);
                        }
                        #endregion

                        FormRep.BuildReport(new AppERP.Reports.Acreedores.rpSuppliersCom(), dt0, oCF);
                        break;
                    default:
                        List<EdlDRO.rpSupplier> oCol1 = oBiz.RepDataGen(obj.Filter,
                            obj.InvTypeID, obj.GroupID, obj.SuppTypeID,
                            obj.ProvinceID, obj.CityID,
                            obj.ATypeID,
                            Wpf256.bcApplication._UserLog);

                        #region Orders
                        var SortedList1 = oCol1.OrderBy(x => x.Name);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.Name);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.SuppTypeName).ThenBy(x => x.Name);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.SupplierID);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.Cuit);
                                break;
                            case 5:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                                break;
                            case 6:
                                SortedList1 = oCol1.OrderBy(x => x.ATypeName).ThenBy(x => x.Name);
                                break;
                        }
                        #endregion

                        #region Groups
                        Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable dt1 = new Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable();
                        foreach (EdlDRO.rpSupplier oEnt in SortedList1)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    Grupo = oEnt.InvTypeName;
                                    break;
                                case 2:
                                    Grupo = oEnt.SuppTypeName;
                                    break;
                                case 5:
                                    Grupo = oEnt.ProvinceName;
                                    break;
                                case 6:
                                    Grupo = oEnt.ATypeName;
                                    break;
                            }
                            dt1.AdddtSuppliersRow(Wpf256.BaseHelper.StrZero(oEnt.SupplierID, 5),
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

                        FormRep.BuildReport(new Reports.Acreedores.rpSuppliersGen(), dt1, oCF);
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
            SuppTypeID.UpdList();

            ATypeID.UpdList();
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
            EdlDRO.rfSupplier obj = (EdlDRO.rfSupplier)_oEntContext;
        }
    }
}