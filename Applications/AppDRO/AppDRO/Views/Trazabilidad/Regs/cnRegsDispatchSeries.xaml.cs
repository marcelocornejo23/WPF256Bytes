using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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
    public partial class cnRegsDispatchSeries : Wpf256.cnRegs
    {
        EdlDRO.cmDispachSerie objReg;
        public cnRegsDispatchSeries()
        {
            _oEntContext = new EdlDRO.cmDispachSerie();
            EdlDRO.cmDispachSerie def = new EdlDRO.cmDispachSerie();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DocPto = 2;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmDispachSerie)_oEntContext;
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
                BrlDRO.Trazabilidad.brDispatchSeries oBiz = new BrlDRO.Trazabilidad.brDispatchSeries();
                RetVal = oBiz.UpdData(objReg, Wpf256.bcApplication._UserLog);
                pgbEnd();
                if (!string.IsNullOrEmpty(RetVal))
                {
                    int b = 0;
                    int a = 1 / b;
                }
            }
            catch (Exception exCmd)
            {
                if (!string.IsNullOrEmpty(RetVal))
                {
                    Exception ex = new Exception(RetVal);
                    throw (ex);
                }
                else
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
