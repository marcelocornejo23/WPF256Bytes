using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Diagnostics;

namespace AppDRO
{
    public partial class cnRegsSisClipper : Wpf256.cnRegs
    {
        public cnRegsSisClipper()
        {
            _oEntContext = new EdlDRO.Deudores.cmRegsNCClipper();
            EdlDRO.Deudores.cmRegsNCClipper def = new EdlDRO.Deudores.cmRegsNCClipper();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.ProcID = 3;
            def.DateIni = DateTime.ParseExact("20181031", "yyyyMMdd", null);
            def.DateEnd = DateTime.Now;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
            dtgParent.ItemsSource = obj.Invoices;
            ShowPass = true;
            OkMsg = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
            BrlDRO.Deudores.brRegsNCClipper oBrl = new BrlDRO.Deudores.brRegsNCClipper();
            try
            {
                pgbBegin(4);
                pgbUpdate(2);
                oBrl.GetInvoices(obj.Invoices, obj.ProcID, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                if (obj.Invoices.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES PENDIENTES DE CREDITO");
                else
                {
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                List<EdlDRO.Deudores.enSQLClipper> oSQLClip = new List<EdlDRO.Deudores.enSQLClipper>();
                EdlDRO.Deudores.cmRegsNCClipper obj = (EdlDRO.Deudores.cmRegsNCClipper)_oEntContext;
                pgbBegin(obj.Invoices.Count);
                int Counter = 0;
                foreach (EdlDRO.Deudores.enDocNCClipper item in obj.Invoices)
                {
                    string docdate = "{d'" + Bdl256.fnHelper.ConvertToYYYY_MM_DD(item.DocDate) + "'}";
                    string candate = "{d'1999-01-01'}";
                    string cantip = "";
                    int cannum = 0;
                    if (!String.IsNullOrEmpty(item.StdDoc))
                    {
                        cantip = item.StdDoc.Substring(0, 2);
                        cannum = Convert.ToInt32(item.StdDoc.Substring(7, 8));
                        candate= "{d'" +item.StdDoc.Substring(22,4)+"-"+item.StdDoc.Substring(19,2)+"-"+item.StdDoc.Substring(16,2) + "'}";
                    }
                    oSQLClip.Add(new EdlDRO.Deudores.enSQLClipper()
                    {
                        CodCli = item.CustomerID,
                        DocTip = item.Doc,
                        DocPto = item.DocPto,
                        DocNum = item.DocNum,
                        DocFec = docdate,
                        ImpTop = item.Amount,
                        ImpPib = item.AmountPIBr,
                        TmpNum = item.TmpNum,
                        CanTip = cantip,
                        CanNum = cannum,
                        CanFec = candate,
                        NotDes = item.StdDoc
                    });
                    Counter++;
                    pgbUpdate(Counter);
                }
                BrlDRO.Deudores.brRegsNCClipper oBrl = new BrlDRO.Deudores.brRegsNCClipper();
                oBrl.UpdDocClipper(oSQLClip, Wpf256.bcApplication._UserLog);

                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", Wpf256.bcApplication._UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "DOSFilePath").First().ParamValue.ToString();
                string RunClipper = ColVarParams.Where(x => x.ParamName == "RunClipper").First().ParamValue.ToString();
                if (RunClipper == "YES")
                {
                    ProcessStartInfo oDos = new ProcessStartInfo();
                    oDos.UseShellExecute = true;
                    oDos.FileName = "CSQLCLIP.EXE";
                    oDos.WorkingDirectory = Path;
                    System.Diagnostics.Process.Start(oDos);
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            if (!String.IsNullOrEmpty(RetVal))
            {
                RetValHeader = "LOS SIGUIENTES COMPROBANTES QUEDARON PENDIENTES";
            }
            return RetVal;
        }
        #endregion
    }
}
