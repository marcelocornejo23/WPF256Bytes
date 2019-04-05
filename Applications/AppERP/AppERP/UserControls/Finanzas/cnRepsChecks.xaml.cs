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
    public partial class cnRepsChecks : Wpf256.cnReps
    {
        public cnRepsChecks()
        {
            EdlERP.rfCheck def = new EdlERP.rfCheck();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfCheck();
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EN CARTERA" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES DEPOSITADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN COBRANZAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN ING.VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS EN PAGOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS EN PAGOS VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECHAZADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECHAZADOS ND PENDIENTE" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfCashBook obj = (EdlERP.rfCashBook)_oEntContext;
            BankID.IsEnabled = obj.Report == 1 ? true : false;
            BankID.Visibility = obj.Report < 3 || obj.Report == 4 || obj.Report == 6 ? Visibility.Visible : Visibility.Collapsed;
            CustomerID.IsEnabled = obj.Report == 3 || obj.Report == 7 || obj.Report == 8 ? true : false;
            CustomerID.Visibility = obj.Report == 3 || obj.Report == 7 || obj.Report == 8 ? Visibility.Visible : Visibility.Collapsed;
            SupplierID.IsEnabled = obj.Report == 5 ? true : false;
            SupplierID.Visibility = obj.Report == 5 ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCheck obj = (EdlERP.rfCheck)_oEntContext;
                BrlERP.brChecksRep oBiz = new BrlERP.brChecksRep();
                Reports.Finanzas.dsRepFinanzas.dtChecksDataTable dt = new Reports.Finanzas.dsRepFinanzas.dtChecksDataTable();
                switch (obj.Report)
                {
                    case 0:
                        #region CheckTPend
                        List<EdlERP.rpCheckBook> oCol0 = oBiz.RepCheckTPend(
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList0)
                        {
                            string bankname = item.BankName.Trim() + "     " + item.ProvinceID + " " + item.CityName.Trim();
                            dt.AdddtChecksRow(item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                "","","","");
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckPend(), dt, oCF);
                        break;
                    #endregion
                    case 1:
                        #region CheckPBook
                        List<EdlERP.rpCheckBook> oCol1 = oBiz.RepCheckPBook(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList1)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvinceID + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI, 
                                item.DocO);
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckPend(), dt, oCF);
                        break;
                        #endregion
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