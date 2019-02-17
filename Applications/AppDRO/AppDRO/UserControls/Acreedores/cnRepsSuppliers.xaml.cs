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
            ReportTypes.Add(new Edl256.edReportType { Name = "PROVEEDORES", VerticalOrientation = false });
            ReportOrders = "RAZON SOCIAL,CODIGO,TIPO DE PROVEEDOR,TIPO DE AGENTE,PROVINCIA,CONDICION DE IVA,CONDICION DE I.B.,CONDICION DE GCIAS";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfSupplier obj = (EdlDRO.rfSupplier)_oEntContext;
                BrlDRO.brSuppliers oBiz = new BrlDRO.brSuppliers();
                List<EdlDRO.rpSupplier> oCol = oBiz.RepData(obj.Filter, obj.IngBTypeID, obj.SuppGroupID,
                    obj.SuppTypeID, obj.ATypeID, obj.PayTypeID, obj.ProvinceID, obj.CityID,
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
                        SortedList = oCol.OrderBy(x => x.ATypeName).ThenBy(x => x.Name);
                        break;
                    case 4:
                        SortedList = oCol.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                        break;
                    case 5:
                        SortedList = oCol.OrderBy(x => x.IvaID).ThenBy(x => x.Name);
                        break;
                    case 6:
                        SortedList = oCol.OrderBy(x => x.IngBTypeID).ThenBy(x => x.Name);
                        break;
                    case 7:
                        SortedList = oCol.OrderBy(x => x.GciaTypeID).ThenBy(x => x.Name);
                        break;
                }
                Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable dt = new Reports.Acreedores.dsRepAcreedores.dtSuppliersDataTable();
                foreach (EdlDRO.rpSupplier oEnt in SortedList)
                {
                    string Grupo = "";
                    switch (obj.Orders)
                    {
                        case 2:
                            Grupo = oEnt.SuppTypeName;
                            break;
                        case 3:
                            Grupo = oEnt.ATypeName;
                            break;
                        case 4:
                            Grupo = oEnt.ProvinceName;
                            break;
                        case 5:
                            Grupo = oEnt.IvaName;
                            break;
                        case 6:
                            Grupo = oEnt.IngBTypeName;
                            break;
                        case 7:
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
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.AdmDoc),
                        oEnt.Gln,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.GlnActive),
                        oEnt.ATypeName, Grupo);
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