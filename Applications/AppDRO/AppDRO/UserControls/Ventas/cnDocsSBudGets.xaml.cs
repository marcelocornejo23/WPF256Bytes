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
        public cnDocsSBudGets()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocOrder def = new EdlDRO.Ventas.cmDocOrder();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocOrder();
            _oBrl = new BrlDRO.Compras.brDocsOrders();
            InitializeComponent();
            EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewL.ItemsSource = obj.Detail;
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
            EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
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
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
                if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                {
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    //PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                }
                else
                {
                    if (String.IsNullOrEmpty(obj.FacTipoID))
                    {
                        obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            if (obj.DocID != 0)
            {
                //BrlDRO.Compras.brDocsOrders oBrl = new BrlDRO.Compras.brDocsOrders();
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

        #region SetView
        public override void SetView(Wpf256.Forms.Action Action)
        {
            stkViewP.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            dtgDetail.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            stkViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            dtgDViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
        }
        #endregion

        #region dtgDetail_DataGridRowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmDocOrder objDoc = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            objDoc.Detail.RemoveAt(dtgDetail.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Ventas.cmDocOrder obj = (EdlDRO.Ventas.cmDocOrder)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
    }
}

