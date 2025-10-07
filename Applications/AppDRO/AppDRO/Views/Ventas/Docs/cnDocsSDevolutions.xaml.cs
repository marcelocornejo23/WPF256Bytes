using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
    public partial class cnDocsSDevolutions : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocDevolution objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private bool SelItem;
        private string _revlet = "R";
        private int _revpto = 0;
        private string _favlet = "C";
        private int _favpto = 0;
        public cnDocsSDevolutions()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevolution ndf = new EdlDRO.Ventas.cmDocDevolution();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.DevLet = "R";
            ndf.DevPto = 2;
            ndf.DevDoc = "RV";
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocDevolution def = new EdlDRO.Ventas.cmDocDevolution();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DevLet = "R";
            def.DevPto = 2;
            def.DevDoc = "RV";
            _oEntContext = new EdlDRO.Ventas.cmDocDevolution();
            _oBrl = new BrlDRO.Ventas.brDocsDevolutions();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevolution)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
        }

        #region InitCtrls
        public override void InitCtrls()
        {
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert ? true : false;
        }
        #endregion

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DV");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            _revlet = par.RevLet;
            _revpto = par.RevPto;
            _favlet = par.FavLet;
            _favpto = par.FavPto;
            objDoc.DevLet = _revlet;
            objDoc.DevPto = _revpto;
        }
        #endregion

        #region SetSearch   /*por defecto busca pendiente*/
        public override void SetSearch()
        {
            objDoc.StdID = " ";
        }
        #endregion

        #region SetQuery    /*si la busqueda tiene id resetea el estado*/
        public override void SetQuery()
        {
            objDoc.DevLet = objDoc.DocID != 0 || objDoc.DevNum == 0 ? "" : objDoc.DevLet;
            objDoc.DevPto = objDoc.DocID != 0 || objDoc.DevNum == 0 ? 0 : objDoc.DevPto;
            objDoc.StdID = objDoc.DocID != 0 ||
                objDoc.CreDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.DevNum != 0 ? objDoc.StdID = "" : objDoc.StdID;
            objDoc.DevDoc = "";
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlDRO.Ventas.brDocsDevolutions oBrl = new BrlDRO.Ventas.brDocsDevolutions();
            try
            {
                int ItemCount = oBrl.GetDevolutionsDoc(objDoc, _oEntCollection, Wpf256.bcApplication._UserLog);
                if (ItemCount == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA DEVOLUCION PENDIENTE DE CONTROL");
                }
                else
                {
                    foreach (AppERP.ccCboDocCustomers ctrl in Wpf256.ControlsHelper.FindLogicalChildren<AppERP.ccCboDocCustomers>(EntityID))
                    {
                        ctrl.UpdList(objDoc.CustomerID);
                    }
                    AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
                    EntityID.IsEnabled = false;
                    AgentID.IsEnabled = false;
                    StockID.IsEnabled = false;
                    DevLet.IsEnabled = false;
                    DevDoc.IsEnabled = false;
                    DevFCE.IsEnabled = false;
                    DevPto.IsEnabled = false;
                    DevNum.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    if (ItemCount > 1)
                    {
                        _oEntCollection = Wpf256.InpcHelper.SortObj(_oEntCollection, "DevLet,DevPto Desc,DevNum Desc");
                        QueryShow(ItemCount);
                    }
                    else
                    {
                        Edl256.InpcHelper.CopyObject(_oEntCollection[0], _oEntContext);
                        ItemDetailShow();
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region DevDoc_HandlerValueChanged
        private void DevDoc_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.DevLet = objDoc.DevDoc == "AN" ? "X" : objDoc.DevDoc == "RV" ? _revlet : _favlet;
            objDoc.DevPto = objDoc.DevDoc == "AN" ? 0 : objDoc.DevDoc == "RV" ? _revpto : _favpto;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                BrlDRO.Ventas.brDocsDevolutions oBrl = new BrlDRO.Ventas.brDocsDevolutions();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
            else
            {
                if (objDoc.IngID != 0 & objDoc.OrdID != 0)
                {
                    BrlDRO.Ventas.brDocsDevolutions oBrl = new BrlDRO.Ventas.brDocsDevolutions();
                    try
                    {
                        oBrl.GetDetailDoc(objDoc.Detail, objDoc.IngID, objDoc.OrdID, Wpf256.bcApplication._UserLog);
                    }
                    catch (Exception exCmd)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    }
                }
            }
        }
        #endregion

        #region dtgDetail_Click
        private bool IsDetailClick = false;
        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_Click(true, e);
        }
        private void dtgDetail_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_Click(false, e);
        }
        private void dtgDetail_Click(bool IsLeftClick, MouseButtonEventArgs e)
        {
            IsDetailClick = true;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridCell)
            {
                DataGridCell cell = dep as DataGridCell;
                int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                switch (cell.Column.Header.ToString())
                {
                    case "CAN.REV":
                        objDoc.Detail[IndexRow].QtyRev = IsLeftClick ? 0 : objDoc.Detail[IndexRow].QtyIng;
                        break;
                    case "CAN.DES":
                        objDoc.Detail[IndexRow].QtyDes = IsLeftClick ? 0 : objDoc.Detail[IndexRow].QtyIng;
                        break;
                    case "CAN.REC":
                        objDoc.Detail[IndexRow].QtyRdv = IsLeftClick ? 0 : objDoc.Detail[IndexRow].QtyIng;
                        break;
                }
                objDoc.TotalList();
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                try
                {
                    Edl256.enDocParams oPar = (Edl256.enDocParams)_oParameters;
                    if (FormAction == Wpf256.Forms.Action.Insert)
                    {
                        _AddRetVal = _oBrl.AddData(_oEntContext, bcApplication._UserLog);
                        if (_AddRetVal != null)
                        {
                            AfterAddItem();
                        }
                        if (oPar != null && _IsCnDocs && oPar.PrintAfterInsert)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = _oBrl.UpdData(_oEntContext, bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                        if (oPar != null && _IsCnDocs && oPar.PrintAfterUpdate)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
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
        public override void Debug()
        {
        }
    }
}

