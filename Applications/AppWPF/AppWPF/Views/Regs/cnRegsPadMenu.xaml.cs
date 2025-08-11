using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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

namespace AppWPF
{
    public partial class cnRegsPadMenu : Wpf256.cnRegs
    {
        public cnRegsPadMenu()
        {
            _oEntContext = new EdlWPF.rgPadMenu();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlWPF.rgPadMenu obj = (EdlWPF.rgPadMenu)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            dtgParent.IsReadOnlyChanged();
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                EdlWPF.rgPadMenu obj = (EdlWPF.rgPadMenu)_oEntContext;
                BrlWPF.brRegsPadMenu oBiz = new BrlWPF.brRegsPadMenu();
                oBiz.GetData(obj.Detail, Wpf256.bcApplication._UserLog);
                if ((obj.Detail.Count + 1) * 20 > dtgParent.Height)
                    dtgParent.Height = (obj.Detail.Count + 1) * 20;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            EdlWPF.rgPadMenu obj = (EdlWPF.rgPadMenu)_oEntContext;
            string RetVal = "NO SE HA INGRESADO NINGUN RENGLON VALIDO EN LA GRILLA";
            try
            {
                for (int i = 0; i < obj.Detail.Count; i++)
                {
                    if (obj.Detail[i].OrdNum != 0)
                    {
                        RetVal = "";
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                EdlWPF.rgPadMenu obj = (EdlWPF.rgPadMenu)_oEntContext;
                pgbBegin(10);
                if (obj.Detail[obj.Detail.Count - 1].OrdNum == 0)
                    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                pgbUpdate(5);
                BrlWPF.brRegsPadMenu oBiz = new BrlWPF.brRegsPadMenu();
                int Flag = oBiz.UpdData(obj.Detail, Wpf256.bcApplication._UserLog);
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
