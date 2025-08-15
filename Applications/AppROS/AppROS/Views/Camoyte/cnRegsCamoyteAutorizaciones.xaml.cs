using EdlROS;
using EdlROS.F_WSConectado;
using EdlROS.Xml02F;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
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
using System.Xml.Serialization;
using System.Xml;
using EdlROS.Xml03S;
using System.Windows.Interop;

namespace AppROS
{
    public partial class cnRegsCamoyteAutorizaciones : Wpf256.cnRegs
    {
        EdlROS.cmRemitosElectronicas objReg;
        public cnRegsCamoyteAutorizaciones()
        {
            _oEntContext = new EdlROS.cmRemitosElectronicas();
            EdlROS.cmRemitosElectronicas def = new EdlROS.cmRemitosElectronicas();
            Edl256.InpcHelper.ResetProperties(def);
            def.DateIni = DateTime.ParseExact("20250601", "yyyyMMdd", null);
            def.DateEnd = DateTime.Now.AddDays(-1);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlROS.cmRemitosElectronicas)_oEntContext;
            dtgDetail.ItemsSource = objReg.RemitosOrdenes;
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
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                btnSearch.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                dtgDetail.ItemsSource = "";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private async void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlROS.Camoyte.brAutorizaciones oBrl = new BrlROS.Camoyte.brAutorizaciones();
            try
            {
                string RetVal = await oBrl.GetAutorizaciones();
                Wpf256.CustomControls.TaskDialog.ShowWarning(RetVal);

                //string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
                //string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
                //string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
                //var apiService = new Bdl256.ApiService(ApiUrl);

                //var loginResponse = await apiService.LoginAsync<BrlROS.Camoyte.LoginResponse>(ApiUserName, ApiPassword);

                //if (loginResponse != null)
                //{
                //    string codDrog = loginResponse.CodDrog;
                //    MessageBox.Show($"Login OK. CodDrog: {codDrog}");
                //    Wpf256.CustomControls.TaskDialog.ShowWarning("FALLO EL LOGIN EN LA API");
                //}
                //else
                //{
                //    Wpf256.CustomControls.TaskDialog.ShowWarning("FALLO EL LOGIN EN LA API");
                //}


                //pgbBegin(4);
                //pgbUpdate(3);
                //oBrl.GetOrdenesErrores(objReg, Wpf256.bcApplication._UserLog);
                //if (objReg.RemitosOrdenes.Count == 0)
                //{
                //    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ORDENES CON ERRORES PARA CONTROLAR");
                //}
                //else
                //{
                //    dtgDetail.ItemsSource = objReg.RemitosOrdenes;
                //    DateIni.IsEnabled = false;
                //    DateEnd.IsEnabled = false;
                //    btnSearch.IsEnabled = false;
                //    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                //    if (chw != null)
                //    {
                //        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                //        ucr.btnEnabled(true, false);
                //    }
                //}
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            finally
            {
                //pgbEnd();
            }
        }
        #endregion

        #region dtgDetail_RowDetailsVisibilityChanged
        private void dtgDetail_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            if (dgp.RowDetailVisible)
            {
                try
                {
                    int DocID = objReg.RemitosOrdenes[dtgDetail.SelectedIndex].DocID;
                    var Productos = objReg.RemitosProductos.Where(x => x.DocID == DocID).OrderBy(x => x.ProductName).ToList();
                    foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        dtg.ItemsSource = Productos;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                BrlROS.brActivia oBiz = new BrlROS.brActivia();
                oBiz.UpdTransaction02F(objReg.Respuestas, Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        #region DtgUpdate
        private void dtgUpdate()
        {
            Dispatcher.Invoke(() =>
            {
                objReg.UpdTotales();
                pgbUpdate(objReg.TotRemitos);
            });
        }
        #endregion
        public override void Debug()
        {
        }
    }
}
