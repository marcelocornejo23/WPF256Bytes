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
        private EdlDRO.Ventas.cmDocTender objDoc;
        private bool UtiPrice = false;
        private bool PriceUnit = false;
        public cnDocsSTenders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocTender ndf = new EdlDRO.Ventas.cmDocTender();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.DocDate = DateTime.Now;
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.DecPrice = 3;
            ndf.PriceUnit = true;
            ndf.UtiPrice = true;
            ndf.EnabledPUtil = true;
            ndf.CreDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocTender def = new EdlDRO.Ventas.cmDocTender();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocTender();
            _oBrl = new BrlDRO.Ventas.brDocsTenders();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocTender)_oEntContext;
            dtgViewP.ItemsSource = objDoc.Detail;
            dtgViewD.ItemsSource = objDoc.Detail;
            dtgViewL.ItemsSource = objDoc.Pliego;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1LI");
            btnProducts.IsEnabled = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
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
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oCustomer.Name != null)
                {
                    objDoc.CustomerID = oCustomer.CustomerID;
                    objDoc.CustPayID = oCustomer.CustomerID;
                    //objDoc.Discount1 = oCustomer.Discount1;
                    //objDoc.Discount2 = oCustomer.Discount2;
                    //objDoc.DiscFinc = oCustomer.DiscFinc;

                    objDoc.PayTypeID = oCustomer.PayTypeID;
                    objDoc.DaysDue = oCustomer.DaysDue;
                }
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.PayTypeID = 0;
                }
                FacTipoID.UpdList(objDoc.CustomerID, true, true);
            }
            else
            {
                FacTipoID.UpdList(objDoc.CustomerID, true, false);
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.InvTypeID = FacTipoID.oEntity.InvTypeID;
                objDoc.FacItemID = FacTipoID.oEntity.FacItemID;
                objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                objDoc.SPersonID = FacTipoID.oEntity.SPersonID;
                InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                objDoc.DecPrice = objDoc.FacTypeID == 0 ? (int)3 : FacTipoID.oEntity.DecPrice;
                //objDoc.DruPrice = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.DruPrice;
                objDoc.PriceUnit = objDoc.FacTypeID == 0 ? true : FacTipoID.oEntity.PriceUnit;
                //objDoc.UtiPrice = objDoc.FacTypeID == 0 ? true : FacTipoID.oEntity.UtiPrice;
                //objDoc.EnabledPBase = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPBase;
                //objDoc.EnabledDisc1 = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc1;
                //objDoc.EnabledDisc2 = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc2;
                //objDoc.EnabledPrice = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPrice;
                //objDoc.EnabledPCost = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPCost;
                //objDoc.EnabledPUtil = objDoc.FacTypeID == 0 ? true : FacTipoID.oEntity.EnabledPUtil;
                objDoc.Detail.Update(x => x.DecPrice = objDoc.DecPrice);
                SetdViewP();
                SetdViewD();
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
        }
        #endregion

        #region btnProducts
        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            if (objDoc.Pliego.Count > 0)
            {
                try
                {
                    btnProducts.IsEnabled = false;
                    dtgViewP.ItemsSource = "";
                    dtgViewD.ItemsSource = "";
                    BrlDRO.Ventas.brDocsTenders oBrl = new BrlDRO.Ventas.brDocsTenders();
                    int RetVal = oBrl.GetProducts(objDoc, Wpf256.bcApplication._UserLog);
                    switch (RetVal)
                    {
                        case 0:
                            Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE AGREGARON PRODUCTOS");
                            break;
                        case 1:
                            Wpf256.CustomControls.TaskDialog.Show("SE AGREGO UN PRODUCTO");
                            break;
                        default:
                            Wpf256.CustomControls.TaskDialog.Show("SE AGREGARON " + RetVal.ToString().Trim() + " PRODUCTOS");
                            break;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally
                {
                    dtgViewP.ItemsSource = objDoc.Detail;
                    dtgViewD.ItemsSource = objDoc.Detail;
                    btnProducts.IsEnabled = true;
                }
            }
            else
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("TODAVIA NO SE HA CARGADO NINGUN RENGLON");
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Ventas.brDocsTenders oBrl = new BrlDRO.Ventas.brDocsTenders();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.Pliego.AddRange(objDoc.Detail.GroupBy(x => new { x.DrugID, x.Power, x.MUnitID, x.DosageID })
                        .Select(y => new EdlDRO.Ventas.dgTenderPliego
                        {
                            Item = y.First().Item,
                            DrugID = y.First().DrugID,
                            DrugName = y.First().DrugName,
                            Power = y.First().Power,
                            MUnitID = y.First().MUnitID,
                            MUnitName = y.First().MUnitName,
                            DosageID = y.First().DosageID,
                            DosageName = y.First().DosageName,
                            QtyOrd = y.First().QtyOrd
                        }).ToList().OrderBy(x => x.Item));
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region dtgViewL_DataGridCellValue
        private void dtgViewL_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgTenderPliego objDet = (EdlDRO.Ventas.dgTenderPliego)dtgViewL.Items[dtgViewL.SelectedIndex];
            objDet.ProductID = 0;
        }
        #endregion

        #region dtgViewL_DataGridColumnEdit
        private void dtgViewL_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewL, dtgViewL.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewL, row, 2);
            if (cell != null)
            {
                cell.IsTabStop = dtgViewL.cboAlternativeSearch ? false : true;
            }
        }
        #endregion

        #region dtgViewD_DataGridColumnEdit
        private void dtgViewD_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgProdInfDetail objDet;
            Edl256.edComboBox cbo = dtgViewD.cboEntity;
            if (cbo != null)
                objDet = new EdlDRO.dgProdInfDetail() { ProductID = (int)cbo.IdInt };
            else
                objDet = (EdlDRO.dgProdInfDetail)dtgViewD.Items[dtgViewD.SelectedIndex];
            SetDViewDColumnEdit(objDet);
        }

        private void SetDViewDColumnEdit(EdlDRO.dgProdInfDetail objDet)
        {
            dtgViewD.Columns[1].IsReadOnly = false;
            dtgViewD.Columns[2].IsReadOnly = false;
            dtgViewD.Columns[4].IsReadOnly = false;
            dtgViewD.Columns[2].IsReadOnly = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? true : false;
            dtgViewD.Columns[5].IsReadOnly = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewD, dtgViewD.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 2);
            if (cell != null)
            {
                cell.IsTabStop = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 5);
                cell.IsTabStop = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? false : true;
            }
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
                rv.Collection = dtg.ItemsSource.Cast<EdlDRO.Ventas.dgTenderBase>().ToList();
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
            if (dtg.Name == "dtgViewL")
                objDoc.Pliego[dtg.SelectedIndex].DecPrice = objDoc.DecPrice;
            else
                objDoc.Detail[dtg.SelectedIndex].DecPrice = objDoc.DecPrice;
        }
        #endregion

        #region SetdViewP
        public void SetdViewP()
        {
            dtgViewP.SetDecimals(objDoc.DecPrice);
            if (objDoc.UtiPrice != UtiPrice || objDoc.PriceUnit != PriceUnit)
            {
                //UtiPrice = objDoc.UtiPrice;
                //PriceUnit = objDoc.PriceUnit;
                foreach (DataGridColumn column in dtgViewP.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRESENTACION":
                            column.Width = objDoc.UtiPrice ? 210 : 185;
                            break;
                        case "DROGA":
                            column.Width = objDoc.UtiPrice ? 191 : 171;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !objDoc.UtiPrice & !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.PUBLICO":
                            column.Visibility = !objDoc.UtiPrice & objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = objDoc.UtiPrice ? Visibility.Collapsed : Visibility.Visible;
                            break;
                        case "COSTO BASE":
                            column.Visibility = objDoc.UtiPrice & !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO.BASE":
                            column.Visibility = objDoc.UtiPrice & objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = objDoc.UtiPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO FINAL":
                            column.Visibility = !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.FINAL":
                            column.Visibility = objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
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
                        column.IsReadOnly = !objDoc.EnabledPBase;
                        break;
                    case "DCTO":
                        if (disc1)
                            column.IsReadOnly = !objDoc.EnabledDisc1;
                        else
                            column.IsReadOnly = !objDoc.EnabledDisc2;
                        disc1 = false;
                        break;
                    case "COSTO BASE":
                    case "COSTO.BASE":
                        column.IsReadOnly = !objDoc.EnabledPCost;
                        break;
                    case "UTIL":
                        column.IsReadOnly = !objDoc.EnabledPUtil;
                        break;
                    case "PRECIO FINAL":
                    case "PRECIO.FINAL":
                        column.IsReadOnly = !objDoc.EnabledPrice;
                        break;
                    case "CANTIDAD":
                        column.IsReadOnly = !objDoc.PriceUnit;
                        break;
                }
            }
            dtgViewP.GetFirstColumnEditable();
        }
        #endregion

        #region SetdViewD
        public void SetdViewD()
        {
            dtgViewD.SetDecimals(objDoc.DecPrice);
            if (objDoc.UtiPrice != UtiPrice || objDoc.PriceUnit != PriceUnit)
            {
                UtiPrice = objDoc.UtiPrice;
                PriceUnit = objDoc.PriceUnit;
                foreach (DataGridColumn column in dtgViewD.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRODUCTO":
                            column.Width = objDoc.UtiPrice ? 210 : 185;
                            break;
                        case "DROGA":
                            column.Width = objDoc.UtiPrice ? 186 : 166;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !objDoc.UtiPrice & !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.PUBLICO":
                            column.Visibility = !objDoc.UtiPrice & objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = objDoc.UtiPrice ? Visibility.Collapsed : Visibility.Visible;
                            break;
                        case "COSTO BASE":
                            column.Visibility = objDoc.UtiPrice & !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO.BASE":
                            column.Visibility = objDoc.UtiPrice & objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = objDoc.UtiPrice ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO FINAL":
                            column.Visibility = !objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "PRECIO.FINAL":
                            column.Visibility = objDoc.PriceUnit ? Visibility.Visible : Visibility.Collapsed;
                            break;
                    }
                }
            }

            bool disc1 = true;
            foreach (DataGridColumn column in dtgViewD.Columns)
            {
                objDoc.DruPrice = true;
                switch (column.Header.ToString())
                {
                    case "PRODUCTO":
                        column.IsReadOnly = !objDoc.DruPrice;
                        break;
                    case "PRECIO PUBLICO":
                    case "PRECIO.PUBLICO":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPBase : true;
                        break;
                    case "DCTO":
                        if (disc1)
                            column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledDisc1 : true;
                        else
                            column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledDisc2 : true;
                        disc1 = false;
                        break;
                    case "COSTO BASE":
                    case "COSTO.BASE":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPCost : true;
                        break;
                    case "UTIL":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPUtil : true;
                        break;
                    case "PRECIO FINAL":
                    case "PRECIO.FINAL":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPrice : true;
                        break;
                    case "CANTIDAD":
                        column.IsReadOnly = !objDoc.PriceUnit;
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
            int rownum = 0;
            for (int i = 0; i < objDoc.Detail.Count; i++)
            {
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)objDoc.Detail[i];
                if (i == dtg.SelectedIndex & objDet.RowNum == 0)
                {
                    objDet.RowNum = rownum + 1;
                    break;
                }
                else
                {
                    rownum = objDet.RowNum;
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
            EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtg, dtg.SelectedIndex);
            if (!objDoc.PriceUnit || Edl256.Helper.IsDivisble(objDet.QtyOrd, objDet.Units))
            {
                objDet.QtyTen = objDet.QtyOrd;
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
                    EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                    objDet.QtyTen = Edl256.Helper.CalculateApproximate(objDet.QtyOrd, objDet.Units, txt.LastKey == Key.Add ? true : false);
                }
            }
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
                if (cell != null)
                {
                    cell.IsTabStop = false;
                    cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 2);
                    cell.IsTabStop = false;
                    cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 4);
                    cell.IsTabStop = false;
                }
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
                    try
                    {
                        EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                        if (objDet.RowNum != 0)
                        {
                            for (int i = 0; i < objDoc.Detail.Count; i++)
                            {
                                if (objDoc.Detail[i].RowNum == objDet.RowNum & i != dtg.SelectedIndex)
                                {
                                    dtg.cboExcludeItems.Add(new Edl256.edComboBox { IdInt = objDoc.Detail[i].ProductID });
                                    if (!RetVal)
                                    {
                                        RetVal = true;
                                        objDet.DrugID = objDoc.Detail[i].DrugID;
                                        objDet.DrugName = objDoc.Detail[i].DrugName;
                                        objDet.PDrugID = objDoc.Detail[i].PDrugID;
                                        objDet.Power = objDoc.Detail[i].Power;
                                        objDet.DosageID = objDoc.Detail[i].DosageID;
                                        objDet.DosageName = objDoc.Detail[i].DosageName;
                                        objDet.MUnitID = objDoc.Detail[i].MUnitID;
                                        objDet.MUnitName = objDoc.Detail[i].MUnitName;
                                        objDet.QtyOrd = objDoc.Detail[i].QtyOrd;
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


        #region DtgItemShow
        public void DtgItemShow()
        {
            //bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            //Wpf256.bcEditWindow oWin = new bcEditWindow(new cnTemPSTenders(), "Datos Adicionales del Producto", 627, 448, FormID, Win);
            Wpf256.bcEditWindow oWin = new bcEditWindow(new cnTemPSTenders(), "Datos Adicionales del Producto", 627, 447);
            oWin.ShowDialog();
        }
            public void DtgItemShowc()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        double LeftMargin = 463;
                        double TopMargin = 281;
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            if (mdiChild is MdiForm)
                            {
                                if (mdiChild.FormID == this.FormID)
                                {
                                    mdiChild.MdiFormVisible = true;
                                    break;
                                }
                            }
                        }
                        _MdiFormVisible = true;
                        cnTemPSTenders oEditWin = new cnTemPSTenders();
                        oEditWin.ParentFormID = this.FormID;
                        Con.Children.Add(new Wpf256.MdiEdit
                        {
                            ParentFormID = this.FormID,
                            FormID = "Edit" + this.FormID,
                            Margin = new Thickness(LeftMargin, TopMargin, 0, 0),
                            Title = "Datos Adicionales del Producto",
                            Content = oEditWin,
                            Width = oEditWin.Width,
                            Height = oEditWin.Height,
                            Resizable = false,
                            MaximizeBox = false,
                        });
                    }
                }
            }
        }
        #endregion

        #region DtgItemClose
        //public void DtgItemClose()
        //{
        //    if (_MdiFormVisible)
        //    {
        //        bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
        //        if (Win != null)
        //        {
        //            var Men = (ucMenuTop)Win.FindName("ucMainMenu");
        //            if (Men != null)
        //            {
        //                var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
        //                if (Con != null)
        //                {
        //                    for (int i = 0; i < Con.Children.Count; i++)
        //                    {
        //                        Wpf256.MdiChild mdiChild = Con.Children[i];
        //                        if (mdiChild is MdiEdit)
        //                        {
        //                            if (mdiChild.ParentFormID == this.FormID)
        //                            {
        //                                mdiChild.Close();
        //                                break;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
        #endregion

        public override void Debug()
        {
        }

        private void btnProdInfo_Click(object sender, RoutedEventArgs e)
        {
            WinMdi();
        }

        private void dtgViewP_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            WinMdi();
        }

       private void WinMdi()
        {
            if (objDoc.Detail.Count > 0)
            {
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtgViewP.Items[dtgViewP.SelectedIndex];
                if (objDet != null)
                {
                    if (objDet.ProductID != 0)
                    {
                        DtgItemShow();
                        //if (!WinMdiOpen)
                        //{
                        //    WinMdiOpen = true;
                        //    DtgItemShow();
                        //}
                    }
                }
            }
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

        public List<EdlDRO.Ventas.dgTenderBase> Collection;
        private string ErrMsg;
        public override ValidationResult Validate(object value,
                    System.Globalization.CultureInfo cultureInfo)
        {
            if (value != null & Collection != null)
            {
                EdlDRO.Ventas.dgTenderBase curValue = new EdlDRO.Ventas.dgTenderBase();
                BindingGroup group = (BindingGroup)value;
                foreach (var item in group.Items)
                {
                    IDataErrorInfo info = item as IDataErrorInfo;
                    curValue = (EdlDRO.Ventas.dgTenderBase)info;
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
                //        if (curValue.GetHashCode() != objDoc.GetHashCode() && objDoc.UniqueID == curValue.UniqueID)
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

