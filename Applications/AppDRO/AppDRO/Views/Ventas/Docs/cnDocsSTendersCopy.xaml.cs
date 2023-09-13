using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting;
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
    public partial class cnDocsSTendersCopy : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocTender objDoc;
        private bool PriceUnit = false;
        private bool PriceCost = false;
        private int DecPrice = 2;
        public cnDocsSTendersCopy()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocTender ndf = new EdlDRO.Ventas.cmDocTender();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.DocDate = DateTime.Now;
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.DecPrice = 2;
            ndf.QtyFracc = 1;
            ndf.FinPrice = true;
            ndf.PriceUnit = true;
            ndf.PriceCost = false;
            ndf.EnabledPUtil = true;
            ndf.EnabledPrice = true;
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
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                dtgViewD.IsEnabled = false;
                dtgViewP.IsEnabled = false;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                //UpdatePrices();
            }
        }
        public override void SetParameters()
        {
            SetdViewP();
            SetdViewD();
            PriceCost = objDoc.PriceCost;
            PriceUnit = objDoc.PriceUnit;
            DecPrice = objDoc.DecPrice;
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
                dtgViewD.IsEnabled = objDoc.CustomerID == 0 ? false : true;
                dtgViewP.IsEnabled = objDoc.CustomerID == 0 ? false : true;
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
                //objDoc.PriceCost = objDoc.FacTypeID == 0 ? true : FacTipoID.oEntity.PriceCost;
                //objDoc.EnabledPBase = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPBase;
                //objDoc.EnabledDisc1 = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc1;
                //objDoc.EnabledDisc2 = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledDisc2;
                //objDoc.EnabledPrice = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPrice;
                //objDoc.EnabledPCost = objDoc.FacTypeID == 0 ? false : FacTipoID.oEntity.EnabledPCost;
                //objDoc.EnabledPUtil = objDoc.FacTypeID == 0 ? true : FacTipoID.oEntity.EnabledPUtil;
                objDoc.Detail.Update(x => x.DecPrice = objDoc.DecPrice);
                objDoc.PerUtiMin = FacTipoID.oEntity.PerUtiMin;
                objDoc.PerUtiSug = FacTipoID.oEntity.PerUtiSug;
                //SetdViewP();
                //SetdViewD();
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
            objDoc.PriceUnit = true;
            objDoc.PriceCost = false;
            SetdViewP();
            SetdViewD();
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
                    foreach (EdlDRO.Ventas.dgTenderDetail item in objDoc.Detail)
                    {
                        item.QtyTen = Edl256.Helper.CalculateApproximate(item.QtyOrd, item.Units, true, true);
                    }
                    objDoc.UpdTotales();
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
            if (dtgViewL.SelectedIndex > -1)
            {
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewL, dtgViewL.SelectedIndex);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewL, row, 2);
                if (cell != null)
                {
                    cell.IsTabStop = dtgViewL.cboAlternativeSearch ? false : true;
                }
            }
        }
        #endregion

        #region SetItemAlt
        private void PItemAlt_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            SetItemAlt(dtgViewP);
        }
        private void DItemAlt_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            SetItemAlt(dtgViewD);
        }
        private void SetItemAlt(Wpf256.CustomControls.bcDataGrid dtg)
        {
            if (dtg.SelectedIndex > -1)
            {
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                if (objDet.ItemAlt == "A" || objDet.ItemAlt == "C")
                {
                    if (dtg.SelectedIndex - 1 > -1)
                    {
                        EdlDRO.Ventas.dgTenderDetail objAnt = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex - 1];
                        if (objDet.Item > objAnt.Item & (objDet.ItemAlt == objAnt.ItemAlt || String.IsNullOrEmpty(objAnt.ItemAlt)))
                        {
                            objDet.Item = objAnt.Item;
                            objDet.QtyOrd = objAnt.QtyOrd;
                        }
                        else
                        {
                            foreach (EdlDRO.Ventas.dgTenderDetail item in objDoc.Detail.Where(x => x.Item == objDet.Item & String.IsNullOrEmpty(x.ItemAlt)))
                            {
                                objDet.QtyOrd = item.QtyOrd;
                            }
                        }
                    }
                    if (objDet.QtyOrd == 0)
                    {
                        objDet.ItemAlt = "";
                    }
                }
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
            if (dtgViewD.SelectedIndex > -1)
            {
                dtgViewD.Columns[1].IsReadOnly = false; //droga
                dtgViewD.Columns[2].IsReadOnly = false; //potencia
                dtgViewD.Columns[4].IsReadOnly = false; //cantped
                dtgViewD.Columns[2].IsReadOnly = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? true : false;  //droga
                dtgViewD.Columns[5].IsReadOnly = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? true : false;  //producto
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgViewD, dtgViewD.SelectedIndex);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 2);
                if (cell != null)
                {
                    cell.IsTabStop = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? false : true;
                    cell = Wpf256.DataGridHelper.GetCell(dtgViewD, row, 5);
                    cell.IsTabStop = dtgViewD.cboAlternativeSearch & objDet.ProductID != 0 ? false : true;
                }
                EdlDRO.Ventas.dgTenderDetail objTen = (EdlDRO.Ventas.dgTenderDetail)dtgViewD.Items[dtgViewD.SelectedIndex];
                if (objTen.ItemAlt == "C")
                {
                    dtgViewD.Columns[18].IsReadOnly = false; //qtyten
                }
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
                dtg.RowValidationRules.Add(new dgItemsRowValidationRule());
                dtg.RowValidationRules.Add(new dgDrugDosagePowerRowValidationRule());
            }
            else
            {
                var rv0 = (dgItemsRowValidationRule)dtg.RowValidationRules[dtg.RowValidationRules.Count - 2];
                rv0.Collection = dtg.ItemsSource.Cast<EdlDRO.Ventas.dgTenderBase>().ToList();
                var rv1 = (dgDrugDosagePowerRowValidationRule)dtg.RowValidationRules[dtg.RowValidationRules.Count - 1];
                rv1.Collection = dtg.ItemsSource.Cast<EdlDRO.Ventas.dgTenderBase>().ToList();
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
            bool docPriceCost = objDoc.PriceCost;
            bool docPriceUnit = objDoc.PriceUnit;
            int docDecPrice = objDoc.DecPrice;
            if (docPriceCost != PriceCost || docPriceUnit != PriceUnit || docDecPrice != DecPrice)
            {
                foreach (DataGridColumn column in dtgViewP.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRESENTACION":
                            column.Width = docPriceCost ? 165 : 160;
                            break;
                        case "DROGA":
                            column.Width = docPriceCost ? 153 : 113;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !docPriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = !docPriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "COSTO BASE":
                            column.Visibility = docPriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = docPriceCost ? Visibility.Visible : Visibility.Collapsed;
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
                        column.IsReadOnly = !objDoc.EnabledPCost;
                        break;
                    case "UTIL":
                        column.IsReadOnly = !objDoc.EnabledPUtil;
                        break;
                    case "PRECIO FINAL":
                        column.IsReadOnly = !objDoc.EnabledPrice;
                        break;
                        //case "CANTIDAD":
                        //    column.IsReadOnly = objDoc.QtyFracc == 3 & objDoc.PriceUnit ? false : true;
                        //    break;
                }
            }
            dtgViewP.GetFirstColumnEditable();
        }
        #endregion

        #region SetdViewD
        public void SetdViewD()
        {
            bool docPriceCost = objDoc.PriceCost;
            bool docPriceUnit = objDoc.PriceUnit;
            int docDecPrice = objDoc.DecPrice;
            if (docPriceCost != PriceCost || docPriceUnit != PriceUnit || docDecPrice != DecPrice)
            {
                PriceCost = docPriceCost;
                PriceUnit = docPriceUnit;
                foreach (DataGridColumn column in dtgViewD.Columns)
                {
                    switch (column.Header.ToString())
                    {
                        case "PRODUCTO":
                            column.Width = docPriceCost ? 180 - 15 : 155 - 15;
                            break;
                        case "DROGA":
                            column.Width = docPriceCost ? 176 - 20 : 156 - 20;
                            break;
                        case "PRECIO PUBLICO":
                            column.Visibility = !docPriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "DCTO":
                            column.Visibility = docPriceCost ? Visibility.Collapsed : Visibility.Visible;
                            break;
                        case "COSTO BASE":
                            column.Visibility = docPriceCost ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        case "UTIL":
                            column.Visibility = docPriceCost ? Visibility.Visible : Visibility.Collapsed;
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
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPCost : true;
                        break;
                    case "UTIL":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPUtil : true;
                        break;
                    case "PRECIO FINAL":
                        column.IsReadOnly = objDoc.DruPrice ? !objDoc.EnabledPrice : true;
                        break;
                        //case "CANTIDAD":
                        //    column.IsReadOnly = objDoc.QtyFracc == 3 & objDoc.PriceUnit ? false : true;
                        //    break;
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
                int rownum = 0;
                for (int i = 0; i < objDoc.Pliego.Count; i++)
                {
                    EdlDRO.Ventas.dgTenderPliego objDet = (EdlDRO.Ventas.dgTenderPliego)objDoc.Pliego[i];
                    if (i == dtgViewL.SelectedIndex & objDet.Item == 0)
                    {
                        objDet.Item = rownum + 1;
                        break;
                    }
                    else
                    {
                        rownum = objDet.Item;
                    }
                }
            }
        }
        private void dtgViewP_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetRowNum(dtgViewP);
                try
                {
                    EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtgViewP.Items[dtgViewP.SelectedIndex];
                    objDet.UpdUtiMin(objDoc.PerUtiSug, objDoc.PerUtiMin);
                }
                catch { }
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
                if (i == dtg.SelectedIndex & objDet.Item == 0)
                {
                    objDet.Item = rownum + 1;
                    break;
                }
                else
                {
                    rownum = objDet.Item;
                }
            }
        }
        #endregion

        #region SetQtyTen
        private void PQtyOrd_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            if (objDoc.QtyFracc != 3 || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetQtyTen(dtgViewP, 12, 19);
            }
        }
        private void ProdDrgID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (objDoc.QtyFracc != 3 || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SetQtyTen(dtgViewD, 5, 19);
            }
        }
        private void SetQtyTen(Wpf256.CustomControls.bcDataGrid dtg, int colQtyOrd, int colQtyTen)
        {
            if (dtg.SelectedIndex > -1)
            {
                bool docPriceCost = (bool)objDoc.PriceCost;
                bool docPriceUnit = (bool)objDoc.PriceUnit;
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtg, dtg.SelectedIndex);
                if (!docPriceUnit || Edl256.Helper.IsDivisble(objDet.QtyOrd, objDet.Units))
                {
                    objDet.QtyTen = objDet.QtyOrd;
                }
                else
                {
                    if (objDoc.QtyFracc == 3)
                    {
                        DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtg, row, colQtyTen);
                        if (cell != null)
                        {
                            cell.Focus();
                        }
                    }
                    else
                    {
                        objDet.QtyTen = Edl256.Helper.CalculateApproximate(objDet.QtyOrd, objDet.Units, objDoc.QtyFracc == 2 ? true : false, true);
                    }
                }
            }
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
            if (txt != null && dtg.SelectedIndex > -1)
            {
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                int QtyTen = 0;
                foreach (EdlDRO.Ventas.dgTenderDetail item in objDoc.Detail.Where(x => x.Item == objDet.Item & x.ProductID != objDet.ProductID))
                {
                    QtyTen += item.QtyTen;
                }
                if (txt.LastKey == Key.Add || txt.LastKey == Key.Subtract)
                {
                    objDet.QtyTen = Edl256.Helper.CalculateApproximate(objDet.QtyOrd - QtyTen, objDet.Units, txt.LastKey == Key.Add ? true : false, true);
                }
            }
        }
        #endregion

        #region CellValue
        private void dtgViewP_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            dtgCellValue(dtgViewP);
            try
            {
                string MsgValid = "";
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtgViewP.Items[dtgViewP.SelectedIndex];
                if (objDet.ProductID > 0 && objDet.PriceUnix < objDet.PriceMinUnix)
                {
                    MsgValid = "EL PRECIO FINAL DE ESTE PRODUCTO ES INFERIOR AL MINIMO PERMITIDO" +
                        Environment.NewLine + "PRECIO MINIMO: " + objDet.PriceMinUnix.ToString();
                    Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        private void dtgViewD_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            dtgCellValue(dtgViewD);
        }
        private void dtgCellValue(DataGrid dtg)
        {
            try
            {
                if (dtg.SelectedIndex > -1)
                {
                    EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtg.Items[dtg.SelectedIndex];
                    #region corrige QtyOrd en los alternativos o a completar y recaulcula QtyTen en los alternativos
                    if (objDet.ItemAlt != "A" & objDet.ItemAlt != "C")
                    {
                        foreach (EdlDRO.Ventas.dgTenderDetail item in objDoc.Detail.Where(x => x.Item == objDet.Item & x.ProductID != objDet.ProductID))
                        {
                            if (item.QtyOrd != objDet.QtyOrd)
                            {
                                item.QtyOrd = objDet.QtyOrd;
                                if (item.ItemAlt == "A")
                                    item.QtyTen = Edl256.Helper.CalculateApproximate(objDet.QtyOrd, objDet.Units, objDoc.QtyFracc == 2 ? true : false, true);
                            }
                        }
                    }
                    #endregion
                }
            }
            catch { }
        }
        #endregion

        #region SetAltern
        private void dtgViewP_DataGridPKeyEnter(object sender, RoutedEventArgs e)
        {
            dtgViewP.ExecGetPostList = SetAlternative(dtgViewP);
        }
        private void dtgViewD_DataGridPKeyEnter(object sender, RoutedEventArgs e)
        {
            if (SetAlternative(dtgViewD) && dtgViewD.SelectedIndex > -1)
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
                        if (objDet.Item != 0)
                        {
                            for (int i = 0; i < objDoc.Detail.Count; i++)
                            {
                                if (objDoc.Detail[i].Item == objDet.Item & i != dtg.SelectedIndex)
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

        #region btnProdInfo
        private void btnProdInfo_RunClick(object sender, RoutedEventArgs e)
        {
            if (objDoc.Detail.Count > 0 && dtgViewP.SelectedIndex > -1 && dtgViewP.SelectedIndex < objDoc.Detail.Count)
            {
                EdlDRO.Ventas.dgTenderDetail objDet = (EdlDRO.Ventas.dgTenderDetail)dtgViewP.Items[dtgViewP.SelectedIndex];
                if (objDet != null)
                {
                    if (objDet.ProductID != 0)
                    {
                        Wpf256.bcEditWindow oWin = new bcEditWindow(new cnTempSTenderPro(objDet), "Datos Adicionales del Producto", 627, 345, this);
                        oWin.ShowDialog();
                    }
                }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            #region control renglones alternativos y completar
            string ItemQtyOrd = "";
            string ItemQtyTen = "";
            foreach (EdlDRO.Ventas.dgTenderDetail item in objDoc.Detail.Where(x => x.ItemAlt != "A" & x.ItemAlt != "C").OrderBy(x => x.Item))
            {
                int QtyTen = item.QtyTen;
                foreach (EdlDRO.Ventas.dgTenderDetail itex in objDoc.Detail.Where(x => x.Item == item.Item & x.ProductID != item.ProductID))
                {
                    if (item.QtyOrd != itex.QtyOrd)
                        ItemQtyOrd += item.Item + ",";
                    if (itex.ItemAlt == "C")
                        QtyTen += itex.QtyTen;
                }
                if (!Edl256.Helper.IsDivisbleAndApproximate(QtyTen, item.QtyOrd, item.Units))
                    ItemQtyTen += item.Item + ",";
            }
            if (!String.IsNullOrEmpty(ItemQtyOrd))
                RetVal = "EN LOS SIGUIENTES RENGLONES NO COINCIDEN LAS CANTIDADES PEDIDAS " + ItemQtyOrd.Substring(0, ItemQtyOrd.Length - 1);
            if (!String.IsNullOrEmpty(ItemQtyTen))
            {
                if (!String.IsNullOrEmpty(RetVal)) RetVal += Environment.NewLine;
                RetVal += "EN LOS SIGUIENTES RENGLONES NO COINCIDEN LAS CANTIDADES OFRECIDAS " + ItemQtyOrd.Substring(0, ItemQtyTen.Length - 1);
            }
            #endregion
            if (String.IsNullOrEmpty(RetVal))
            {
                #region control de renglones faltantes
                if (objDoc.QtyItems > 0)
                {
                    string ValidItems = "";
                    for (int i = 1; i <= objDoc.QtyItems; i++)
                    {
                        if (objDoc.Detail.Where(x => x.Item == i).ToList().Count == 0)
                        {
                            ValidItems += i.ToString() + ",";
                        }
                    }
                    if (string.IsNullOrEmpty(RetVal))
                    {
                        ValidItems = "FALTAN COMPLETAR LOS SIGUIENTES RENGLONES " + ValidItems.Substring(0, ValidItems.Length - 1);
                    }
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes(ValidItems, "DESEA GRABAR ESTA LICITACION") == MessageBoxResult.Yes)
                    {
                        //LA DEJO RETENIDA DE ALGUN MODO???
                    }
                    else
                    {
                        RetVal = "NODIALOG";
                    }
                }
                #endregion
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SetParameters();
        }
    }

    //#region dgItemsRowValidationRule
    //public class dgItemsRowValidationRule : ValidationRule
    //{
    //    public dgItemsRowValidationRule(string ErrorMsg = null)
    //    {
    //        ValidationStep = ValidationStep.CommittedValue;
    //        ErrMsg = "ESTE NUMERO DE RENGLON YA FUE REGISTRADO EN ESTE COMPROBANTE" +
    //            (string.IsNullOrEmpty(ErrorMsg) ? "" : Environment.NewLine + ErrorMsg);
    //    }

    //    public List<EdlDRO.Ventas.dgTenderBase> Collection;
    //    private string ErrMsg;
    //    public override ValidationResult Validate(object value,
    //                System.Globalization.CultureInfo cultureInfo)
    //    {
    //        if (value != null & Collection != null)
    //        {
    //            EdlDRO.Ventas.dgTenderBase curValue = new EdlDRO.Ventas.dgTenderBase();
    //            BindingGroup group = (BindingGroup)value;
    //            foreach (var item in group.Items)
    //            {
    //                IDataErrorInfo info = item as IDataErrorInfo;
    //                curValue = (EdlDRO.Ventas.dgTenderBase)info;
    //                break;
    //            }
    //            if (curValue.ItemAlt == "A" || curValue.ItemAlt == "E" || curValue.ItemAlt == "C")
    //            {
    //                //se permite repetir renglones que sean alternativos, alternativos excepcional o completen el pedido original
    //            }
    //            else
    //            {
    //                foreach (EdlDRO.Ventas.dgTenderDetail obj in Collection.Where(x => x.ProductID != curValue.ProductID & x.Item == curValue.Item).ToList())
    //                {
    //                    if (obj.ItemAlt == "A" || obj.ItemAlt == "E" || obj.ItemAlt == "C")
    //                    {
    //                        //se permite que haya otros renglones que sean alternativos, alternativo excepcional o completen el pedido original
    //                    }
    //                    else
    //                    {
    //                        curValue.RowInvalid = true;
    //                        return new ValidationResult(false, ErrMsg);
    //                    }
    //                }
    //            }
    //        }
    //        return new ValidationResult(true, null);
    //    }
    //}
    //#endregion

    //#region dgDrugDosagePoweRowValidationRule
    //public class dgDrugDosagePowerRowValidationRule : ValidationRule
    //{
    //    public dgDrugDosagePowerRowValidationRule(string ErrorMsg = null)
    //    {
    //        ValidationStep = ValidationStep.CommittedValue;
    //        ErrMsg = "ESTE RENGLON CONTIENE DROGAS Y FORMAS FARMACEUTICAS QUE NO PUEDEN SER ALTERNATIVAS DEL RENGLON ORIGINAL" +
    //            (string.IsNullOrEmpty(ErrorMsg) ? "" : Environment.NewLine + ErrorMsg);
    //    }

    //    public List<EdlDRO.Ventas.dgTenderBase> Collection;
    //    private string ErrMsg;
    //    public override ValidationResult Validate(object value,
    //                System.Globalization.CultureInfo cultureInfo)
    //    {
    //        if (value != null & Collection != null)
    //        {
    //            EdlDRO.Ventas.dgTenderBase curValue = new EdlDRO.Ventas.dgTenderBase();
    //            BindingGroup group = (BindingGroup)value;
    //            foreach (var item in group.Items)
    //            {
    //                IDataErrorInfo info = item as IDataErrorInfo;
    //                curValue = (EdlDRO.Ventas.dgTenderBase)info;
    //                break;
    //            }
    //            if (curValue.ItemAlt == "A" || curValue.ItemAlt == "C")
    //            {
    //                foreach (EdlDRO.Ventas.dgTenderDetail obj in Collection.Where(x => x.Item == curValue.Item).ToList())
    //                {
    //                    if (curValue.DrugID != obj.DrugID || curValue.PDrugID != obj.PDrugID ||
    //                        curValue.DosageComp != obj.DosageComp || curValue.MUnitID != obj.MUnitID ||
    //                        curValue.Power.Trim() != obj.Power.Trim())
    //                    {
    //                        curValue.RowInvalid = true;
    //                        return new ValidationResult(false, ErrMsg);
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                // alternativo excepcional solo debe coincidir la droga y la forma farmaceutica
    //                if (curValue.ItemAlt == "E")
    //                {
    //                    foreach (EdlDRO.Ventas.dgTenderDetail obj in Collection.Where(x => x.Item == curValue.Item).ToList())
    //                    {
    //                        if (curValue.DrugID != obj.DrugID || curValue.DosageComp != obj.DosageComp)
    //                        {
    //                            curValue.RowInvalid = true;
    //                            return new ValidationResult(false, ErrMsg);
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        return new ValidationResult(true, null);
    //    }
    //}
    //#endregion
}

