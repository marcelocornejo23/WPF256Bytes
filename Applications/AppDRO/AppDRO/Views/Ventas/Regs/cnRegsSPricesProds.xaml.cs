using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class cnRegsSPricesProds : Wpf256.cnRegs
    {
        public cnRegsSPricesProds()
        {
            _oEntContext = new EdlDRO.cmParameters();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

            DataContext = _oEntContext;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                EdlDRO.cmParameters obj = (EdlDRO.cmParameters)_oEntContext;
                BrlDRO.brRegsParameters oBiz = new BrlDRO.brRegsParameters();
                oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, true);
                }

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(5);
                EdlDRO.cmParameters obj = (EdlDRO.cmParameters)_oEntContext;
                BrlDRO.brRegsParameters oBiz = new BrlDRO.brRegsParameters();
                oBiz.UpdProd(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESO FINALIZADO");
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
            EdlDRO.cmParameters obj = (EdlDRO.cmParameters)_oEntContext;
        }
    }
}
