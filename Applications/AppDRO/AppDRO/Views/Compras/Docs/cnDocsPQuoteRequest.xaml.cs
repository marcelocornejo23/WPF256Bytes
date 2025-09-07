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
    public partial class cnDocsPQuouteRequest : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocQuoteRequest objDoc;
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        public cnDocsPQuouteRequest()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocQuoteRequest ndf = new EdlDRO.Compras.cmDocQuoteRequest();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.Priority = 3;
            ndf.DocDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocQuoteRequest def = new EdlDRO.Compras.cmDocQuoteRequest();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocQuoteRequest();
            _oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewD.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
                _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PC");
                EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
                BrlDRO.Compras.brTemplates oBit = new BrlDRO.Compras.brTemplates();
                _Templates = oBit.GetList(Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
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
                    objDoc.PayTypeID = oSupplier.PayTypeID;
                    objDoc.DaysDue = oSupplier.DaysDue;
                }
                UpdatePrices();
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.InvTypeID = 0;
                objDoc.FacTypeID = 0;
                objDoc.LaboratoryID = 0;
            }
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem);
            LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
            GetEmail();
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
            objDoc.TemplateID = FacTipoID.oEntity.TemplateID == 0 ? 1 : FacTipoID.oEntity.TemplateID;
            string BarTitle = Template.BarTitle;
            foreach (EdlDRO.enTemplate item in _Templates.Where(x => x.TemplateID == objDoc.TemplateID))
            {
                Template.BarTitle = "    " + item.BarTitle;
                Template.CntMain = item.CntMain;
                Template.CntChild = item.CntChild;
            }
            if (BarTitle != Template.BarTitle)
            {
                Template.Setup();
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsQuoteRequests oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    Template.UpdTemp(this.FormID, objDoc.DesID);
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

        #region ProductID_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgProdInfDetail objDet = (EdlDRO.dgProdInfDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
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
                    foreach (EdlDRO.dgProdPreDetail item in objDoc.Detail)
                    {
                        oCollection.Add(new EdlDRO.enProductInf { ProductID = item.ProductID });
                    }
                    BrlDRO.Compras.brProducts oBrl = new BrlDRO.Compras.brProducts();
                    oBrl.GetProductsPro(oCollection, objDoc.SupplierID, objDoc.FacTypeID, objDoc.FacItemID,
                        objDoc.DesTyp, objDoc.DesID, objDoc.StockID, Wpf256.bcApplication._UserLog);
                    foreach (EdlDRO.dgProdPreDetail item in objDoc.Detail)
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
            Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

