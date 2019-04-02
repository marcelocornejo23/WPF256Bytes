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
    public partial class cnRepsSuppliers : Wpf256.cnReps
    {
        public cnRepsSuppliers()
        {
            EdlERP.rfSupplier def = new EdlERP.rfSupplier();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfSupplier();
            ReportTypes.Add(new Edl256.edReportType { Name = "PROVEEDORES" , VerticalOrientation = false });
            ReportOrders = "RAZON SOCIAL,CODIGO,TIPO DE PROVEEDOR,PROVINCIA,CONDICION DE IVA,CONDICION DE I.B.,CONDICION DE GCIAS";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfSupplier obj = (EdlERP.rfSupplier)_oEntContext;
                BrlERP.brSuppliers oBiz = new BrlERP.brSuppliers();
                List<EdlERP.rpSupplier> oCol = oBiz.RepData(obj.Filter, obj.IngBTypeID, obj.SuppGroupID,
                    obj.SuppTypeID, obj.PayTypeID, obj.ProvinceID, obj.CityID,
                    obj.IvaID, obj.IngBTypeID, obj.GciaTypeID, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Name);
                switch (obj.Orders)
                {
                    case 1:
                        SortedList = oCol.OrderBy(x => x.SupplierID);
                        break;
                    case 2:
                        SortedList = oCol.OrderBy(x => x.SuppTypeName).ThenBy(x => x.Name);
                        break;
                    case 3:
                        SortedList = oCol.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                        break;
                    case 4:
                        SortedList = oCol.OrderBy(x => x.IvaID).ThenBy(x => x.Name);
                        break;
                    case 5:
                        SortedList = oCol.OrderBy(x => x.IngBTypeID).ThenBy(x => x.Name);
                        break;
                    case 6:
                        SortedList = oCol.OrderBy(x => x.GciaTypeID).ThenBy(x => x.Name);
                        break;
                }
                Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable dt = new Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable();
                foreach (EdlERP.rpSupplier oEnt in SortedList)
                {
                    string Grupo = "";
                    switch (obj.Groups)
                    {
                        case 2:
                            Grupo = oEnt.SuppTypeName;
                            break;
                        case 3:
                            Grupo = oEnt.ProvinceName;
                            break;
                        case 4:
                            Grupo = oEnt.IvaName;
                            break;
                        case 5:
                            Grupo = oEnt.IngBTypeName;
                            break;
                        case 6:
                            Grupo = oEnt.GciaTypeName;
                            break;
                    }
                    dt.AdddtSuppliersRow(Wpf256.BaseHelper.StrZero(oEnt.SupplierID, 5),
                        oEnt.Name,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                        oEnt.ProvinceID, oEnt.CityName,
                        oEnt.Cuit, oEnt.IvaName,
                        oEnt.IngBInsc, oEnt.IngBTypeName,
                        oEnt.GciaInsc, oEnt.GciaTypeName,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.AdmDoc), Grupo);
                }
                oCF.Clear();
                FormRep.BuildReport(new Reports.Acreedores.rpSuppliers(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}