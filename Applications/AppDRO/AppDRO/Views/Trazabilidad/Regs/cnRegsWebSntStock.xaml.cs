using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnRegsWebSntStock : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatStock obj;
        public cnRegsWebSntStock()
        {
            _oEntContext = new EdlDRO.rgAnmatStock();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (EdlDRO.rgAnmatStock)_oEntContext;
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                dtgDetail.ItemsSource = "";
                obj.SumQtyReg = 0;
                obj.Detail.Clear();
                dtgDetail.ItemsSource = obj.Detail;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                Gtin.IsEnabled = true;
                NombreMedicamento.IsEnabled = true;
                PresentacionMedicamento.IsEnabled = true;
                Gln.IsEnabled = true;
                btnSearch.IsEnabled = true;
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
            if (string.IsNullOrEmpty(obj.Gtin) & string.IsNullOrEmpty(obj.Gln) &
                string.IsNullOrEmpty(obj.NombreMedicamento) &
                string.IsNullOrEmpty(obj.PresentacionMedicamento) & 
                obj.CantidadMedicamento == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    pgbBegin(2);
                    dtgDetail.ItemsSource = "";
                    Gtin.IsEnabled = false;
                    NombreMedicamento.IsEnabled = false;
                    PresentacionMedicamento.IsEnabled = false;
                    Gln.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(1);
                    obj.Detail = SntDRO.WsSNTHelper.GetConsultaStock(obj.Gtin, obj.Gln, 
                        obj.NombreMedicamento, obj.PresentacionMedicamento, 
                        obj.CantidadMedicamento, Wpf256.bcApplication._UserLog);
                    dtgDetail.ItemsSource = obj.Detail;
                    obj.SumQtyReg = obj.Detail.Count();
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    pgbEnd();
                    if (obj.Detail.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON DATOS");
                }
                catch (Exception exCmd)
                {
                    pgbEnd();
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    Init();
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (obj.Detail.Count == 0)
                RetVal = "NO SE OBTUVIERON DATOS";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(obj.Detail.Count);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(obj.Detail);
                string XmlPath = "ArrayOfStock/stock";
                int ProcTypeID = 2;
                ErrMsg = SntDRO.WsSNTHelper.UpdWebService(ProcTypeID, XmlPath, XmlCols, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.rgAnmatStock obj = (EdlDRO.rgAnmatStock)_oEntContext;
        }
    }
}
