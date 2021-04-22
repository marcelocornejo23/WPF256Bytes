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
    public partial class cnDocsSInvoices : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocInvoice objDoc;
        private bool _wsAfipFElect = false;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private bool SelItem;
        public cnDocsSInvoices()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocInvoice def = new EdlDRO.Ventas.cmDocInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocInvoice();
            _oBrl = new BrlDRO.Ventas.brDocsInvoices();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocInvoice)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _wsAfipFElect = par.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            FacTipoID.UpdList(objDoc.CustomerID, true, SelItem);
            AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FacTipoID.oEntity.AccAcrID != null)
            {
                objDoc.TemplateID = FacTipoID.oEntity.TemplateID;
                switch (objDoc.FacTypeID)
                {
                    case 1:
                        Template.BarTitle = "    G E N E R A L";
                        Template.CntMain = "AppDRO.cnTemISGeneral,AppDRO";
                        Template.CntChild = "AppDRO.cnTemESGeneral,AppDRO";
                        break;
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
                }
                Template.Setup();
            }
            if (String.IsNullOrEmpty(objDoc.FacTipoID))
            {
                objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
            }
        }
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true, true);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, SelItem);
                objDoc.IvaTaxID = par.IvaTaxIDPur;
                BrlDRO.Ventas.brDocsInvoices oBrl = new BrlDRO.Ventas.brDocsInvoices();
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

