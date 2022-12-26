using System;
using System.Collections.Generic;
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
    public partial class cnDocsRReceivings : Wpf256.cnDocs
    {
        private int _rowheightmin = 20;
        private int _rowheightmax = 200;
        private bool IsDetailClick = false;
        private EdlDRO.Compras.cmDocReceivingRev objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private bool SelItem;
        public cnDocsRReceivings()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocReceivingRev ndf = new EdlDRO.Compras.cmDocReceivingRev();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.EventTypeID = 2;
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.Priority = 3;
            ndf.RemLet = "R";
            ndf.InvLet = bcApplication.IvaID == 1 ? "A" : "C";
            ndf.MinExpMonth = 3;
            ndf.MaxExpMonth = 12;
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocReceivingRev def = new EdlDRO.Compras.cmDocReceivingRev();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocReceivingRev();
            _oBrl = new BrlDRO.Compras.brDocsReceivingsRev();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocReceivingRev)_oEntContext;
            dtgPGroup.ItemsSource = objDoc.Detail;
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
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            SuppPayID.IsEnabled = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SuppPayID = oSupplier.SuppPayID == 0 ? oSupplier.SupplierID : oSupplier.SuppPayID;
                }
                else
                {
                    objDoc.SuppPayID = 0;
                }
                objDoc.InvLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                FacTipoID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                LaboratoryID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                AgentID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.FacTypeID = 0;
                objDoc.InvTypeID = 0;
                objDoc.LaboratoryID = 0;
                objDoc.AgentID = 0;
            }
            SuppPayID.UpdList(objDoc.SuppPayID, true, SelItem);
            bool SelFirstItem = true;   //fuerza que se elija el primer item
            //los q cargan ingresos seleccionana cualquier tipo de compra
            //lo deberia determinar la orden de compra
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem, SelFirstItem);
            LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (FacTipoID.oEntity.AccAcrID != null)
                {
                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                }
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
        }
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & objDoc.SupplierID != 0 ? objDoc.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlDRO.Compras.brDocsReceivingsRev oBrl = new BrlDRO.Compras.brDocsReceivingsRev();
            try
            {
                int ItemCount = oBrl.GetReceivingsRev(objDoc.IngID, _oEntCollection, Wpf256.bcApplication._UserLog);
                if (ItemCount == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA DEVOLUCION PENDIENTE DE CONTROL");
                }
                else
                {
                    foreach (AppERP.ccCboDocSuppliers ctrl in Wpf256.ControlsHelper.FindLogicalChildren<AppERP.ccCboDocSuppliers>(EntityID))
                    {
                        ctrl.UpdList(objDoc.SupplierID);
                    }
                    AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, true);
                    btnSearch.IsEnabled = false;
                    if (ItemCount > 1)
                    {
                        _oEntCollection = Wpf256.InpcHelper.SortObj(_oEntCollection, "IngID");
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

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                BrlDRO.Compras.brDocsReceivingsRev oBrl = new BrlDRO.Compras.brDocsReceivingsRev();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.SetPGroup();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
            else
            {
                if (objDoc.IngID != 0)
                {
                    BrlDRO.Compras.brDocsReceivingsRev oBrl = new BrlDRO.Compras.brDocsReceivingsRev();
                    try
                    {
                        oBrl.GetDetailDoc(objDoc.Detail, objDoc.IngID, Wpf256.bcApplication._UserLog);
                        objDoc.SetPGroup();
                    }
                    catch (Exception exCmd)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    }
                }
            }
        }
        #endregion

        #region dtgPGroup_RowDetailsVisibilityChanged   
        private void dtgPGroup_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcDataGrid>(e.DetailsElement))
            {
                dtg.IsReadOnly = dgp.IsReadOnly;
            }
            if (dtgPGroup.SelectedIndex != -1)
            {
                objDoc.Series.Clear();
                int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
                int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
                objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0).OrderBy(x => x.TraceGS1));
                foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                {
                    try
                    {
                        dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                        dtg.ItemsSource = objDoc.Series;
                        dtg.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
                        if (FormAction == Wpf256.Forms.Action.Insert)
                        {
                            dtg.Columns[0].Width = 242;
                            dtg.Columns[3].Width = 240;
                            dtg.Columns[8].Width = 0;
                            dtg.Columns[9].Width = 0;
                        }
                        else
                        {
                            dtg.Columns[0].Width = 189;
                            dtg.Columns[3].Width = 240;
                            dtg.Columns[8].Width = 50;
                            dtg.Columns[9].Width = 7;
                        }
                    }
                    catch { }
                }
            }
            var rows = Wpf256.DataGridHelper.GetDataGridRows(dtgPGroup);
            foreach (DataGridRow row in rows)
            {
                row.Height = _rowheightmin;
            }
            if (dtgPGroup.RowDetailVisible)
            {
                if (objDoc.Series.Count > 0)
                {
                    int rowheightser = (objDoc.Series.Count + (dtgPGroup.SelectedIndex == 0 ? 0 : 1)) * _rowheightmin;
                    int rowheightmax = (rowheightser < _rowheightmax ? rowheightser : _rowheightmax);
                    foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        try
                        {
                            dtg.HeadersVisibility = dtgPGroup.SelectedIndex == 0 ? DataGridHeadersVisibility.None : DataGridHeadersVisibility.All;
                            dtg.Height = rowheightmax;
                            dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                            dtg.ItemsSource = objDoc.Series;
                        }
                        catch { }
                    }
                    foreach (DataGridRow row in rows)
                    {
                        row.Height = dtgPGroup.SelectedIndex != row.GetIndex() ? _rowheightmin : rowheightmax;
                    }
                }
            }
        }
        #endregion

        #region dtgPGroup_Click
        private void dtgPGroup_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgGroup_Click(true, e);
        }
        private void dtgPGroup_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgGroup_Click(false, e);
        }
        private void dtgGroup_Click(bool IsLeftClick, MouseButtonEventArgs e)
        {
            if (!dtgPGroup.IsReadOnly)
            {
                if (IsDetailClick)
                {
                    IsDetailClick = false;
                }
                else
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
                        switch (columnHeader.Content.ToString())
                        {
                            case "CAN.ANL":
                                objDoc.PGroup.Update(x => x.QtyAnn = IsLeftClick ? 0 : x.QtyRem - x.QtyIng);
                                objDoc.Detail.Update(x => x.QtyAnn = IsLeftClick ? 0 : x.QtyRem - x.QtyIng);
                                break;
                            case "CAN.DEV":
                                objDoc.PGroup.Update(x => x.QtyDev = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.Detail.Update(x => x.QtyDev = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.PGroup.Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                objDoc.Detail.Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                objDoc.PGroup.Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                objDoc.Detail.Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                break;
                            case "CAN.DES":
                                objDoc.PGroup.Update(x => x.QtyDes = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.Detail.Update(x => x.QtyDes = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.PGroup.Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                objDoc.Detail.Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                objDoc.PGroup.Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                objDoc.Detail.Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                break;
                            case "CAN.STO":
                                objDoc.PGroup.Update(x => x.QtySto = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.Detail.Update(x => x.QtySto = IsLeftClick ? 0 : x.QtyRet);
                                objDoc.PGroup.Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                objDoc.Detail.Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                objDoc.PGroup.Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                objDoc.Detail.Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                break;
                        }
                    }
                    else
                    {
                        if (dep is DataGridCell)
                        {
                            DataGridCell cell = dep as DataGridCell;
                            if (cell != null)
                            {
                                int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                                int ProductID = objDoc.PGroup[IndexRow].ProductID;
                                int BatchID = objDoc.PGroup[IndexRow].BatchID;
                                switch (cell.Column.Header.ToString())
                                {
                                    case "CAN.ANL":
                                        objDoc.PGroup[IndexRow].QtyAnn = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyRem - objDoc.PGroup[IndexRow].QtyIng;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyAnn = IsLeftClick ? 0 : x.QtyRem - x.QtyIng);
                                        break;
                                    case "CAN.DEV":
                                        objDoc.PGroup[IndexRow].QtyDev = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyRet;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDev = IsLeftClick ? 0 : x.QtyRet);
                                        objDoc.PGroup[IndexRow].QtyDes = IsLeftClick ? objDoc.PGroup[IndexRow].QtyDes : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                        objDoc.PGroup[IndexRow].QtySto = IsLeftClick ? objDoc.PGroup[IndexRow].QtySto : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                        break;
                                    case "CAN.DES":
                                        objDoc.PGroup[IndexRow].QtyDes = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyRet;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDes = IsLeftClick ? 0 : x.QtyRet);
                                        objDoc.PGroup[IndexRow].QtyDev = IsLeftClick ? objDoc.PGroup[IndexRow].QtyDev : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                        objDoc.PGroup[IndexRow].QtySto = IsLeftClick ? objDoc.PGroup[IndexRow].QtySto : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                                        break;
                                    case "CAN.STO":
                                        objDoc.PGroup[IndexRow].QtySto = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyRet;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtySto = IsLeftClick ? 0 : x.QtyRet);
                                        objDoc.PGroup[IndexRow].QtyDes = IsLeftClick ? objDoc.PGroup[IndexRow].QtyDes : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                                        objDoc.PGroup[IndexRow].QtyDev = IsLeftClick ? objDoc.PGroup[IndexRow].QtyDev : 0;
                                        objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                                        break;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgDetail_Click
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
                if (cell != null && !dtgPGroup.IsReadOnly)
                {
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    int ProductID = objDoc.Series[IndexRow].ProductID;
                    int BatchID = objDoc.Series[IndexRow].BatchID;
                    int SerialID = objDoc.Series[IndexRow].SerialID;
                    switch (cell.Column.Header.ToString())
                    {
                        case "CAN.ANL":
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyAnn = IsLeftClick ? 0 : x.QtyRem - x.QtyIng);
                            break;
                        case "CAN.DEV":
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDev = IsLeftClick ? 0 : x.QtyRet);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                            break;
                        case "CAN.DES":
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDes = IsLeftClick ? 0 : x.QtyRet);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtySto = IsLeftClick ? x.QtySto : 0);
                            break;
                        case "CAN.STO":
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtySto = IsLeftClick ? 0 : x.QtyRet);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDes = IsLeftClick ? x.QtyDes : 0);
                            objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID == SerialID).Update(x => x.QtyDev = IsLeftClick ? x.QtyDev : 0);
                            break;
                    }
                    objDoc.PGroup.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).
                        Update(x => x.QtyAnn = objDoc.Detail.Where(y => y.ProductID == ProductID & y.BatchID == BatchID).Sum(y => y.QtyAnn));
                    objDoc.PGroup.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).
                        Update(x => x.QtyDev = objDoc.Detail.Where(y => y.ProductID == ProductID & y.BatchID == BatchID).Sum(y => y.QtyDev));
                    objDoc.PGroup.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).
                        Update(x => x.QtyDes = objDoc.Detail.Where(y => y.ProductID == ProductID & y.BatchID == BatchID).Sum(y => y.QtyDes));
                    objDoc.PGroup.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).
                        Update(x => x.QtySto = objDoc.Detail.Where(y => y.ProductID == ProductID & y.BatchID == BatchID).Sum(y => y.QtySto));
                }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            foreach (EdlDRO.Compras.dgReceivingRevDetail item in objDoc.Detail)
            {
                if (item.QtyRet > 0)
                {
                    if (item.QtySto + item.QtyDev + item.QtyDes + item.QtyAnn != item.QtyRet)
                    {
                        RetVal = "EXISTEN PRODUCTO CON UNIDADES RETENIDAS SIN DISTRIBUIR";
                        break;
                    }
                }
                else
                {
                    if (item.QtyRem > item.QtyIng + item.QtyAnn & item.Finalized == false)
                    {
                        RetVal = item.QtyIng > 0 ? "EXISTEN PRODUCTOS CON INGRESOS PARCIALES QUE NO HAN SIDO FINALIZADOS" : "EXISTEN PRODUCTOS SIN INGRESOS QUE NO HAN SIDO ANULADOS";
                        break;
                    }
                }
            }
            return RetVal;
        }
        #endregion

        #region ValidEdit
        public override string ValidEdit()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            switch (obj.StdID)
            {
                case "A":
                    RetVal = "El Comprobante se encuentra Anulado";
                    break;
                    //case "X":
                    //    RetVal = "El Comprobante no se encuentra Pendiente";
                    //    break;
            }
            return RetVal;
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
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                        if (oPar != null && _IsCnDocs && oPar.PrintAfterInsert)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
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


