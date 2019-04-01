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
    public partial class cnRepsSAccounts : Wpf256.cnReps
    {
        public cnRepsSAccounts()
        {
            EdlERP.Deudores.rfAccount def = new EdlERP.Deudores.rfAccount();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfAccount();
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE VTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE EMISION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE HISTORICO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES BALANCE GENERAL" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES RESUMEN GENERAL" });
            ReportOrders = "TIPO DE VENTA,CLIENTE,TIPO DE CLIENTE,PROVINCIA";
            ReportGroups = "COMPROBANTE,TIPO DE VENTA,CLIENTE,TIPO DE CLIENTE,PROVINCIA";

            InitializeComponent();
        }


        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfAccount obj = (EdlERP.Deudores.rfAccount)_oEntContext;
                BrlERP.brCustomers oBiz = new BrlERP.brCustomers();
                switch(obj.Report)
                {
                    case 1:
                        Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable dt = new Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable();

                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
    }
}