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
    public partial class cnRepsAgents : Wpf256.cnReps
    {
        public cnRepsAgents()
        {
            EdlDRO.rfAgent def = new EdlDRO.rfAgent();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfAgent();
            ReportTypes.Add(new Edl256.edReportType { Name = "AGENTES SANITARIOS", VerticalOrientation = false });
            ReportOrders = "NOMBRE,TIPO DE AGENTE,CUIT,PROVINCIA";
            ReportFilter = "ACTIVOS,INACTIVOS,EXCEPCION COMPRAS,EXCEPCION VENTAS,FECHA DE BAJA,TODOS";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlDRO.rfAgent obj = (EdlDRO.rfAgent)_oEntContext;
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
            EdlDRO.rfAgent obj = (EdlDRO.rfAgent)_oEntContext;
            BrlDRO.brAgents oBiz = new BrlDRO.brAgents();
            List<EdlDRO.rpAgent> oCol1 = oBiz.RepData(obj.Filter,
                obj.ATypeID, obj.ProvinceID, obj.CityID,
                obj.DateIni, obj.DateEnd,
                Wpf256.bcApplication._UserLog);

            #region Orders
            var SortedList1 = oCol1.OrderBy(x => x.Name);
            switch (obj.Orders)
            {
                case 1:
                    SortedList1 = oCol1.OrderBy(x => x.AgentID);
                    break;
                case 2:
                    SortedList1 = oCol1.OrderBy(x => x.Cuit);
                    break;
                case 3:
                    SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.Name);
                    break;
            }
            #endregion

            #region Groups
            Reports.Trazabilidad.dsRepTrazabilidad.dtAgentsDataTable dt1 = new Reports.Trazabilidad.dsRepTrazabilidad.dtAgentsDataTable();
            foreach (EdlDRO.rpAgent oEnt in SortedList1)
            {
                string Grupo = "";
                switch (obj.Orders)
                {
                    case 1:
                        Grupo = oEnt.ATypeName;
                        break;
                    case 5:
                        Grupo = oEnt.ProvinceName;
                        break;
                }
                dt1.AdddtAgentsRow(Wpf256.BaseHelper.StrZero(oEnt.AgentID, 5),
                    oEnt.Name,
                    Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                    oEnt.ProvCode, oEnt.CityName,
                    oEnt.Cuit, oEnt.IvaName,
                    oEnt.Gln, Wpf256.BaseHelper.BoolToString((bool)oEnt.GlnActive),
                    oEnt.ATypeName,
                    Wpf256.BaseHelper.BoolToString((bool)oEnt.AdmDoc),
                    Wpf256.BaseHelper.BoolToString((bool)oEnt.ExcepCompras),
                    Wpf256.BaseHelper.BoolToString((bool)oEnt.ExcepVentas),
                    oEnt.SNTDateAlta,oEnt.SNTDateModi,oEnt.SNTDateBaja,
                    Grupo);
            }
            #endregion

            FormRep.BuildReport(new Reports.Trazabilidad.rpAgentes(), dt1, oCF);
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.rfAgent obj = (EdlDRO.rfAgent)_oEntContext;
        }
    }
}