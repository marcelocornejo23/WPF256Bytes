using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppWPF
{
    public partial class cnRegsAssemblyMenu : Wpf256.cnRegs
    {
        public Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu> _oEntCollection = new Edl256.FullObservableCollection<EdlWPF.dgAssemblyMenu>();
        public cnRegsAssemblyMenu()
        {
            Loaded += OnLoaded;
            InitializeComponent();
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
                _oEntCollection.Clear();
                BrlWPF.brRegsAssemblyMenu oBiz = new BrlWPF.brRegsAssemblyMenu();
                oBiz.GetData(_oEntCollection, Wpf256.bcApplication._UserLog);
                dtgParent.ItemsSource = _oEntCollection;
                dtgParent._Action = Wpf256.Forms.Action.Insert;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                dtgParent.SelectedIndex = 0;
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 1);
                if (FirstCell != null) FirstCell.Focus();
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
                    if (_oEntCollection[i].Name.Length!=0)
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
                if (_oEntCollection[_oEntCollection.Count - 1].Name.Length == 0)
                    _oEntCollection.RemoveAt(_oEntCollection.Count - 1);
                pgbUpdate(5);
                BrlWPF.brRegsAssemblyMenu oBiz = new BrlWPF.brRegsAssemblyMenu();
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

        #region dtgParent_DataGridCustomRowDelete
        private void dtgParent_DataGridCustomRowDelete(object sender, RoutedEventArgs e)
        {
            _oEntCollection.RemoveAt(dtgParent.SelectedIndex);
            dtgParent.IsCustomDeleteRow = true;
        }
        #endregion
    }
}
