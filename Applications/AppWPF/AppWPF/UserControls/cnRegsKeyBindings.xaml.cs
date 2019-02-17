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

namespace AppWPF
{
    public partial class cnRegsKeyBindings : Wpf256.cnRegs
    {
        public Edl256.FullObservableCollection<EdlWPF.dgKeyBinding> _oEntCollection = new Edl256.FullObservableCollection<EdlWPF.dgKeyBinding>();

        public cnRegsKeyBindings()
        {
            _oEntContext = new EdlWPF.cmMenuUser();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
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
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                _oEntCollection.Clear();
                UserGroupID.IsEnabled = true;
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
        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int UserGroupNameID = Wpf256.InpcHelper.GetValuePropertyInt(_oEntContext, "UserGroupID");
                int UserNameID = Wpf256.InpcHelper.GetValuePropertyInt(_oEntContext, "UserID");
                BrlWPF.brRegsKeyBindings oBiz = new BrlWPF.brRegsKeyBindings();
                oBiz.GetData(_oEntCollection, UserGroupNameID, UserNameID, Wpf256.bcApplication._UserLog);
                UserGroupID.IsEnabled = false;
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
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                BrlWPF.brRegsKeyBindings oBiz = new BrlWPF.brRegsKeyBindings();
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
            int UserGroupNameID = Wpf256.InpcHelper.GetValuePropertyInt(_oEntContext, "UserGroupID");
            int UserNameID = Wpf256.InpcHelper.GetValuePropertyInt(_oEntContext, "UserID");
            for (int i = 0; i < _oEntCollection.Count; i++)
            {
                _oEntCollection[i].UserGroupID = UserGroupNameID;
                _oEntCollection[i].UserID = UserNameID;
            }
        }
        #endregion
    }
}
