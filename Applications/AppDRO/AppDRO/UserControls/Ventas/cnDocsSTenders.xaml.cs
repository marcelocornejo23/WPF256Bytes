using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsSTenders : Wpf256.cnDocs
    {
        private bool UtiPrice = false;
        private bool UniPrice = false;
        public cnDocsSTenders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocTender def = new EdlDRO.Ventas.cmDocTender();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocTender();
            //_oBrl = new BrlDRO.Ventas.brDocsOrders();
            InitializeComponent();
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            dtgViewP.ItemsSource = obj.Detail;
            dtgViewD.ItemsSource = obj.Detail;
            dtgViewL.ItemsSource = obj.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocTender def = new EdlDRO.Ventas.cmDocTender();
                Wpf256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.Priority = 3;
                def.DecPrice = 3;
                def.UniPrice = true;
                def.UtiPrice = true;
                def.EnabledPUtil = true;
                def.CreDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        public override void SetParameters()
        {
            SetdViewP();
            SetdViewD();
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oCustomer.Name != null)
                {
                    obj.CustomerID = oCustomer.CustomerID;
                    obj.CustPayID = oCustomer.CustomerID;
                    //obj.Discount1 = oCustomer.Discount1;
                    //obj.Discount2 = oCustomer.Discount2;
                    //obj.DiscFinc = oCustomer.DiscFinc;

                    obj.PayTypeID = oCustomer.PayTypeID;
                    obj.DaysExp = oCustomer.DaysExp;
                }
                else
                {
                    obj.InvTypeID = 0;
                    obj.FacTypeID = 0;
                    obj.PayTypeID = 0;
                }
                FacTipoID.UpdList(obj.CustomerID, true, true);
            }
            else
            {
                FacTipoID.UpdList(obj.CustomerID, true, false);
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            // REVISAR //
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
                if (FacTipoID.oEntity.AccAcrID != null)
                {
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    //PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    obj.DecPrice = obj.FacTypeID == 0 ? (int)3 : FacTipoID.oEntity.DecPrice;
                    //obj.DruPrice = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.DruPrice;
                    obj.UniPrice = obj.FacTypeID == 0 ? true : FacTipoID.oEntity.UniPrice;
                    //obj.UtiPrice = obj.FacTypeID == 0 ? true : FacTipoID.oEntity.UtiPrice;
                    //obj.EnabledPBase = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPBase;
                    //obj.EnabledDisc1 = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc1;
                    //obj.EnabledDisc2 = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc2;
                    //obj.EnabledPrice = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPrice;
                    //obj.EnabledPCost = obj.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPCost;
                    //obj.EnabledPUtil = obj.FacTypeID == 0 ? true : FacTipoID.oEntity.EnabledPUtil;
                    obj.Detail.Update(x => x.DecPrice = obj.DecPrice);
                    SetdViewP();
                    SetdViewD();
                }
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            if (obj.DocID != 0)
            {
                //BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
                //try
                //{
                //    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                //}
                //catch (Exception exCmd)
                //{
                //    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                //}
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgViewL_DataGridCellValue
        private void dtgViewL_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dtgViewL.Items[dtgViewL.SelectedIndex];
            obj.ProductID = 0;
        }
        #endregion

        #region dtgViewL_DataGridColumEdit
        private void dtgViewL_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewL, dtgViewL.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewL, row, 2);
            cell.IsTabStop = dtgViewL.cboAlternativeSearch ? false : true;
        }
        #endregion

        #region dtgViewD_DataGridColumEdit
        private void dtgViewD_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgProdInfDetail obj;
            Edl256.edComboBox cbo = dtgViewD.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.dgProdInfDetail() { ProductID = (int)cbo.IdInt };
            else
                obj = (EdlDRO.dgProdInfDetail)dtgViewD.Items[dtgViewD.SelectedIndex];
            SetDViewDColumnEdit(obj);
        }

        private void SetDViewDColumnEdit(EdlDRO.dgProdInfDetail obj)
        {
            dtgViewD.Columns[1].IsReadOnly = false;
            dtgViewD.Columns[2].IsReadOnly = false;
            dtgViewD.Columns[4].IsReadOnly = false;
            dtgViewD.Columns[2].IsReadOnly = dtgViewD.cboAlternativeSearch & obj.ProductID != 0 ? true : false;
            dtgViewD.Columns[5].IsReadOnly = dtgViewD.cboAlternativeSearch & obj.ProductID != 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewD, dtgViewD.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 2);
            cell.IsTabStop = dtgViewD.cboAlternativeSearch & obj.ProductID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 5);
            cell.IsTabStop = dtgViewD.cboAlternativeSearch & obj.ProductID != 0 ? false : true;
        }
        #endregion

        #region AddRowVal
        private void dtgViewL_DataGridAddRowVal(object sender, RoutedEventArgs e)
        {
            AddRowVal(dtgViewL);
        }
        private void dtgViewP_DataGridAddRowVal(object sender, RoutedEventArgs e)
        {
            AddRowVal(dtgViewP);
        }
        private void dtgViewD_DataGridAddRowVal(object sender, RoutedEventArgs e)
        {
            AddRowVal(dtgViewD);
        }
        private void AddRowVal(Wpf256.CustomControls.bcDataGrid dtg)
        {
            if (!dtg.AddValidationRules)
            {
                dtg.RowValidationRules.Add(new dgDrugDosagePowerRowValidationRule());
            }
            else
            {
                var rv = (dgDrugDosagePowerRowValidationRule)dtg.RowValidationRules[dtg.RowValidationRules.Count - 1];
                rv.Collection = dtg.ItemsSource.Cast<EdlDRO.Ventas.dgTenderDetail>().ToList();
            }
        }
        #endregion

        #region RvcEntity
        private void LEntityID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            RvcEntity(dtgViewL);
        }
        private void PEntityID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            RvcEntity(dtgViewP);
        }
        private void DEntityID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            RvcEntity(dtgViewD);
        }
        private void RvcEntity(Wpf256.CustomControls.bcDataGrid dtg)
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            objDoc.Detail[dtg.SelectedIndex].DecPrice = objDoc.DecPrice;
        }
        #endregion

        #region SetdViewP
        public void SetdViewP()
        {
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            dtgViewP.SetDecimals(obj.DecPrice);
            if (obj.UtiPrice != UtiPrice || obj.UniPrice != UniPrice)
            {
                //UtiPrice = obj.UtiPrice;
                //UniPrice = obj.UniPrice;
                foreach (DataGridColumn column in dtgViewP.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRESENTACION":
                            column.Width = obj.UtiPrice ? 225 : 200;
                            break;
                        case "DROGA":
                            column.Width = obj.UtiPrice ? 220 : 200;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !obj.UtiPrice & !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.PUBLICO":
                            column.Visibility = !obj.UtiPrice & obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = obj.UtiPrice ? Visibility.Collapsed : Visibility.Visible;
                            break;
                        case "COSTO BASE":
                            column.Visibility = obj.UtiPrice & !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO.BASE":
                            column.Visibility = obj.UtiPrice & obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = obj.UtiPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO FINAL":
                            column.Visibility = !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.FINAL":
                            column.Visibility = obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                    }
                }
            }

            bool disc1 = true;
            foreach (DataGridColumn column in dtgViewP.Columns)
            {
                switch (column.Header.ToString())
                {
                    case "PRECIO PUBLICO":
                    case "PRECIO.PUBLICO":
                        column.IsReadOnly = !obj.EnabledPBase;
                        break;
                    case "DCTO":
                        if (disc1)
                            column.IsReadOnly = !obj.EnabledDisc1;
                        else
                            column.IsReadOnly = !obj.EnabledDisc2;
                        disc1 = false;
                        break;
                    case "COSTO BASE":
                    case "COSTO.BASE":
                        column.IsReadOnly = !obj.EnabledPCost;
                        break;
                    case "UTIL":
                        column.IsReadOnly = !obj.EnabledPUtil;
                        break;
                    case "PRECIO FINAL":
                    case "PRECIO.FINAL":
                        column.IsReadOnly = !obj.EnabledPrice;
                        break;
                    case "CANTIDAD":
                        column.IsReadOnly = !obj.UniPrice;
                        break;
                }
            }
            dtgViewP.GetFirstColumnEditable();
        }
        #endregion

        #region SetdViewD
        public void SetdViewD()
        {
            EdlDRO.Ventas.cmDocTender obj = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            dtgViewD.SetDecimals(obj.DecPrice);
            if (obj.UtiPrice != UtiPrice || obj.UniPrice != UniPrice)
            {
                UtiPrice = obj.UtiPrice;
                UniPrice = obj.UniPrice;
                foreach (DataGridColumn column in dtgViewD.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRODUCTO":
                            column.Width = obj.UtiPrice ? 250 : 225;
                            break;
                        case "DROGA":
                            column.Width = obj.UtiPrice ? 240 : 220;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !obj.UtiPrice & !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.PUBLICO":
                            column.Visibility = !obj.UtiPrice & obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = obj.UtiPrice ? Visibility.Collapsed : Visibility.Visible;
                            break;
                        case "COSTO BASE":
                            column.Visibility = obj.UtiPrice & !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO.BASE":
                            column.Visibility = obj.UtiPrice & obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = obj.UtiPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO FINAL":
                            column.Visibility = !obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.FINAL":
                            column.Visibility = obj.UniPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                    }
                }
            }

            bool disc1 = true;
            foreach (DataGridColumn column in dtgViewD.Columns)
            {
                obj.DruPrice = true;
                switch (column.Header.ToString())
                {
                    case "PRODUCTO":
                        column.IsReadOnly = !obj.DruPrice;
                        break;
                    case "PRECIO PUBLICO":
                    case "PRECIO.PUBLICO":
                        column.IsReadOnly = obj.DruPrice ? !obj.EnabledPBase : true;
                        break;
                    case "DCTO":
                        if (disc1)
                            column.IsReadOnly = obj.DruPrice ? !obj.EnabledDisc1 : true;
                        else
                            column.IsReadOnly = obj.DruPrice ? !obj.EnabledDisc2 : true;
                        disc1 = false;
                        break;
                    case "COSTO BASE":
                    case "COSTO.BASE":
                        column.IsReadOnly = obj.DruPrice ? !obj.EnabledPCost : true;
                        break;
                    case "UTIL":
                        column.IsReadOnly = obj.DruPrice ? !obj.EnabledPUtil : true;
                        break;
                    case "PRECIO FINAL":
                    case "PRECIO.FINAL":
                        column.IsReadOnly = obj.DruPrice ? !obj.EnabledPrice : true;
                        break;
                    case "CANTIDAD":
                        column.IsReadOnly = !obj.UniPrice;
                        break;
                }
            }
            dtgViewD.GetFirstColumnEditable();
        }
        #endregion

        #region SetRowNum
        private void dtgViewL_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetRowNum(dtgViewL);
            }
        }
        private void dtgViewP_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetRowNum(dtgViewP);
            }
        }
        private void dtgViewD_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetRowNum(dtgViewL);
            }
        }
        private void SetRowNum(Wpf256.CustomControls.bcDataGrid dtg)
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            int rownum = 0;
            for (int i = 0; i < objDoc.Detail.Count; i++)
            {
                EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)objDoc.Detail[i];
                if (i == dtg.SelectedIndex & obj.RowNum == 0)
                {
                    obj.RowNum = rownum + 1;
                    break;
                }
                else
                {
                    rownum = obj.RowNum;
                }
            }
        }
        #endregion

        #region SetQtyTen
        private void PQtyOrd_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetQtyTen(dtgViewP, 7, 17);
            }
        }
        private void ProdDrgID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetQtyTen(dtgViewD, 4, 18);
            }
        }
        private void SetQtyTen(Wpf256.CustomControls.bcDataGrid dtg, int colQtyOrd, int colQtyTen)
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtg, dtg.SelectedIndex);
            if (!objDoc.UniPrice || Edl256.Helper.IsDivisble(obj.QtyOrd, obj.Units))
            {
                obj.QtyTen = obj.QtyOrd;
                dtg.Columns[colQtyTen].IsReadOnly = true;
            }
            else
            {
                dtg.Columns[colQtyTen].IsReadOnly = false;
            }
            dtg.GetFirstColumnEditable();
        }
        #endregion

        #region CalQtyTen
        private void PQtyTen_RaisePreviewKeyDown(object sender, RoutedEventArgs e)
        {
            CalQtyTen(dtgViewP, sender);
        }
        private void DQtyTen_RaisePreviewKeyDown(object sender, RoutedEventArgs e)
        {
            CalQtyTen(dtgViewD, sender);
        }

        private void CalQtyTen(Wpf256.CustomControls.bcDataGrid dtg, object sender)
        {
            Wpf256.CustomControls.dgTextBox txt = (Wpf256.CustomControls.dgTextBox)sender;
            if (txt != null)
            {
                if (txt.LastKey == Key.Add || txt.LastKey == Key.Subtract)
                {
                    EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                    obj.QtyTen = Edl256.Helper.CalculateApproximate(obj.QtyOrd, obj.Units, txt.LastKey == Key.Add ? true : false);
                }
            }
        }
        #endregion

        #region RowDelete
        private void dtgViewL_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            RowDelete(dtgViewL);
        }
        private void dtgViewP_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            RowDelete(dtgViewP);
        }
        private void dtgViewD_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            RowDelete(dtgViewD);
        }
        private void RowDelete(Wpf256.CustomControls.bcDataGrid dtg)
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            objDoc.Detail.RemoveAt(dtg.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region SetAltern
        private void dtgViewP_DataGridPKeyEnter(object sender, RoutedEventArgs e)
        {
            dtgViewP.ExecGetPostList = SetAlternative(dtgViewP);
        }
        private void dtgViewD_DataGridPKeyEnter(object sender, RoutedEventArgs e)
        {
            if (SetAlternative(dtgViewD))
            {
                dtgViewD.Columns[1].IsReadOnly = true;
                dtgViewD.Columns[2].IsReadOnly = true;
                dtgViewD.Columns[4].IsReadOnly = true;
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewD, dtgViewD.SelectedIndex);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 1);
                cell.IsTabStop = false;
                cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 2);
                cell.IsTabStop = false;
                cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 4);
                cell.IsTabStop = false;
            }
        }

        private bool SetAlternative(Wpf256.CustomControls.bcDataGrid dtg)
        {
            bool RetVal = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (dtg.CurrentColumn.DisplayIndex == 0)
                {
                    dtg.cboExcludeItems.Clear();
                    EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
                    try
                    {
                        EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                        if (obj.RowNum != 0)
                        {
                            for (int i = 0; i < objDoc.Detail.Count; i++)
                            {
                                if (objDoc.Detail[i].RowNum == obj.RowNum & i != dtg.SelectedIndex)
                                {
                                    dtg.cboExcludeItems.Add(new Edl256.edComboBox { IdInt = objDoc.Detail[i].ProductID });
                                    if (!RetVal)
                                    {
                                        RetVal = true;
                                        obj.DrugID = objDoc.Detail[i].DrugID;
                                        obj.DrugName = objDoc.Detail[i].DrugName;
                                        obj.PDrugID = objDoc.Detail[i].PDrugID;
                                        obj.Power = objDoc.Detail[i].Power;
                                        obj.DosageID = objDoc.Detail[i].DosageID;
                                        obj.DosageName = objDoc.Detail[i].DosageName;
                                        obj.MUnitID = objDoc.Detail[i].MUnitID;
                                        obj.MUnitName = objDoc.Detail[i].MUnitName;
                                        obj.QtyOrd = objDoc.Detail[i].QtyOrd;
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
        }
    }


    #region dgDrugDosagePoweRowValidationRule
    public class dgDrugDosagePowerRowValidationRule : ValidationRule
    {
        public dgDrugDosagePowerRowValidationRule(string ErrorMsg = null)
        {
            ValidationStep = ValidationStep.CommittedValue;
            ErrMsg = "ESTE RENGLON CONTIENE DROGAS Y FORMAS FARMACEUTICAS QUE NO PUEDEN SER ALTERNATIVAS DEL RENGLON ORIGINAL" +
                (string.IsNullOrEmpty(ErrorMsg) ? "" : Environment.NewLine + ErrorMsg);
        }

        public List<EdlDRO.Ventas.dgTenderDetail> Collection;
        private string ErrMsg;
        public override ValidationResult Validate(object value,
                    System.Globalization.CultureInfo cultureInfo)
        {
            if (value != null & Collection != null)
            {
                EdlDRO.Ventas.dgTenderDetail curValue = new EdlDRO.Ventas.dgTenderDetail();
                BindingGroup group = (BindingGroup)value;
                foreach (var item in group.Items)
                {
                    IDataErrorInfo info = item as IDataErrorInfo;
                    curValue = (EdlDRO.Ventas.dgTenderDetail)info;
                    break;
                }

                //PRUEBA
                //foreach (EdlDRO.Ventas.dgTenderDetail obj in Collection)
                //{
                //    if (curValue.ProductID==3927)
                //    {
                //        curValue.RowInvalid = true;
                //        return new ValidationResult(false, ErrMsg);
                //    }
                //}


                //if (curValue.UniqueID != "")
                //{
                //    foreach (Edl256.dgRow obj in Collection)
                //    {
                //        if (curValue.GetHashCode() != obj.GetHashCode() && obj.UniqueID == curValue.UniqueID)
                //        {
                //            curValue.RowInvalid = true;
                //            return new ValidationResult(false, ErrMsg);
                //        }
                //    }
                //}
            }
            return new ValidationResult(true, null);
        }
    }
    #endregion
}

