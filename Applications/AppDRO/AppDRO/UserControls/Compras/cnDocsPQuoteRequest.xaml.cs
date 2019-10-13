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
        public cnDocsPQuouteRequest()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocQuoteRequest def = new EdlDRO.Compras.cmDocQuoteRequest();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocQuoteRequest();
            _oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
            InitializeComponent();
            EdlDRO.Compras.cmDocQuoteRequest obj = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewL.ItemsSource = obj.Detail;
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
            EdlDRO.Compras.cmDocQuoteRequest obj = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    obj.SupplierID = oSupplier.SupplierID;
                    obj.SuppPayID = oSupplier.SupplierID;
                    obj.PayTypeID = oSupplier.PayTypeID;
                    obj.DaysExp = oSupplier.DaysExp;
                }
                else
                {
                    obj.InvTypeID = 0;
                    obj.FacTypeID = 0;
                    obj.PayTypeID = 0;
                }
                FacTypeID.UpdList(obj.SupplierID, true, true);
            }
            else
            {
                FacTypeID.UpdList(obj.SupplierID, true, false);
            }
        }
        #endregion

        #region FacTypeID
        private void FacTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlDRO.Compras.cmDocQuoteRequest obj = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
                if (!String.IsNullOrEmpty(FacTypeID.oEntity.AccAcrID))
                {
                    obj.PayTypeID = FacTypeID.oEntity.PayTypeID;
                    obj.PayMethID = FacTypeID.oEntity.PayMethID;
                    obj.DaysVal = FacTypeID.oEntity.DaysVal;
                    obj.DaysExp = FacTypeID.oEntity.DaysExp;
                    obj.Discount1 = FacTypeID.oEntity.Discount1;
                    obj.Discount2 = FacTypeID.oEntity.Discount2;
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.SupplierID, FacTypeID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTypeID.oEntity.PayTypeID, true);
                    //PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTypeID.oEntity.PayMethID, true);
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocQuoteRequest obj = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsQuoteRequests oBrl = new BrlDRO.Compras.brDocsQuoteRequests();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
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

        #region  dtgDetail_DataGridRowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocQuoteRequest objDoc = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            objDoc.Detail.RemoveAt(dtgDetail.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Compras.cmDocQuoteRequest obj = (EdlDRO.Compras.cmDocQuoteRequest)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
    }
}

