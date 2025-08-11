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

namespace Wpf256
{
    public partial class cnRegsKeyBindings : Wpf256.cnRegs
    {
        public Edl256.FullObservableCollection<Edl256.dgKeyBinding> _oEntCollection = new Edl256.FullObservableCollection<Edl256.dgKeyBinding>();

        public cnRegsKeyBindings()
        {
            _oEntContext = new Edl256.cmMenuUser();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
            dtgParent.ItemsSource = _oEntCollection;
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            Init();
            Search();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                Edl256.cmMenuUser obj = (Edl256.cmMenuUser)_oEntContext;
                obj.UserID = Wpf256.bcApplication._oUserLog.UserID;
                _oEntCollection.Clear();
                btnBegin.IsEnabled = true;
                UserID.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnBegin
        private void Search()
        {
            try
            {
                Edl256.cmMenuUser obj = (Edl256.cmMenuUser)_oEntContext;
                Brl256.brRegsKeyBindings oBiz = new Brl256.brRegsKeyBindings();
                oBiz.GetData(_oEntCollection, obj.UserID, Wpf256.bcApplication._UserLog);
                btnBegin.IsEnabled = false;
                UserID.IsEnabled = false;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                dtgParent.IsEnabled = true;
                dtgParent.SelectedIndex = 0;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
        }

        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            Search();
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                Brl256.brRegsKeyBindings oBiz = new Brl256.brRegsKeyBindings();
                int Flag = oBiz.UpdData(_oEntCollection, Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                Brl256.brMenu oBrl = new Brl256.brMenu();
                Wpf256.bcApplication._oKeyBindings.Clear();
                List<Edl256.enKeyBinding> oKeyBindings = oBrl.GetKeyBindings(Wpf256.bcApplication._UserLog);
                Wpf256.bcApplication._oKeyBindings.AddRange(oKeyBindings.Where(x => x.WriteText != "").ToList());
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            Edl256.cmMenuUser obj = (Edl256.cmMenuUser)_oEntContext;
            for (int i = 0; i < _oEntCollection.Count; i++)
            {
                _oEntCollection[i].UserID = obj.UserID;
            }
        }
        #endregion
    }
}
