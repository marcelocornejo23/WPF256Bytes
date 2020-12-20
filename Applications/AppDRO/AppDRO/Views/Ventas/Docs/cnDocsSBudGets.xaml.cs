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
    public partial class cnDocsSBudGets : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocOrder objDoc;
        public cnDocsSBudGets()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocOrder def = new EdlDRO.Ventas.cmDocOrder();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocOrder();
            _oBrl = new BrlDRO.Compras.brDocsOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewL.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocOrder def = new EdlDRO.Ventas.cmDocOrder();
                Wpf256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.Priority = 3;
                def.CreDate = DateTime.Now;
                _oNewContext = def;
            }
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
                if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                {
                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    //PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                }
                else
                {
                    if (String.IsNullOrEmpty(objDoc.FacTipoID))
                    {
                        objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                //BrlDRO.Compras.brDocsOrders oBrl = new BrlDRO.Compras.brDocsOrders();
                //try
                //{
                //    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                //}
                //catch (Exception exCmd)
                //{
                //    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                //}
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
    }
}

