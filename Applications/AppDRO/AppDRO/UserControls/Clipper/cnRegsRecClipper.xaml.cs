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

namespace AppDRO
{
    public partial class cnRegsRecClipper : Wpf256.cnRegs
    {
        public cnRegsRecClipper()
        {
            _oEntContext = new EdlDRO.Deudores.cmRegsREClipper();
            EdlDRO.Deudores.cmRegsREClipper def = new EdlDRO.Deudores.cmRegsREClipper();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.ProcID = 3;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Deudores.cmRegsREClipper obj = (EdlDRO.Deudores.cmRegsREClipper)_oEntContext;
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
            EdlDRO.Deudores.cmRegsREClipper obj = (EdlDRO.Deudores.cmRegsREClipper)_oEntContext;
            BrlDRO.Deudores.brRegsREClipper oBrl = new BrlDRO.Deudores.brRegsREClipper();
            try
            {
                pgbBegin(4);
                pgbUpdate(1);
                oBrl.UpdInvoices(Wpf256.bcApplication._UserLog);
                pgbUpdate(2);
                oBrl.GetInvoices(obj.Invoices, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                if (obj.Invoices.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES PENDIENTES");
                else
                {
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
                List<EdlDRO.Deudores.enSQLREClipper> oSQLClip = new List<EdlDRO.Deudores.enSQLREClipper>();
                EdlDRO.Deudores.cmRegsREClipper obj = (EdlDRO.Deudores.cmRegsREClipper)_oEntContext;
                pgbBegin(obj.Invoices.Count);
                int Counter = 0;
                foreach (EdlDRO.Deudores.enDocREClipper item in obj.Invoices)
                {
                    oSQLClip.Add(new EdlDRO.Deudores.enSQLREClipper()
                    {
                        Recibo = item.PayNum,
                        CodCli = item.CustomerID,
                        CodCliD = item.CustDocDID,
                        DocTipD = item.DocD.Substring(0, 2),
                        DocPtoD = Convert.ToInt32(item.DocD.Substring(3, 5)),
                        DocNumD = Convert.ToInt32(item.DocD.Substring(8, 8)),
                        CodCliC = item.CustDocCID,
                        DocTipC = item.DocC.Substring(0, 2),
                        DocPtoC = Convert.ToInt32(item.DocC.Substring(3, 5)),
                        DocNumC = Convert.ToInt32(item.DocC.Substring(8, 8)),
                        DocID = item.DocID,
                        DocIDD = item.DocIDD,
                        DocIDC = item.DocIDC,
                        ImpPag = item.Amount
                    });
                    Counter++;
                    pgbUpdate(Counter);
                }
                BrlDRO.Deudores.brRegsREClipper oBrl = new BrlDRO.Deudores.brRegsREClipper();
                oBrl.UpdDocClipper(oSQLClip, Wpf256.bcApplication._UserLog);

                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("Clipper", Wpf256.bcApplication._UserLog);
                string Path = ColVarParams.Where(x => x.ParamName == "DOSFilePath").First().ParamValue.ToString();
                string RunClipper = ColVarParams.Where(x => x.ParamName == "RunClipper").First().ParamValue.ToString();
                if (RunClipper == "YES")
                {
                    ProcessStartInfo oDos = new ProcessStartInfo();
                    oDos.UseShellExecute = true;
                    oDos.FileName = "CSQLRECX.EXE";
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
