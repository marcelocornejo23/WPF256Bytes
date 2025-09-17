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
        private List<EdlERP.enTaxes> _TaxSupp = new List<EdlERP.enTaxes>();
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        private bool SelItem;
        public cnDocsPInvoices()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocInvoice ndf = new EdlDRO.Compras.cmDocInvoice();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.Doc = "FC";
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocInvoice def = new EdlDRO.Compras.cmDocInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            def.Doc = "FC";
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
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            SuppPayID.IsEnabled = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                btnOrdSearch.IsEnabled = true;
                btnIngSearch.IsEnabled = true;
                if (oSupplier.Name != null)
                {
                    objDoc.SupplierID = oSupplier.SupplierID;
                    objDoc.SuppPayID = oSupplier.SuppPayID == 0 ? oSupplier.SupplierID : oSupplier.SuppPayID;
                    objDoc.Note = oSupplier.NoteInv;
                    objDoc.Cai = "";
                    objDoc.GciaIvaM = oSupplier.GciaIvaM;
                    objDoc.CaiExp = new DateTime(2001, 01, 01);
                    objDoc.DocLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                }
                else
                {
                    objDoc.SuppPayID = 0;
                }
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.FacItemID = 0;
                    objDoc.PayTypeID = 0;
                    objDoc.PayMethID = 0;
                    objDoc.GciaTypeID = 0;
                    objDoc.Detail.Clear();
                }
                SuppPayID.UpdList(objDoc.SuppPayID, true, SelItem);
                bool SelFirstItem = true;   //fuerza que se elija el primer item
                                            //los q cargan ingresos seleccionana cualquier tipo de compra
                                            //lo deberia determinar la orden de compra
                FacTipoID.UpdList(objDoc.SupplierID, true, SelItem, SelFirstItem);
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                #region Impuestos
                if (objDoc.SupplierID != 0)
                {
                    SetTaxes(objDoc);
                }
                #endregion
            }
            else
            {
                if (oSupplier.Name != null)
                {
                    objDoc.AccDeuID = oSupplier.AccDeuID;
                    objDoc.AccDeuName = oSupplier.AccDeuName;
                    objDoc.AccAcrID = oSupplier.AccAcrID;
                    objDoc.AccAcrName = oSupplier.AccAcrName;
                    objDoc.GciaIvaM = oSupplier.GciaIvaM;
                }
                btnOrdSearch.IsEnabled = false;
                btnIngSearch.IsEnabled = false;
                FacTipoID.UpdList(objDoc.SupplierID, true, false);
            }
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    objDoc.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    objDoc.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    objDoc.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    objDoc.AccDeuName = FacTipoID.oEntity.AccDeuName;
                    objDoc.GciaTypeID = FacTipoID.oEntity.GciaTypeID;

                    objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
                    objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                    objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                    objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                    objDoc.DiscDue = FacTipoID.oEntity.DiscDue;
                    objDoc.DaysFin = FacTipoID.oEntity.DaysFin;
                    objDoc.DiscFin = FacTipoID.oEntity.DiscFin;
                    objDoc.DueDate = objDoc.RecDate.AddDays(FacTipoID.oEntity.DaysDue);
                    objDoc.FinDate = objDoc.RecDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysDue : FacTipoID.oEntity.DaysFin);

                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    objDoc.UpdEntry();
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
                switch (objDoc.TemplateID)
                {
                    case 2:
                        Template.CntMain = "AppDRO.cnTempPBudGetDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPBudGetDet,AppDRO";
                        break;
                    case 3:
                        Template.CntMain = "AppDRO.cnTempPTenderDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPTenderDet,AppDRO";
                        break;
                    default:
                        Template.CntMain = "AppDRO.cnTempPGeneralDoc,AppDRO";
                        Template.CntChild = "AppDRO.cnTempPGeneralDet,AppDRO";
                        break;
                }
            }
            if (BarTitle != Template.BarTitle)
            {
                Template.Setup();
            }
        }
        #endregion

        #region GetPenIng
        private void btnIngSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objDoc.SupplierID != 0)
            {
                BrlDRO.Compras.brDocsInvoices oBrl = new BrlDRO.Compras.brDocsInvoices();
                try
                {
                    int ItemCount = oBrl.GetReceivings(_aEntCollection, objDoc.SupplierID, Wpf256.bcApplication._UserLog);
                    if (ItemCount == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUN INGRESO PENDIENTE");
                    }
                    else
                    {
                        IngSetDataGrid();
                        AuxQueryShow();
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        private void IngSetDataGrid()
        {
            _aGrdCollection.Clear();
            _aGrdCollection.Add(new ecDataGridColumnDocDate());
            _aGrdCollection.Add(new ecDataGridColumnDocID() { header = "INGRESO", ordnum = 2 });
            _aGrdCollection.Add(new ecDataGridColumnEntityName() { name = "AgentName", header = "AGENTE", ordnum = 3 });
            _aGrdCollection.Add(new ecDataGridColumnDocPto() { name="RemPto", header = "PTO", ordnum = 4 });
            _aGrdCollection.Add(new ecDataGridColumnDocID() { name = "RemNum", header = "REMITO", ordnum = 5 });
            _aGrdCollection.Add(new ecDataGridColumnDocLet() { name = "InvLet", header = "L", ordnum = 6 });
            _aGrdCollection.Add(new ecDataGridColumnDocPto() { name = "InvPto", header = "PTO", ordnum = 7 });
            _aGrdCollection.Add(new ecDataGridColumnDocID() { name = "RemPto", header = "FACTURA", ordnum = 8 });
        }
        #endregion

        #region GetPenOrd
        private void btnOrdSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objDoc.SupplierID != 0)
            {
                BrlDRO.Compras.brDocsInvoices oBrl = new BrlDRO.Compras.brDocsInvoices();
                try
                {
                    int ItemCount = oBrl.GetOrders(_aEntCollection, objDoc.SupplierID, Wpf256.bcApplication._UserLog);
                    if (ItemCount == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA ORDEN DE COMPRA PENDIENTE");
                    }
                    else
                    {
                        OrdSetDataGrid();
                        AuxQueryShow();
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        private void OrdSetDataGrid()
        {
            _aGrdCollection.Clear();
            _aGrdCollection.Add(new ecDataGridColumnDocDate());
            _aGrdCollection.Add(new ecDataGridColumnEntityName() { name = "SupplierName", header = "PROVEEDOR", ordnum = 2 });
            _aGrdCollection.Add(new ecDataGridColumnDocID() { header = "INGRESO", ordnum = 3 });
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

        #region SetTaxes
        private void SetTaxes(EdlERP.Acreedores.cmDocInvDocs objDoc)
        {
            /// Solo permitira los impuestos generales (ej iva) y agregando 
            /// solo los que estan asignados en la ficha del proveedor
            _Taxes.Clear();
            BrlERP.brTaxesSupp oBiz = new BrlERP.brTaxesSupp();
            _TaxSupp = oBiz.GetList(objDoc.SupplierID, Wpf256.bcApplication._UserLog);
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            for (int i = 0; i < par.Taxes.Count; i++)
            {
                bool flag = par.Taxes[i].General ? true : false;
                // si gciaivam>0 es un proveedor de medicamentos entonces
                if (par.Taxes[i].TaxTypeID == 8 & objDoc.GciaIvaM > 0) flag = false;
                // no carga el impuesto iva facturado
                if (!flag)
                {
                    for (int j = 0; j < _TaxSupp.Count; j++)
                    {
                        if (par.Taxes[i].TaxID == _TaxSupp[j].TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    _Taxes.Add(par.Taxes[i]);
                }
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (objDoc.TaxBook != null)
                    objDoc.TaxBook.Clear();
                objDoc.Taxes = _Taxes;
            }
            else
            {
                if (FormAction == Wpf256.Forms.Action.Update)
                {
                    if (objDoc.Taxes.Count == 0)
                    {
                        objDoc.Taxes = _Taxes;
                    }
                }
                List<EdlERP.enTaxBook> _TaxBook = new List<EdlERP.enTaxBook>();
                _TaxBook.AddRange(objDoc.TaxBook);
                objDoc.TaxBook.Clear();
                objDoc.TaxBook = _Taxes.Select(y => new EdlERP.enTaxBook
                {
                    TaxTypeID = y.TaxTypeID,
                    TaxID = y.TaxID,
                    Tasa = y.Tasa,
                    AccountID = y.AccountID,
                    AccountName = y.AccountName,
                    ShortName = y.ShortName
                }).ToList();
                foreach (EdlERP.enTaxBook item in objDoc.TaxBook)
                {
                    foreach (EdlERP.enTaxBook itez in _TaxBook)
                    {
                        if (item.TaxID == itez.TaxID & item.Tasa == itez.Tasa)
                        {
                            item.AmountGrav = itez.AmountGrav;
                            item.AmountTax = itez.AmountTax;
                        }
                    }
                }
                // agrega impuestos que fueron registrados pero que actualmente en la ficha del proveedor se encuentran inactivos
                foreach (EdlERP.enTaxBook item in _TaxBook)
                {
                    bool flag = false;
                    foreach (EdlERP.enTaxBook itez in objDoc.TaxBook)
                    {
                        if (item.TaxID == itez.TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        objDoc.TaxBook.Add(new EdlERP.enTaxBook()
                        {
                            TaxTypeID = item.TaxTypeID,
                            TaxID = item.TaxID,
                            Tasa = item.Tasa,
                            AccountID = item.AccountID,
                            AccountName = item.AccountName,
                            ShortName = item.ShortName,
                            AmountGrav = item.AmountGrav,
                            AmountTax = item.AmountTax
                        });
                    }
                }
            }
            objDoc.SetTaxes(false);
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

