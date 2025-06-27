using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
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
    public partial class cnRepsPIncomes : Wpf256.cnReps
    {
        EdlDRO.Compras.rfPIncomes objRep;
        public cnRepsPIncomes()
        {
            EdlDRO.Compras.rfPIncomes def = new EdlDRO.Compras.rfPIncomes();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.rfPIncomes();
            objRep = (EdlDRO.Compras.rfPIncomes)_oEntContext;
            ReportTypes.Add(new Edl256.edReportType { Name = "RECEPCION DE INGRESOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "INGRESOS PENDIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "INGRESOS RECHAZADOS" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            BrlDRO.Compras.brRepIncomes oBiz = new BrlDRO.Compras.brRepIncomes();
            List<EdlDRO.Compras.rpIncomes> oCol = oBiz.RepData(objRep.Report,
                objRep.SupplierID, objRep.CarrierID,
                objRep.DateIni, objRep.DateEnd, Wpf256.bcApplication._UserLog);
            var SortedList=oCol.OrderBy(x => x.DocDate);
            Reports.Compras.dsRepCompras.dtIncomesDataTable dt = new Reports.Compras.dsRepCompras.dtIncomesDataTable();
            foreach (EdlDRO.Compras.rpIncomes oEnt in SortedList)
            {
                dt.AdddtIncomesRow(Wpf256.BaseHelper.StrZero(oEnt.DocID, 8),
                    oEnt.FechaDia,
                    Wpf256.BaseHelper.StrZero(oEnt.FechaHor, 2),
                    Wpf256.BaseHelper.StrZero(oEnt.FechaMin, 2),
                    oEnt.Boxes,
                    oEnt.CondVehName, oEnt.CondEmbName,
                    Wpf256.BaseHelper.StrZero(oEnt.SupplierID, 2), oEnt.SupplierName,
                    Wpf256.BaseHelper.StrZero(oEnt.AgentID, 2), oEnt.AgentName,
                    Wpf256.BaseHelper.StrZero(oEnt.CarrierID, 2), oEnt.CarrierName,
                    oEnt.StdID, Wpf256.BaseHelper.StrZero(oEnt.IngID, 8),
                    oEnt.RemNum > 0 ? oEnt.RemLet + Wpf256.BaseHelper.StrZero(oEnt.RemPto, 8) + Wpf256.BaseHelper.StrZero(oEnt.RemNum, 8) : "",
                    oEnt.InvNum > 0 ? oEnt.InvLet + Wpf256.BaseHelper.StrZero(oEnt.InvPto, 8) + Wpf256.BaseHelper.StrZero(oEnt.InvNum, 8) : ""
                    );
            }
            oCF.Add(new Edl256.dtColumnFormat { Caption = "FechaDia", MaxLength = 8, Format = "D" });
            oCF.Add(new Edl256.dtColumnFormat { Caption = "Bultos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            FormRep.BuildReport(new Reports.Logistica.rpDispatchs(), dt, oCF);
        }
        #endregion
    }
}