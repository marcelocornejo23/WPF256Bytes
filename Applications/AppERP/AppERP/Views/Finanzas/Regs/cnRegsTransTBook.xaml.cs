using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace AppERP
{
    public partial class cnRegsTransTBook : Wpf256.cnRegs
    {
        public cnRegsTransTBook()
        {
            _oEntContext = new EdlERP.rgTransTBook();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgTransTBook obj = (EdlERP.rgTransTBook)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgDetail.FormAction = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                EdlERP.rgTransTBook obj = (EdlERP.rgTransTBook)_oEntContext;
                obj.DateEnd = DateTime.Now;
                BankID.IsEnabled = true;
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                btnBegin.IsEnabled = true;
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
                btnBegin.IsEnabled = false;
                BankID.IsEnabled = false;
                DateIni.IsEnabled = false;
                DateEnd.IsEnabled = false;
                EdlERP.rgTransTBook obj = (EdlERP.rgTransTBook)_oEntContext;
                obj.ResetList();
                BrlERP.brRegsTransT oBiz = new BrlERP.brRegsTransT();
                oBiz.GetData(obj.Detail, obj.BankID, obj.DateIni, obj.DateEnd,
                    Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                if (obj.Detail.Count > 0)
                {
                    dtgDetail.SelectedIndex = 0;
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgDetail, 0, 1);
                    if (FirstCell != null) FirstCell.Focus();
                }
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
                EdlERP.rgTransTBook obj = (EdlERP.rgTransTBook)_oEntContext;
                pgbBegin(10);
                BrlERP.brRegsTransT oBiz = new BrlERP.brRegsTransT();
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
