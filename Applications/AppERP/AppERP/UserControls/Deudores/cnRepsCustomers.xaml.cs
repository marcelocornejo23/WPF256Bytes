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
            ReportTypes.Add(new Edl256.edReportType { Name = "CLIENTES", VerticalOrientation = false });
            ReportOrders = "RAZON SOCIAL,CODIGO,TIPO DE CLIENTE,PROVINCIA,CONDICION DE IVA,CONDICION DE I.B.,CONDICION DE GCIAS";
            ReportFilter = "ACTIVOS,INACTIVOS,TODOS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCustomer obj = (EdlERP.rfCustomer)_oEntContext;
                BrlERP.brCustomers oBiz = new BrlERP.brCustomers();
                List<EdlERP.rpCustomer> oCol = oBiz.RepData(obj.Filter, obj.IngBTypeID, obj.CustGroupID,
                    obj.CustTypeID, obj.PayTypeID, obj.ProvinceID, obj.CityID,
                    obj.IvaID, obj.IngBTypeID, obj.GciaTypeID, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Name);
                switch (obj.Orders)
                {
                    case 1:
                        SortedList = oCol.OrderBy(x => x.CustomerID);
                        break;
                    case 2:
                        SortedList = oCol.OrderBy(x => x.CustTypeName).ThenBy(x => x.Name);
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
                Reports.Deudores.dsRepDeudores.dtCustomersDataTable dt = new Reports.Deudores.dsRepDeudores.dtCustomersDataTable();
                foreach (EdlERP.rpCustomer oEnt in SortedList)
                {
                    string Grupo = "";
                    switch (obj.Orders)
                    {
                        case 2:
                            Grupo = oEnt.CustTypeName;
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
                    dt.AdddtCustomersRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 5),
                        oEnt.Name,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                        oEnt.ProvinceID, oEnt.CityName,
                        oEnt.Cuit, oEnt.IvaName,
                        oEnt.IngBInsc, oEnt.IngBTypeName,
                        oEnt.GciaInsc, oEnt.GciaTypeName,
                        Wpf256.BaseHelper.BoolToString((bool)oEnt.AdmDoc), Grupo);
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