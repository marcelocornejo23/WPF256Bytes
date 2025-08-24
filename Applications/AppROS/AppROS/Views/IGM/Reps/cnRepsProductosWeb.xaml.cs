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
    public partial class cnRepsProductosWeb : Wpf256.cnReps
    {
        EdlROS.IGM.rfProductos objRep;
        public cnRepsProductosWeb()
        {
            EdlROS.IGM.rfProductos def = new EdlROS.IGM.rfProductos();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlROS.IGM.rfProductos();
            objRep = (EdlROS.IGM.rfProductos)_oEntContext;
            ReportTypes.Add(new Edl256.edReportType { Name = "PRODUCTOS CONVENIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PRODUCTOS EXCLUSIVOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PRODUCTOS NO COMERCIALIZADOS" });
            ReportOrders = "PRODUCTO,LABORATORIO,STOCK";
            InitializeComponent();
        }

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            switch (objRep.Report)
            {
                case 0:
                case 1:
                case 2:
                    #region Productos
                    BrlROS.IGM.brProductos oBiz0 = new BrlROS.IGM.brProductos();
                    List<EdlROS.IGM.enProductos> oCol0 = await oBiz0.RepData(objRep.Report,
                        objRep.CodigoLaboratorio,
                        Wpf256.bcApplication._UserLog, token);
                    var SortedList0 = oCol0.OrderBy(x => x.Descripcion);
                    switch (objRep.Orders)
                    {
                        case 1:
                            SortedList0 = oCol0.OrderBy(x => x.Laboratorio).ThenBy(x => x.Descripcion);
                            break;
                        case 2:
                            SortedList0 = oCol0.OrderByDescending(x => x.CantidadDisponible);
                            break;
                    }
                    Reports.IGM.dsRepsIGM.dtProductosDataTable dt0 = new Reports.IGM.dsRepsIGM.dtProductosDataTable();
                    foreach (EdlROS.IGM.enProductos item in SortedList0)
                    {
                        string grupo = "";
                        switch (objRep.Orders)
                        {
                            case 1:
                                grupo = item.Laboratorio;
                                break;
                        }
                        dt0.AdddtProductosRow(Wpf256.BaseHelper.StrZero(item.CodigoAlfaBeta, 5), item.Descripcion,
                            !item.SinFalta, item.NoComercializado, item.CodigoBarras,
                            item.Troquel, item.Laboratorio, item.Stock, item.Reservado, item.CantidadDisponible, grupo);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmProductos(), dt0, oCF);
                    break;
                    #endregion
            }
        }
        #endregion
    }
}
