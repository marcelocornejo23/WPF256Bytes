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
    public partial class cnDocsPInvoices : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocInvoice objDoc;
        private int SubDiaID = 1;
        private int _IvaTasaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        private bool SelItem;
        public cnDocsPInvoices()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocInvoice def = new EdlDRO.Compras.cmDocInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocInvoice();
            _oBrl = new BrlDRO.Compras.brDocsInvoices();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocInvoice)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FCFC");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                _IvaTasas = par.IvaTasas;
                _Taxes = par.Taxes;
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
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem);
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
            SuppPayID.UpdList(objDoc.SuppPayID, true, SelItem);
        }
        #endregion

        #region GetPenOrd
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            //GetPenOrd();
        }
        public void GetPenOrd()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    //oBrl.GetPenOrd(objDoc.Orders, objDoc.SupplierID, objDoc.FacTypeID, objDoc.StockID);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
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
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                BrlDRO.Compras.brDocsInvoices oBrl = new BrlDRO.Compras.brDocsInvoices();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    string Remito = "";
                    if (objDoc.Detail.Count > 0)
                    {
                        if (objDoc.Detail[0].RemNum != 0)
                        {
                            Remito = Wpf256.BaseHelper.StrZero(objDoc.Detail[0].RemPto, 2) + "-" +
                                Wpf256.BaseHelper.StrZero(objDoc.Detail[0].RemNum, 8) + " " +
                                objDoc.Detail[0].RemDate.ToShortDateString();
                        }
                    }
                    objDoc.Remito = Remito;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.Doc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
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
        public override void Debug()
        {
        }
    }
}

