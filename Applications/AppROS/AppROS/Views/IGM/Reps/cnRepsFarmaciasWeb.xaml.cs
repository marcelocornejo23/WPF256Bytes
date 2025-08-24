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
    public partial class cnRepsFarmaciasWeb : Wpf256.cnReps
    {
        EdlROS.IGM.rfFarmacias objRep;
        public cnRepsFarmaciasWeb()
        {
            EdlROS.IGM.rfFarmacias def = new EdlROS.IGM.rfFarmacias();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlROS.IGM.rfFarmacias();
            objRep = (EdlROS.IGM.rfFarmacias)_oEntContext;
            ReportTypes.Add(new Edl256.edReportType { Name = "FARMACIAS CONVENIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "FARMACIAS PENDIENTES", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "FARMACIAS PADRON IGM", VerticalOrientation = false });
            ReportOrders = "FARMACIA,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            switch (objRep.Report)
            {
                case 0:
                    #region Clientes
                    BrlROS.IGM.brClientes oBiz0 = new BrlROS.IGM.brClientes();
                    List<EdlROS.IGM.enClientes> oCol0 = await oBiz0.RepData(objRep.CodigoLocalidad,
                        objRep.CodigoProvincia, Wpf256.bcApplication._UserLog, token);
                    var SortedList0 = oCol0.OrderBy(x => x.Descripcion);
                    switch (objRep.Orders)
                    {
                        case 1:
                            SortedList0 = oCol0.OrderBy(x => x.Prv).ThenBy(x => x.Localidad).ThenBy(x => x.Descripcion);
                            break;
                    }
                    Reports.IGM.dsRepsIGM.dtFarmaciasDataTable dt0 = new Reports.IGM.dsRepsIGM.dtFarmaciasDataTable();
                    foreach (EdlROS.IGM.enClientes item in SortedList0)
                    {
                        string grupo = "";
                        switch (objRep.Orders)
                        {
                            case 1:
                                grupo = item.Provincia;
                                break;
                        }
                        dt0.AdddtFarmaciasRow(Wpf256.BaseHelper.StrZero(item.CodigoCliente, 6), item.CustomerID, item.Descripcion,
                            item.Direccion, item.Localidad, item.Prv, "", "", "", grupo);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmClientes(), dt0, oCF);
                    break;
                #endregion
                case 1:
                case 2:
                    #region Farmacias
                    BrlROS.IGM.brFarmacias oBiz1 = new BrlROS.IGM.brFarmacias();
                    List<EdlROS.IGM.enFarmacias> oCol1 = await oBiz1.RepData(objRep.CodigoLocalidad,
                        objRep.CodigoProvincia, objRep.Report == 2 ? false : true, Wpf256.bcApplication._UserLog, token);
                    var SortedList1 = oCol1.OrderBy(x => x.Descripcion);
                    switch (objRep.Orders)
                    {
                        case 1:
                            SortedList1 = oCol1.OrderBy(x => x.Prv).ThenBy(x => x.Localidad).ThenBy(x => x.Descripcion);
                            break;
                    }
                    Reports.IGM.dsRepsIGM.dtFarmaciasDataTable dt1 = new Reports.IGM.dsRepsIGM.dtFarmaciasDataTable();
                    foreach (EdlROS.IGM.enFarmacias item in SortedList1)
                    {
                        string grupo = "";
                        switch (objRep.Orders)
                        {
                            case 1:
                                grupo = item.Prv;
                                break;
                        }
                        dt1.AdddtFarmaciasRow(Wpf256.BaseHelper.StrZero(item.CodigoCliente, 6), item.CustomerID, item.Descripcion,
                            item.Direccion, item.Localidad, item.Prv, item.Cuit, item.Gln, item.CodigoPami, grupo);
                    }
                    FormRep.BuildReport(new Reports.IGM.rpIgmFarmacias(), dt1, oCF);
                    break;
                    #endregion
            }
        }
        #endregion
    }
}
