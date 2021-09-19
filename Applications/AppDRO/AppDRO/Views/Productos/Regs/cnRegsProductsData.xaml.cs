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

namespace AppDRO
{
    public partial class cnRegsProductsData : Wpf256.cnRegs
    {
        private bool Revision = false;

        EdlDRO.cmRegProductsData objReg;
        public cnRegsProductsData()
        {
            _oEntContext = new EdlDRO.cmRegProductsData();
            EdlDRO.cmRegProductsData def = new EdlDRO.cmRegProductsData();
            Edl256.InpcHelper.ResetProperties(def);
            def.Facturados = true;
            //def.Active = true;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegProductsData)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            dtgParent.IsReadOnly = false;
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
                    ucr.btnEnabled(false, false);
                }
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                PTypeID.IsEnabled = true;
                DosageID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                AMethID.IsEnabled = true;
                CTypeID.IsEnabled = true;
                STypeID.IsEnabled = true;
                TClassID.IsEnabled = true;
                CTempID.IsEnabled = true;
                Facturados.IsEnabled = true;
                Revisar.IsEnabled = true;
                Revisado.IsEnabled = true;
                Serialized.IsEnabled = true;
                Labelled.IsEnabled = true;
                Active.IsEnabled = true;
                SNTInf.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            pgbBegin(10);
            BrlDRO.brRegProductsData oBrl = new BrlDRO.brRegProductsData();
            try
            {
                pgbUpdate(5);
                oBrl.GetProductsDat(objReg, Wpf256.bcApplication._UserLog);
                if (objReg.Products.Count == 0)
                    Wpf256.CustomControls.TaskDialog.ShowWarning("NO EXISTEN PRODUCTOS");
                else
                {
                    LaboratoryID.IsEnabled = false;
                    DrugID.IsEnabled = false;
                    PTypeID.IsEnabled = false;
                    DosageID.IsEnabled = false;
                    HTypeID.IsEnabled = false;
                    AMethID.IsEnabled = false;
                    CTypeID.IsEnabled = false;
                    STypeID.IsEnabled = false;
                    TClassID.IsEnabled = false;
                    CTempID.IsEnabled = false;
                    Facturados.IsEnabled = false;
                    Revisar.IsEnabled = false;
                    Revisado.IsEnabled = false;
                    Serialized.IsEnabled = false;
                    Labelled.IsEnabled = false;
                    Active.IsEnabled = false;
                    SNTInf.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                    if (FirstCell != null) FirstCell.Focus();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            objReg.UpdTotal();
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 12)
                {
                    Revision = !Revision;
                    objReg.Products.Update(x => x.Revision = Revision);
                    objReg.UpdTotal();
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            RetVal = dtgParent.Validate();
            bool IsUpdate = false;
            if (String.IsNullOrEmpty(RetVal))
            {
                for (int i = 0; i < objReg.Products.Count; i++)
                {
                    if ((objReg.Products[i].ProductName != objReg.ProdBase[i].ProductName) ||
                        (objReg.Products[i].Detail != objReg.ProdBase[i].Detail) ||
                        (objReg.Products[i].UnitName != objReg.ProdBase[i].UnitName) ||
                        (objReg.Products[i].Units != objReg.ProdBase[i].Units) ||
                        (objReg.Products[i].LaboratoryID != objReg.ProdBase[i].LaboratoryID) ||
                        (objReg.Products[i].DrugID != objReg.ProdBase[i].DrugID))
                    {
                        IsUpdate = true;
                        break;
                    }
                }
                if (!IsUpdate)
                    RetVal = "NO SE HA ACTUALIZADO NINGUN PRODUCTO";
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
                pgbUpdate(5);
                BrlDRO.brRegProductsData oBrl = new BrlDRO.brRegProductsData();
                RetVal = oBrl.UpdProductsDat(objReg.Products, Wpf256.bcApplication._UserLog);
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
        }
    }
}
