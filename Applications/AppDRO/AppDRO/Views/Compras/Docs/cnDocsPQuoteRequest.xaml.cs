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
        public cnDocsPQuouteRequest()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocQuoteRequest def = new EdlDRO.Compras.cmDocQuoteRequest();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocQuoteRequest();
            _oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewL.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocQuoteRequest def = new EdlDRO.Compras.cmDocQuoteRequest();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "PC";
                def.StockID = 1;
                def.Priority = 3;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            objDoc.LabFilter = true;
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
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.PayTypeID = 0;
                    objDoc.LaboratoryID = 0;
                }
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
                    objDoc.Discount1 = FacTipoID.oEntity.Discount1;
                    objDoc.Discount2 = FacTipoID.oEntity.Discount2;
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

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsQuoteRequests oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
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

        #region ProductID_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgProdInfDetail objDet = (EdlDRO.dgProdInfDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

