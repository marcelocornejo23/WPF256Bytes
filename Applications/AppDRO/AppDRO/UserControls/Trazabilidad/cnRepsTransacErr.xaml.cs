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
    public partial class cnRepsTransacErr : Wpf256.cnReps
    {
        public cnRepsTransacErr()
        {
            EdlDRO.Trazabilidad.rfTransacInf def = new EdlDRO.Trazabilidad.rfTransacInf();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Trazabilidad.rfTransacInf();
            EdlDRO.Trazabilidad.rfTransacInf obj = (EdlDRO.Trazabilidad.rfTransacInf)_oEntContext;
            obj.ErrState = " ";
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSACCIONES RECHAZADAS DETALLE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSACCIONES RECHAZADAS RESUMEN" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.Trazabilidad.rfTransacInf obj = (EdlDRO.Trazabilidad.rfTransacInf)_oEntContext;
                obj.Doc = String.IsNullOrEmpty(obj.Doc) ? "" : obj.Doc;
                BrlDRO.Trazabilidad.brRepTransacInf oBiz = new BrlDRO.Trazabilidad.brRepTransacInf();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol0 = oBiz.RepTransacErrDet(obj.ErrState, obj.Doc, obj.ErrorID, obj.DateIni, obj.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate).ThenBy(x => x.TransNum).ThenBy(x => x.DocPto).
                            ThenBy(x => x.DocPto).ThenBy(x => x.ProductName).ThenBy(x => x.GTIN).ThenBy(x => x.numero_serial);
                        Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable dt0 = new Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable();
                        foreach (EdlDRO.Trazabilidad.rpTransacInfDet item in SortedList0)
                        {
                            dt0.AdddtTransacInfDetRow(item.Doc, item.DocID, Wpf256.BaseHelper.StrZero(item.DocPto, 4),
                                Wpf256.BaseHelper.StrZero(item.DocNum, 8), item.DocDate, item.TransNum,
                                item.CreDate, item.Convenio, item.f_evento, item.h_evento, item.id_evento, item.evento, item.ErrMsg, item.State,
                                Wpf256.BaseHelper.StrZero(item.OperadorID, 5, true), item.Operador, item.GLN, item.CUIT,
                                Wpf256.BaseHelper.StrZero(item.EntidadID, 5, true), item.Entidad, item.n_remito, item.n_factura,
                                item.SerialID, item.GTIN, item.numero_serial, Wpf256.BaseHelper.StrZero(item.ProductID, 5, true),
                                item.ProductName, item.Detail, item.ProductName.TrimEnd() + " " + item.Detail.TrimEnd(), 
                                item.lote, item.vencimiento, item.ErrState);
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new Reports.Trazabilidad.rpTransacErrDet(), dt0, oCF);
                        break;
                    case 1:
                        List<EdlDRO.Trazabilidad.rpTransacErrSum> oCol1 = oBiz.RepTransacErrSum(obj.ErrState, obj.Doc, obj.ErrorID, obj.DateIni, obj.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.ErrState).ThenBy(x => x.ErrorID).ThenBy(x => x.Doc);
                        Reports.Trazabilidad.dsRepTrazabilidad.dtTransacErrSumDataTable dt1 = new Reports.Trazabilidad.dsRepTrazabilidad.dtTransacErrSumDataTable();
                        foreach (EdlDRO.Trazabilidad.rpTransacErrSum item in SortedList1)
                        {
                            dt1.AdddtTransacErrSumRow(item.ErrState, item.ErrorID, item.Description, item.Doc, item.Series);
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new Reports.Trazabilidad.rpTransacErrSum(), dt1, oCF);
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}