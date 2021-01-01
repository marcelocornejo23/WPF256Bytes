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
    public partial class cnDocsSOrders : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocOrder objDoc;
        public cnDocsSOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocOrder def = new EdlDRO.Ventas.cmDocOrder();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocOrder();
            //_oBrl = new BrlDRO.Ventas.brDocsOrders();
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
                def.DocTyp = "PV";
                def.EventTypeID = 1;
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
            bool SelItem = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                SelItem = true;
                EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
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
                AgentID.IsEnabled = objDoc.CustomerID == 0 ? false : true;
            }
            FacTipoID.UpdList(objDoc.CustomerID, true, SelItem);
            AgentID.UpdList(objDoc.CustomerID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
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
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
            objDoc.TemplateID = FacTipoID.oEntity.TemplateID;
            switch (objDoc.FacTypeID)
            {
                case 2:
                    Template.BarTitle = "    P R E S U P U E S T O";
                    Template.CntMain = "AppDRO.cnTemISBudgets,AppDRO";
                    Template.CntChild = "AppDRO.cnTemESBudgets,AppDRO";
                    break;
                case 3:
                    Template.BarTitle = "    L I C I T A C I O N";
                    Template.CntMain = "AppDRO.cnTemISTenders,AppDRO";
                    Template.CntChild = "AppDRO.cnTemOSTenders,AppDRO";
                    break;
                default:
                    Template.BarTitle = "    G E N E R A L";
                    Template.CntMain = "AppDRO.cnTemISGeneral,AppDRO";
                    Template.CntChild = "AppDRO.cnTemESGeneral,AppDRO";
                    break;
            }
            Template.Setup();
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, true);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                //BrlDRO.Ventas.brDocsOrders oBrl = new BrlDRO.Ventas.brDocsOrders();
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
        public override void Debug()
        {
        }
    }
}

