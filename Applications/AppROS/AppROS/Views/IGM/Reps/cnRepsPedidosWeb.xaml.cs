using System;
using System.Collections.Generic;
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

namespace AppROS
{
    public partial class cnRepsPedidosWeb : Wpf256.cnReps
    {
        EdlROS.IGM.rfPedidos objRep;
        public cnRepsPedidosWeb()
        {
            EdlROS.IGM.rfPedidos def = new EdlROS.IGM.rfPedidos();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlROS.IGM.rfPedidos();
            objRep = (EdlROS.IGM.rfPedidos)_oEntContext;
            ReportTypes.Add(new Edl256.edReportType { Name = "PEDIDOS FARMACIAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "PEDIDOS PRODUCTOS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "PRODUCTOS FALTANTES" });
            ReportOrders = "FECHA ASCENDENTE,FECHA DESCENDENTE";
            ReportFilter = "PENDIENTES,TODOS LOS PEDIDOS";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            CodigoConvenio.IsEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
            CodigoCliente.IsEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
            IdEstadoPedido.IsEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
            IdMotivoRechazo.IsEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
            CodigoAlfaBeta.IsEnabled = objRep.Report == 1 ? true : false;
            CodigoLaboratorio.IsEnabled = objRep.Report == 1 || objRep.Report == 2 ? true : false;
            OrdersEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
            FilterEnabled = objRep.Report == 0 || objRep.Report == 1 ? true : false;
        }
        #endregion

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            switch (objRep.Report)
            {
                case 0:
                    #region PedidosSum
                    BrlROS.IGM.brRepPedidos oBiz0 = new BrlROS.IGM.brRepPedidos();
                    List<EdlROS.IGM.rpPedidosSum> oCol0 = await oBiz0.RepDataSum(objRep.Filter,
                        objRep.CodigoConvenio, objRep.CodigoCliente,
                        objRep.IdEstadoPedido, objRep.IdMotivoRechazo,
                        objRep.DateIni, objRep.DateEnd, Wpf256.bcApplication._UserLog, token);
                    var SortedList0 = oCol0.OrderBy(x => x.CreDate);
                    if (objRep.Orders == 1) SortedList0 = oCol0.OrderByDescending(x => x.CreDate);
                    Reports.IGM.dsRepsIGM.dtPedidosDataTable dt0 = new Reports.IGM.dsRepsIGM.dtPedidosDataTable();
                    foreach (EdlROS.IGM.rpPedidosSum item in SortedList0)
                    {
                        bool demorado = false;
                        TimeSpan difFechaCre = DateTime.Now - item.CreDate;
                        int horas = (int)difFechaCre.TotalHours;
                        if (item.DocID == 0 & horas > 1) demorado = true;
                        if (!demorado)
                        {
                            TimeSpan difFechaRes = DateTime.Now - item.ResDate;
                            int dias = (int)difFechaRes.TotalDays;
                            if (item.DocID != 0 & !string.IsNullOrEmpty(item.ResUser) &
                                    string.IsNullOrEmpty(item.NumeroComprobanteFactura) &
                                    dias > 3) demorado = true;
                        }
                        string flag = item.EstadoPedido.Substring(0, 1);
                        if (flag == "P" & item.DocID == 0 & item.CustomerID == 0) flag = "G";
                        if (flag == "P" & demorado) flag = "T";
                        if (flag == "P" & item.DocID == 0) flag = "S";
                        if (flag == "P" & item.DocID != 0 & string.IsNullOrEmpty(item.ResUser)) flag = "W";
                        dt0.AdddtPedidosRow(item.CreDate, Wpf256.BaseHelper.StrZero(item.IdPedido, 8),
                            Wpf256.BaseHelper.StrZero(item.NumeroPedido, 8), item.AutorizacionNumero,
                            Wpf256.BaseHelper.StrZero(item.CodigoCliente, 5), item.Cliente,
                            item.Prv, item.Localidad, item.CodigpConvenio,
                            item.Convenio, item.EstadoPedido, item.DescripcionMotivoRechazo,
                            Wpf256.BaseHelper.StrZero(item.DocID, 8, true),
                            item.ResDate, item.ResUser, item.FechaFactura, item.NumeroComprobanteFactura, flag);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmPedidosSum(), dt0, oCF);
                    break;
                #endregion
                case 1:
                    #region PedidosDet
                    BrlROS.IGM.brRepPedidos oBiz1 = new BrlROS.IGM.brRepPedidos();
                    List<EdlROS.IGM.rpPedidosDet> oCol1 = await oBiz1.RepDataDet(objRep.Filter,
                        objRep.CodigoConvenio, objRep.CodigoCliente,
                        objRep.IdEstadoPedido, objRep.IdMotivoRechazo,
                        objRep.CodigoAlfaBeta, objRep.CodigoLaboratorio,
                        objRep.DateIni, objRep.DateEnd, Wpf256.bcApplication._UserLog, token);
                    var SortedList1 = oCol1.OrderBy(x => x.CreDate);
                    if (objRep.Orders == 1) SortedList1 = oCol1.OrderByDescending(x => x.CreDate);
                    Reports.IGM.dsRepsIGM.dtPedidosRenglonesDataTable dt1 = new Reports.IGM.dsRepsIGM.dtPedidosRenglonesDataTable();
                    foreach (EdlROS.IGM.rpPedidosDet item in SortedList1)
                    {
                        bool demorado = false;
                        TimeSpan difFechaCre = DateTime.Now - item.CreDate;
                        int horas = (int)difFechaCre.TotalHours;
                        if (item.DocID == 0 & horas > 1) demorado = true;
                        if (!demorado)
                        {
                            TimeSpan difFechaRes = DateTime.Now - item.ResDate;
                            int dias = (int)difFechaRes.TotalDays;
                            if (item.DocID != 0 & !string.IsNullOrEmpty(item.ResUser) &
                                    string.IsNullOrEmpty(item.NumeroComprobanteFactura) &
                                    dias > 3) demorado = true;
                        }
                        string flag = item.EstadoPedido.Substring(0, 1);
                        if (flag == "P" & item.DocID == 0 & item.CustomerID == 0) flag = "G";
                        if (flag == "P" & demorado) flag = "T";
                        if (flag == "P" & item.DocID == 0) flag = "S";
                        if (flag == "P" & item.DocID != 0 & string.IsNullOrEmpty(item.ResUser)) flag = "W";
                        dt1.AdddtPedidosRenglonesRow(item.CreDate, Wpf256.BaseHelper.StrZero(item.IdPedido, 5),
                            Wpf256.BaseHelper.StrZero(item.NumeroPedido, 8), item.AutorizacionNumero,
                            Wpf256.BaseHelper.StrZero(item.CodigoCliente, 5), item.Cliente,
                            item.Prv, item.Localidad, item.CodigpConvenio,
                            item.Convenio, item.EstadoPedido, item.DescripcionMotivoRechazo,
                            Wpf256.BaseHelper.StrZero(item.DocID, 8, true),
                            item.ResDate, item.ResUser, item.FechaFactura, item.NumeroComprobanteFactura,
                            Wpf256.BaseHelper.StrZero(item.CodigoAlfaBeta, 5), item.Producto, item.Laboratorio,
                            item.CantidadPedida, item.CantidadEnFalta, item.CantidadEntregada, flag);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmPedidosPro(), dt1, oCF);
                    break;
                #endregion
                case 2:
                    #region PedidosFal
                    BrlROS.IGM.brRepPedidos oBiz2 = new BrlROS.IGM.brRepPedidos();
                    List<EdlROS.IGM.rpPedidosFal> oCol2 = await oBiz2.RepDataFal(objRep.CodigoLaboratorio,
                        objRep.DateIni, objRep.DateEnd, Wpf256.bcApplication._UserLog, token);
                    var SortedList2 = oCol2.OrderBy(x => x.Producto);
                    Reports.IGM.dsRepsIGM.dtPedidosFaltantesDataTable dt2 = new Reports.IGM.dsRepsIGM.dtPedidosFaltantesDataTable();
                    foreach (EdlROS.IGM.rpPedidosFal item in SortedList2)
                    {
                        dt2.AdddtPedidosFaltantesRow(Wpf256.BaseHelper.StrZero(item.CodigoAlfaBeta, 5), item.Producto,
                            item.CodigoLaboratorio, item.Laboratorio, item.CantidadEnFalta);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmPedidosFal(), dt2, oCF);
                    break;
                    #endregion
            }
        }
        #endregion
    }
}
