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

namespace AppWPF
{
    public partial class cnRegsMenu : Wpf256.cnRegs
    {
        // COLECTIONVIEW NO PERMITE AGREGAR REGISTRO, DA ERROR POR ESO NO AGRUPO POR PADNAME COMO EN PERMISOS
        // EN SOURCECONTROL 17/08/19 ESTABA APLICADO COLLECTIONVIEW

        EdlWPF.rgMenu objReg;
        public cnRegsMenu()
        {
            _oEntContext = new EdlWPF.rgMenu();
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlWPF.rgMenu)_oEntContext;
            dtgParent.ItemsSource = objReg.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                PadID.IsEnabled = true;
                dtgParent.CanUserAddRows = false;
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
                dtgParent.CanUserAddRows = true;
                dtgParent.IsReadOnlyChanged();
                PadID.IsEnabled = false;
                objReg.ResetList();
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                oBiz.GetData(objReg.Detail, objReg.PadID, Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                if (objReg.Detail.Count > 0)
                {
                    dtgParent.SelectedIndex = 0;
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 1);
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
                pgbBegin(10);
                if (!objReg.Detail[objReg.Detail.Count - 1].IsValid)
                    objReg.Detail.RemoveAt(objReg.Detail.Count - 1);
                pgbUpdate(5);
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                int Flag = oBiz.UpdData(objReg.Detail, Wpf256.bcApplication._UserLog);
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
            foreach (var item in objReg.Detail)
            {
                item.OrdNum = item.OrdNum == 0 ? 999 : item.OrdNum;
            }
            int PadID = 0;
            string SubMenu = "";
            int OrdNum = 0;
            foreach (var item in objReg.Detail.OrderBy(x => x.PadOrdNum).ThenBy(x => x.SubMenu).ThenBy(x => x.OrdNum))
            {
                if (item.PadID != PadID || item.SubMenu != SubMenu) OrdNum = 0;
                OrdNum++;
                item.OrdNum = OrdNum;
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
