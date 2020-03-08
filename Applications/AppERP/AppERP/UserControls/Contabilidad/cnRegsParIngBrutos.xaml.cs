using System;
using System.Collections.Generic;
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
using Wpf256;

namespace AppERP
{
    public partial class cnRegsParIngBrutos : Wpf256.cnRegs
    {
        public List<EdlERP.dgParIngBrutos> _oEntCollection = new List<EdlERP.dgParIngBrutos>();
        public cnRegsParIngBrutos()
        {
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            //if (bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth >= 1600)
            //    dtgParent.Width = 1560;
            //else
            //    dtgParent.Width = 1200;
            

                Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                BrlERP.brRegsParIngBrutos oBiz = new BrlERP.brRegsParIngBrutos();
                oBiz.GetData(_oEntCollection, Wpf256.bcApplication._UserLog);
                dtgParent.ItemsSource = _oEntCollection;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                dtgParent.GetCell(0, 1).Focus();
                dtgParent.BeginEdit();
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
                pgbBegin(10);
                pgbUpdate(5);
                BrlERP.brRegsParIngBrutos oBiz = new BrlERP.brRegsParIngBrutos();
                int Flag = oBiz.UpdData(_oEntCollection, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion
    }
}
