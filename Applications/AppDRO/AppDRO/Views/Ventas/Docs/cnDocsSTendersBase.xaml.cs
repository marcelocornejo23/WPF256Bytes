using System;
using System.Collections.Generic;
using System.Globalization;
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
    public partial class cnDocsSTendersBase : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocTender objDoc;
        public cnDocsSTendersBase()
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
            ndf.PriceCost = true;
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
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1LI");
        }
        public override void SetParameters()
        {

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
                objDoc.PayTypeName = FacTipoID.oEntity.PayTypeName;
                objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                objDoc.PayMethName = FacTipoID.oEntity.PayMethName;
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
                objDoc.PerUtiMin = FacTipoID.oEntity.PerUtiMin;
                objDoc.PerUtiSug = FacTipoID.oEntity.PerUtiSug;
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
            objDoc.PriceUnit = true;
            objDoc.PriceCost = true;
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
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

