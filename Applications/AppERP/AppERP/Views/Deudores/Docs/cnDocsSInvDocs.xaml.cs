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

namespace AppERP
{
    public partial class cnDocsSInvDocs : Wpf256.cnDocs
    {
        private EdlERP.Deudores.cmDocInvDocs objDoc;
        private bool _wsAfipFElect = false;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        public cnDocsSInvDocs()
        {
            _IsCnDocs = true;
            EdlERP.Deudores.cmDocInvDocs def = new EdlERP.Deudores.cmDocInvDocs();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocInvDocs();
            _oBrl = new BrlERP.Deudores.brDocsInvDocs();
            InitializeComponent();
            objDoc = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            dtgParent.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brVarParams oPar = new BrlERP.brVarParams();
            _wsAfipParams = oPar.GetVarParams("WsAfip", Wpf256.bcApplication._UserLog);
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _wsAfipFElect = par.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
            EdlERP.Deudores.cmDocInvDocs def = new EdlERP.Deudores.cmDocInvDocs();
            def.DocTypeID = 0;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Edl256.InpcHelper.ResetProperties(def);
                def.IvaTaxID = par.IvaTaxIDSal;
                def.Doc = "FC";
                def.DocDate = DateTime.Now;
                def.DueDate = DateTime.Now;
                def.DocTypeID = 1;
                GetDocNum(def, 1);
            }
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                #region Impuestos
                if (objDoc.CustomerID != 0)
                {
                    SetTaxes(objDoc);
                }
                #endregion
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                ParEntity(oCustomer);
            }
            else
            {
                objDoc.AccDeuID = oCustomer.AccDeuID;
                objDoc.AccDeuName = oCustomer.AccDeuName;
                objDoc.AccAcrID = oCustomer.AccAcrID;
                objDoc.AccAcrName = oCustomer.AccAcrName;
                FacTipoID.UpdList(objDoc.CustomerID, true, false);
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            if (oEntity.Name != null)
            {
                objDoc.CustomerID = oEntity.CustomerID;
                objDoc.CustomerName = oEntity.Name;
                objDoc.CustPayID = oEntity.CustPayID == 0 ? oEntity.CustomerID : oEntity.CustPayID;
                objDoc.AccDeuID = oEntity.AccDeuID;
                objDoc.AccDeuName = oEntity.AccDeuName;
                objDoc.AccAcrID = oEntity.AccAcrID;
                objDoc.AccAcrName = oEntity.AccAcrName;
                objDoc.Note = oEntity.NoteInv;
                objDoc.Cuit = oEntity.Cuit;
                objDoc.IvaID = oEntity.IvaID;
                objDoc.Address = oEntity.Address;
                objDoc.CityName = oEntity.CityName;
                objDoc.PostalCode = oEntity.PostalCode;
                objDoc.ProvinceName = oEntity.ProvinceName;
                objDoc.IvaName = oEntity.IvaName;
                _CustIvaID = oEntity.IvaID;
                GetDocNum(objDoc, oEntity.IvaID);
            }
            else
            {
                objDoc.InvTypeID = 0;
                objDoc.FacTypeID = 0;
                objDoc.FacItemID = 0;
                objDoc.PayTypeID = 0;
                objDoc.PayMethID = 0;
                objDoc.SPersonID = 0;
                objDoc.PerSale = 0;
                objDoc.PerPaid = 0;
            }
            FacTipoID.UpdList(objDoc.CustomerID, true, true);
            #region Impuestos
            if (objDoc.CustomerID != 0)
            {
                SetTaxes(objDoc);
            }
            #endregion
        }
        #endregion

