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

namespace AppDRO
{
    public partial class cnRegsAccountsManagers : Wpf256.cnRegs
    {
        public List<EdlDRO.dgAccountsManager> _oEntCollection = new List<EdlDRO.dgAccountsManager>();
        public cnRegsAccountsManagers()
        {
            Loaded += OnLoaded;
            InitializeComponent();
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                BrlDRO.brRegsAccountsManagers oBiz = new BrlDRO.brRegsAccountsManagers();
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

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "NO SE HA INGRESADO NINGUN RENGLON VALIDO EN LA GRILLA";
            try
            {
                for (int i = 0; i < _oEntCollection.Count; i++)
                {
                    if (_oEntCollection[i].UserID != 0)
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
                if (_oEntCollection[_oEntCollection.Count - 1].UserID == 0)
                    _oEntCollection.RemoveAt(_oEntCollection.Count - 1);
                pgbUpdate(5);
                BrlDRO.brRegsAccountsManagers oBiz = new BrlDRO.brRegsAccountsManagers();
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

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            _oEntCollection.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion
    }
}
