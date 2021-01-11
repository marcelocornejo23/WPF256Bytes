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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPOrders : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocOrder objDoc;
        public cnDocsPOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocOrder def = new EdlDRO.Compras.cmDocOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocOrder();
            _oBrl = new BrlDRO.Compras.brDocsOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewL.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("OC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocOrder def = new EdlDRO.Compras.cmDocOrder();
                Edl256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.Priority = 3;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                UpdatePrices();
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            bool SelItem = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SelItem = true;
                if (oSupplier.Name != null)
                {
                    objDoc.SupplierID = oSupplier.SupplierID;
                    objDoc.SuppPayID = oSupplier.SupplierID;
                    objDoc.PayTypeID = oSupplier.PayTypeID;
                    objDoc.DaysDue = oSupplier.DaysDue;
                }
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.PayTypeID = 0;
                    objDoc.LaboratoryID = 0;
                }
                UpdatePrices();
            }
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem);
            LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    objDoc.FacTypeID = FacTipoID.oEntity.FacTypeID;
                    objDoc.FacItemID = FacTipoID.oEntity.FacItemID;
                    objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                    objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                    objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                    objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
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
        #endregion

        #region LaboratoryID
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & objDoc.SupplierID != 0 ? objDoc.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsOrders oBrl = new BrlDRO.Compras.brDocsOrders();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetView
        public override void SetView(Wpf256.Forms.Action Action)
        {
            stkViewP.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            dtgDetail.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            stkViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            dtgDViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;

            //stkViewP.Visibility = Visibility.Hidden;
            //dtgDetail.Visibility = Visibility.Hidden;
            //stkViewL.Visibility = Visibility.Visible;
            //dtgDViewL.Visibility = Visibility.Visible;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region UpdatePrices
        private void UpdatePrices()
        {
            if (objDoc.SupplierID > 0 & objDoc.Detail.Count > 0)
            {
                try
                {
                    List<EdlDRO.enProductInf> oCollection = new List<EdlDRO.enProductInf>();
                    foreach (EdlDRO.dgProdInfDetail item in objDoc.Detail)
                    {
                        oCollection.Add(new EdlDRO.enProductInf { ProductID = item.ProductID });
                    }
                    BrlDRO.Compras.brProducts oBrl = new BrlDRO.Compras.brProducts();
                    oBrl.GetProductsPro(oCollection, objDoc.SupplierID, objDoc.FacTypeID, objDoc.FacItemID,
                        objDoc.DesTyp, objDoc.DesID, objDoc.StockID, Wpf256.bcApplication._UserLog);
                    foreach (EdlDRO.dgProdInfDetail item in objDoc.Detail)
                    {
                        item.QtySRes = oCollection.Where(x => x.ProductID == item.ProductID).First().QtySRes;
                        item.QtySSeg = oCollection.Where(x => x.ProductID == item.ProductID).First().QtySSeg;
                        item.QtyDisp = oCollection.Where(x => x.ProductID == item.ProductID).First().QtyDisp;
                        item.PriceType = oCollection.Where(x => x.ProductID == item.ProductID).First().PriceType;
                        item.UnitPrice = oCollection.Where(x => x.ProductID == item.ProductID).First().UnitPrice;
                        item.Disc1 = oCollection.Where(x => x.ProductID == item.ProductID).First().Disc1;
                        item.Disc2 = oCollection.Where(x => x.ProductID == item.ProductID).First().Disc2;
                        item.UnitPCost = oCollection.Where(x => x.ProductID == item.ProductID).First().UnitPCost;
                    }
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(ex);
                }
            }
        }
        #endregion

        #region ValidDuplicate
        public override string ValidDuplicate()
        {
            objDoc.DocDate = DateTime.Now;
            UpdatePrices();
            return "";
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

