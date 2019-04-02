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
            ReportTypes.Add(new Edl256.edReportType { Name = "CLIENTES", VerticalOrientation = false });
            ReportOrders = "RAZON SOCIAL,CODIGO,REPRESENTANTE COMERCIAL,AGENTE DE VENTA,AGENTE DE CUENTA,LISTA DE PRECIO," +
                "TIPO DE CLIENTE,TIPO DE AGENTE,PROVINCIA,CONDICION DE IVA,CONDICION DE I.B.,CONDICION DE GCIAS";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfCustomer obj = (EdlDRO.rfCustomer)_oEntContext;
                BrlDRO.brCustomers oBiz = new BrlDRO.brCustomers();
                List<EdlDRO.rpCustomer> oCol = oBiz.RepData(obj.Filter, obj.IngBTypeID, obj.CustGroupID,
                    obj.SPersonID, obj.SManagerID, obj.AManagerID, obj.PListID,
                    obj.CustTypeID, obj.ATypeID, obj.PayTypeID, obj.ProvinceID, obj.CityID,
                    obj.IvaID, obj.IngBTypeID, obj.GciaTypeID, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Name);
                switch (obj.Orders)
                {
                    case 1:
                        SortedList = oCol.OrderBy(x => x.CustomerID);
                        break;
                    case 2:
                        SortedList = oCol.OrderBy(x => x.SPersonName).ThenBy(x => x.Name);
                        break;
                    case 3:
                        SortedList = oCol.OrderBy(x => x.SManagerName).ThenBy(x => x.Name);
                        break;
                    case 4:
                        SortedList = oCol.OrderBy(x => x.AManagerName).ThenBy(x => x.Name);
                        break;
                    case 5:
                        SortedList = oCol.OrderBy(x => x.PListName).ThenBy(x => x.Name);
                        break;
                    case 6:
                        SortedList = oCol.OrderBy(x => x.CustTypeName).ThenBy(x => x.Name);
                        break;
                    case 7:
                        SortedList = oCol.OrderBy(x => x.ATypeName).ThenBy(x => x.Name);
                        break;
                    case 8:
                        SortedList = oCol.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                        break;
                    case 9:
                        SortedList = oCol.OrderBy(x => x.IvaID).ThenBy(x => x.Name);
                        break;
                    case 10:
                        SortedList = oCol.OrderBy(x => x.IngBTypeID).ThenBy(x => x.Name);
                        break;
                    case 11:
                        SortedList = oCol.OrderBy(x => x.GciaTypeID).ThenBy(x => x.Name);
                        break;
                }
                Reports.Deudores.dsRepDeudores.dtCustomersDataTable dt = new Reports.Deudores.dsRepDeudores.dtCustomersDataTable();
                foreach (EdlDRO.rpCustomer oEnt in SortedList)
                {
                    string Grupo = "";
                    switch (obj.Groups)
                    {
                        case 2:
                            Grupo = oEnt.SPersonName;
                            break;
                        case 3:
                            Grupo = oEnt.SManagerName;
                            break;
                        case 4:
                            Grupo = oEnt.AManagerName;
                            break;
                        case 5:
                            Grupo = oEnt.PListName;
                            break;
                        case 6:
                            Grupo = oEnt.CustTypeName;
                            break;
                        case 7:
                            Grupo = oEnt.ATypeName;
                            break;
                        case 8:
                            Grupo = oEnt.ProvinceName;
                            break;
                        case 9:
                            Grupo = oEnt.IvaName;
                            break;
                        case 10:
                            Grupo = oEnt.IngBTypeName;
                            break;
                        case 11:
                            Grupo = oEnt.GciaTypeName;
                            break;
                    }
                    dt.AdddtCustomersRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 5),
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
                FormRep.BuildReport(new Reports.Deudores.rpCustomers(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

    }
}