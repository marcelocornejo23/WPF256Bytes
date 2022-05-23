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
    public partial class cnRegsSntParameters : Wpf256.cnRegs
    {
        public cnRegsSntParameters()
        {
            _oEntContext = new EdlDRO.cmSNTParameters();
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
                EdlDRO.cmSNTParameters obj = (EdlDRO.cmSNTParameters)_oEntContext;
                BrlDRO.brRegsSNTParameters oBiz = new BrlDRO.brRegsSNTParameters();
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
                EdlDRO.cmSNTParameters obj = (EdlDRO.cmSNTParameters)_oEntContext;
                BrlDRO.brRegsSNTParameters oBiz = new BrlDRO.brRegsSNTParameters();
                oBiz.UpdData(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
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
            EdlERP.cmParameters obj = (EdlERP.cmParameters)_oEntContext;
        }
    }
}
