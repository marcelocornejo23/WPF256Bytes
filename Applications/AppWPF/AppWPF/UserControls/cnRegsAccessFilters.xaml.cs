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
    public partial class cnRegsAccessFilters : Wpf256.cnRegs
    {
        public Edl256.FullObservableCollection<EdlWPF.dgAccessFilter> _oEntCollection = new Edl256.FullObservableCollection<EdlWPF.dgAccessFilter>();
        public cnRegsAccessFilters()
        {
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.ItemsSource = _oEntCollection;
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                _oEntCollection.Clear();
                BrlWPF.brRegsAccessFilters oBiz = new BrlWPF.brRegsAccessFilters();
                oBiz.GetData(_oEntCollection, Wpf256.bcApplication._UserLog);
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
            string RetVal = "NO SE HA INGRESADO NINGUN RENGLON VALIDO EN LA GRILLA";
            try
            {
                for (int i = 0; i < _oEntCollection.Count; i++)
                {
                    if (!String.IsNullOrEmpty(_oEntCollection[i].Name))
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
                pgbBegin(10);
                BrlWPF.brRegsAccessFilters oBiz = new BrlWPF.brRegsAccessFilters();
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

        #region  dtgParent_DataGridCustomRowDelete
        private void dtgParent_DataGridCustomRowDelete(object sender, RoutedEventArgs e)
        {
            _oEntCollection.RemoveAt(dtgParent.SelectedIndex);
            dtgParent.IsCustomDeleteRow = true;
        }
        #endregion
    }
}