        #region Doc_ValueChanged
        private void Doc_ValueChanged(object sender, RoutedEventArgs e)
        {
            GetDocNum(objDoc, _CustIvaID);
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                bool isrequiredasoc = objDoc.Doc == "NC" || objDoc.Doc == "ND" ? true : false;
                AsocDoc.IsEnabled = isrequiredasoc;
                AsocDocPto.IsEnabled = isrequiredasoc;
                AsocDocNum.IsEnabled = isrequiredasoc;
                AsocFCE.IsEnabled = isrequiredasoc;
                BtnSearch.IsEnabled = isrequiredasoc;
                AsocDocLet.cntIsRequiredChanged(isrequiredasoc);
                AsocDoc.cntIsRequiredChanged(isrequiredasoc);
                AsocDocPto.cntIsRequiredChanged(isrequiredasoc);
                AsocDocNum.cntIsRequiredChanged(isrequiredasoc);
            }
        }
        #endregion

        #region AsocDoc_ValueChanged
        private void AsocDoc_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                string MsgErr = "";
                switch (objDoc.Doc)
                {
                    case "FC":
                    case "VC":
                        objDoc.ResetAsocDoc();
                        break;
                    case "NC":
                        if (objDoc.AsocDoc == "NC")
                        {
                            MsgErr = "EL COMPROBANTE ASOCIADO DEBE SER UNA FACTURA O UNA NOTA DE DEBITO";
                            objDoc.AsocDoc = "";
                        }
                        break;
                    case "ND":
                        if (objDoc.AsocDoc == "ND")
                        {
                            MsgErr = "EL COMPROBANTE ASOCIADO DEBE SER UNA FACTURA O UNA NOTA DE CREDITO";
                            objDoc.AsocDoc = "";
                        }
                        break;
                }
                if (!string.IsNullOrEmpty(MsgErr))
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(MsgErr);
                }
            }
        }
        #endregion

        #region BtnSearch_Click
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (AsocDoc.IsEnabled)
            {
                if (string.IsNullOrEmpty(objDoc.AsocDoc) || objDoc.AsocDocNum == 0)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE ESPECIFICAR EL NUMERO Y TIPO DE COMPROBANTE ASOCIADO");
                }
                else
                {
                    objDoc.AsocDocLet = string.IsNullOrEmpty(objDoc.AsocDocLet) ? objDoc.DocLet : objDoc.AsocDocLet;
                    objDoc.AsocDocPto = objDoc.AsocDocPto == 0 ? objDoc.DocPto : objDoc.AsocDocPto;
                    BrlERP.Afip.brFacElect oBiz = new BrlERP.Afip.brFacElect();
                    objDoc.AsocCbteTipo = oBiz.GetCbteTipo(objDoc.AsocFCE == null ? false : (bool)objDoc.AsocFCE, objDoc.AsocDocLet, objDoc.AsocDoc);
                    BrlERP.Deudores.brDocsInvoices oBrl = new BrlERP.Deudores.brDocsInvoices();
                    try
                    {
                        string CbteAsoc = objDoc.AsocDoc + objDoc.AsocDocLet + Edl256.Helper.StrZero(objDoc.AsocDocPto, 5) + Edl256.Helper.StrZero(objDoc.AsocDocNum, 8);
                        EdlERP.Deudores.cmInvoice obj = oBrl.GetAsocDoc(objDoc.AsocCbteTipo, objDoc.AsocDocPto, objDoc.AsocDocNum, Wpf256.bcApplication._UserLog);
                        string MsgErr = "";
                        if (obj.DocID == 0)
                            MsgErr = "NO SE ENCONTRO EL COMPROBANTE ASOCIADO " + CbteAsoc;
                        else
                        {
                            if (objDoc.CustomerID != obj.CustomerID)
                                MsgErr = "EL COMPROBANTE ASOCIADO " + CbteAsoc + " PERTENECE AL CLIENTE " + Environment.NewLine + Edl256.Helper.StrZero(obj.CustomerID, 5) + " " + obj.CustomerName;
                        }
                        if (string.IsNullOrEmpty(MsgErr))
                        {
                            objDoc.AsocDocID = obj.DocID;
                            objDoc.AsocCbteFch = obj.DocDate;
                            objDoc.AsocFCE = obj.FCE;
                            AsocDoc.IsEnabled = false;
                            AsocDocPto.IsEnabled = false;
                            AsocDocNum.IsEnabled = false;
                            AsocFCE.IsEnabled = false;
                        }
                        else
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning(MsgErr);
                            objDoc.AsocDocLet = "";
                            objDoc.AsocDocNum = 0;
                            objDoc.AsocDocID = 0;
                            objDoc.AsocCbteFch = new DateTime(2001, 01, 01);
                        }
                    }
                    catch (Exception ex)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowException(ex);
                    }
                }
            }
            else
            {
                AsocDoc.IsEnabled = true;
                AsocDocPto.IsEnabled = true;
                AsocDocNum.IsEnabled = true;
                AsocFCE.IsEnabled = true;
                objDoc.AsocDocID = 0;
                objDoc.AsocDocLet = "";
                objDoc.AsocCbteFch = new DateTime(2001, 01, 01);
            }
        }
        #endregion

        #region ConceptoValueChanged
        private void Concepto_ValueChanged(object sender, RoutedEventArgs e)
        {
            bool IsRequired = false;
            if (objDoc.Concepto > 1 & (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update))
            {
                IsRequired = true;
            }
            PerSerIni.cntIsRequired = IsRequired;
            PerSerEnd.cntIsRequired = IsRequired;
        }
        #endregion

        #region GetDocNum
        private void GetDocNum(EdlERP.Deudores.cmDocInvDocs objDoc, int IvaID)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (bcApplication.IvaID == 1)
                {
                    if (IvaID == 1 || IvaID == 2)
                    {
                        for (int i = 0; i < par.DocNums.Count; i++)
                        {
                            if (par.DocNums[i].DocLet == "A" & par.DocNums[i].Doc == objDoc.Doc)
                            {
                                objDoc.DocLet = par.DocNums[i].DocLet;
                                objDoc.Doc = par.DocNums[i].Doc;
                                objDoc.DocPto = par.DocNums[i].DocPto;
                                objDoc.DocNum = par.DocNums[i].DocNum;
                                objDoc.Cai = par.DocNums[i].Cai;
                                objDoc.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < par.DocNums.Count; i++)
                        {
                            if (par.DocNums[i].DocLet == "B" & par.DocNums[i].Doc == objDoc.Doc)
                            {
                                objDoc.DocLet = par.DocNums[i].DocLet;
                                objDoc.Doc = par.DocNums[i].Doc;
                                objDoc.DocPto = par.DocNums[i].DocPto;
                                objDoc.DocNum = par.DocNums[i].DocNum;
                                objDoc.Cai = par.DocNums[i].Cai;
                                objDoc.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < par.DocNums.Count; i++)
                    {
                        if (par.DocNums[i].DocLet == "C" & par.DocNums[i].Doc == objDoc.Doc)
                        {
                            objDoc.DocLet = par.DocNums[i].DocLet;
                            objDoc.Doc = par.DocNums[i].Doc;
                            objDoc.DocPto = par.DocNums[i].DocPto;
                            objDoc.DocNum = par.DocNums[i].DocNum;
                            objDoc.Cai = par.DocNums[i].Cai;
                            objDoc.CaiExp = par.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {

                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    objDoc.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    objDoc.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    objDoc.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    objDoc.AccDeuName = FacTipoID.oEntity.AccDeuName;
                    objDoc.UpdEntry();
                }
                objDoc.InvTypeID = FacTipoID.oEntity.InvTypeID;
                objDoc.FacItemID = FacTipoID.oEntity.FacItemID;
                objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
                objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                objDoc.PayTypeName = FacTipoID.oEntity.PayTypeName;
                objDoc.PayMethName = FacTipoID.oEntity.PayMethName;
                objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                objDoc.DiscDue = FacTipoID.oEntity.DiscDue;
                objDoc.DaysFin = FacTipoID.oEntity.DaysFin;
                objDoc.DiscFin = FacTipoID.oEntity.DiscFin;
                objDoc.DueDate = objDoc.DocDate.AddDays(FacTipoID.oEntity.DaysDue);
                objDoc.FinDate = objDoc.DocDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysDue : FacTipoID.oEntity.DaysFin);
                objDoc.SPersonID = FacTipoID.oEntity.SPersonID;
                objDoc.PerSale = FacTipoID.oEntity.PerSale;
                objDoc.PerPaid = FacTipoID.oEntity.PerPaid;
                InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                Concepto.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.ConceptoID, true);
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

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.SetTaxes(true);
                objDoc.UpdEntry();
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.Doc);
                    SetTaxes(objDoc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            if (_wsAfipFElect)
            {
                try
                {
                    if (objDoc.AsocDocNum == 0) objDoc.ResetAsocDoc();
                    if (String.IsNullOrEmpty(objDoc.Cai))
                    {
                        BrlERP.Afip.brFacElect oBrl = new BrlERP.Afip.brFacElect();
                        RetVal = oBrl.Autorizar(objDoc, _wsAfipParams, Wpf256.bcApplication.Service,
                            Wpf256.bcApplication.AfipTesting, Wpf256.bcApplication._UserLog);
                        oBrl = null;
                    }
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 20)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                objDoc.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region SetTaxes
        private void SetTaxes(EdlERP.Deudores.cmDocInvDocs objDoc)
        {
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(objDoc.FacTypeID == 0 ? 0 : objDoc.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).First();  //.Single();
            }

            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (objDoc.TaxBook != null)
                    objDoc.TaxBook.Clear();
                objDoc.Taxes = _Taxes;
            }
            else
            {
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
                        if (item.TaxID == itez.TaxID)
                        {
                            item.AmountGrav = itez.AmountGrav;
                            item.AmountTax = itez.AmountTax;
                        }
                    }
                }
                // agrega impuestos que fueron registrados pero que actualmente en la ficha del cliente se encuentran inactivos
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

        public override void Debug()
        {
        }
    }
}

