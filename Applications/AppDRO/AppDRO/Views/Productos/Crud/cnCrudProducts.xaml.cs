
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;

namespace AppDRO
{
    public partial class cnCrudProducts : Wpf256.cnCRUD
    {
        public EdlDRO.cmCrudProduct objFra;
        private EdlDRO.cmCrudProduct objDat;
        private bool Tab0Refresh = false;
        private bool Tab2Refresh = false;
        public int dtgStockDetail = -1;
        public cnCrudProducts()
        {
            EdlDRO.cmCrudProduct def = new EdlDRO.cmCrudProduct();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EdlDRO.cmCrudProduct ndf = new EdlDRO.cmCrudProduct();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.Active = true;
            ndf.UnitItem = 1;
            ndf.ExpMinMonth = 12;
            ndf.Units = 1;
            _oNewContext = ndf;
            _oEntContext = new EdlDRO.cmCrudProduct();
            _oBrl = new BrlDRO.brCrudProducts();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudProduct)_oEntContext;
            Loaded += OnLoaded;
        }

        #region SetQuery    /*si la busqueda tiene id active null/
        public override void SetQuery()
        {
            objDat.Active = objDat.ProductID != 0 ? null : objDat.Active;
        }
        #endregion

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                oBrl.GetProductStockDetail(objDat.StockDetail, Wpf256.bcApplication._UserLog);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region TabFocus
        public override void TabFocus()
        {
            foreach (Wpf256.CustomControls.ccButton btn in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccButton>(this))
            {
                if (btn.Name == "btnUpdPrice")
                {
                    btn.IsEnabled = objDat.AlfaBetaID != 0 ? true : false;
                }
            }
            if (FormAction != Wpf256.Forms.Action.Search)
                ItemDetailShow();
        }
        #endregion

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
            Tab2Refresh = false;
        }
        public override void ItemDetailShow()
        {
            if (objDat.ProductID != 0)
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                try
                {
                    switch (TabName)
                    {
                        case "":
                        case "Tab0":
                            if (!Tab0Refresh)
                            {
                                Tab0Refresh = true;
                                oBrl.GetProductStock(objDat.Stock, objDat.ProductID, Wpf256.bcApplication._UserLog);
                            }
                            break;
                        case "Tab2":
                            if (!Tab2Refresh)
                            {
                                Tab2Refresh = true;
                                oBrl.GetProductCosts(objDat.Costs, objDat.ProductID, Wpf256.bcApplication._UserLog);
                            }
                            break;
                    }
                    oBrl.GetProductPClip(objDat.PClip, objDat.ProductID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                        oBrl.GetProductPClip(objDat.PClip, objDat.ProductID, Wpf256.bcApplication._UserLog);
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        #region SpecProcess
        public override void SpecProcess()
        {
            if (objDat.SNTInf != null && (bool)objDat.SNTInf)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE PUEDEN FRACCIONAR LOS PRODUCTOS QUE SE INFORMAN AL SNT");
            }
            else
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiForm)
                                {
                                    if (mdiChild.FormID == this.FormID)
                                    {
                                        foreach (FrameworkElement chw in ControlsHelper.FindVisualChildren<FrameworkElement>(mdiChild))
                                        {
                                            if (chw is bcChildWindow)
                                            {
                                                var tbf = (UserControl)chw.FindName("ucToolBar");
                                                if (tbf != null)
                                                {
                                                    var tbb = (ucToolBar)tbf.FindName("tbBase");
                                                    if (tbb != null)
                                                    {
                                                        objFra = new EdlDRO.cmCrudProduct();
                                                        Edl256.InpcHelper.CopyObject(objDat, objFra);
                                                        tbb.btnClick("tbDuplicate", "DESEA FRACCIONAR ESTE PRODUCTO");
                                                        if (FormAction == Wpf256.Forms.Action.Insert)
                                                        {
                                                            objDat.ProdFraID = objFra.ProductID;
                                                            objDat.ProdFraName = objFra.ProdDesc;
                                                            objDat.HTypeID = 4;
                                                            objDat.Serialized = true;
                                                        }
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

