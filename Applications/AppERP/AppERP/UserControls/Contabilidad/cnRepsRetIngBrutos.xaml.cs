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
    public partial class cnRepsRetIngBrutos : Wpf256.cnReps
    {
        public cnRepsRetIngBrutos()
        {
            EdlERP.rfIngBrutos def = new EdlERP.rfIngBrutos();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfIngBrutos();
            ReportTypes.Add(new Edl256.edReportType { Name = "RETENCIONES DE INGRESOS BRUTOS", VerticalOrientation = false });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfIngBrutos obj = (EdlERP.rfIngBrutos)_oEntContext;
                BrlERP.brRetIngBrutos oBiz = new BrlERP.brRetIngBrutos();
                List<EdlERP.enRetencionesPas> oCol = oBiz.RepData(obj.ProvinceID, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.TaxName).ThenBy(x => x.DocDate).ThenBy(x => x.CerPto).ThenBy(x => x.CerNum);
                Reports.Contabilidad.dsRepContabilidad.dtRetencionesDataTable dt = new Reports.Contabilidad.dsRepContabilidad.dtRetencionesDataTable();
                foreach (EdlERP.enRetencionesPas item in SortedList)
                {
                    dt.AdddtRetencionesRow(Wpf256.BaseHelper.StrZero(item.CerPto, 4) + Wpf256.BaseHelper.StrZero(item.CerNum, 8),
                        item.DocDate,
                        Wpf256.BaseHelper.StrZero(item.DocPto, 4) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                        item.Cuit,
                        item.Concepto,
                        item.AmountMin,
                        item.Tasa,
                        item.AmountPayM,
                        item.AmountPay,
                        item.AmountGrav,
                        item.AmountRetM,
                        item.AmountRet,
                        item.TaxName);
                }
                FormRep.BuildReport(new Reports.Contabilidad.rpRetGanancias(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}