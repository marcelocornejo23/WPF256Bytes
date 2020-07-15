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
        private bool _wsAfipFElect = false;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        public cnDocsSInvDocs()
        {
            _IsCnDocs = true;
            EdlERP.Deudores.cmDocInvDocs def = new EdlERP.Deudores.cmDocInvDocs();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocInvDocs();
            _oBrl = new BrlERP.Deudores.brDocsInvDocs();
            InitializeComponent();
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            _wsAfipFElect = par.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
            EdlERP.Deudores.cmDocInvDocs def = new EdlERP.Deudores.cmDocInvDocs();
            def.DocTypeID = 0;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.IvaTaxID = par.IvaTaxIDSal;
                def.Doc = "FC";
                def.DocDate = DateTime.Now;
                def.ExpDate = DateTime.Now;
                def.DocTypeID = 1;
                GetDocNum(def, 1);
            }
            _oDefContext = def;
            _oNewContext = def;
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmCustomer)obj.Entity);
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            obj.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                ParEntity(oCustomer);
            }
            else
            {
                FacTipoID.UpdList(obj.CustomerID, true, false);
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (oEntity.Name != null)
            {
                obj.CustomerID = oEntity.CustomerID;
                obj.CustomerName = oEntity.Name;
                obj.CustPayID = oEntity.CustomerID;
                obj.AccDeuID = oEntity.AccDeuID;
                obj.AccDeuName = oEntity.AccDeuName;
                obj.AccAcrID = oEntity.AccAcrID;
                obj.AccAcrName = oEntity.AccAcrName;
                obj.Note = oEntity.NoteInv;
                obj.Cuit = oEntity.Cuit;
                obj.IvaID = oEntity.IvaID;
                obj.Address = oEntity.Address;
                obj.CityName = oEntity.CityName;
                obj.PostalCode = oEntity.PostalCode;
                obj.ProvinceName = oEntity.ProvinceName;
                obj.IvaName = oEntity.IvaName;
                _CustIvaID = oEntity.IvaID;
                GetDocNum(obj, oEntity.IvaID);
            }
            FacTipoID.UpdList(obj.CustomerID, true, true);
            #region Impuestos
            if (obj.CustomerID != 0)
            {
                SetTaxes(obj);
            }
            #endregion
        }
        #endregion

        #region DocValueChanged
        private void Doc_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            GetDocNum(obj, _CustIvaID);
        }
        #endregion

        #region ConceptoValueChanged
        private void Concepto_ValueChanged(object sender, RoutedEventArgs e)
        {
            bool IsRequired = false;
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (obj.Concepto > 1 & (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update))
            {
                IsRequired = true;
            }
            PerSerIni.cntIsRequired = IsRequired;
            PerSerEnd.cntIsRequired = IsRequired;
        }
        #endregion

        #region GetDocNum
        private void GetDocNum(EdlERP.Deudores.cmDocInvDocs obj, int IvaID)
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
                            if (par.DocNums[i].DocLet == "A" & par.DocNums[i].Doc == obj.Doc)
                            {
                                obj.DocLet = par.DocNums[i].DocLet;
                                obj.Doc = par.DocNums[i].Doc;
                                obj.DocPto = par.DocNums[i].DocPto;
                                obj.DocNum = par.DocNums[i].DocNum;
                                obj.Cai = par.DocNums[i].Cai;
                                obj.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < par.DocNums.Count; i++)
                        {
                            if (par.DocNums[i].DocLet == "B" & par.DocNums[i].Doc == obj.Doc)
                            {
                                obj.DocLet = par.DocNums[i].DocLet;
                                obj.Doc = par.DocNums[i].Doc;
                                obj.DocPto = par.DocNums[i].DocPto;
                                obj.DocNum = par.DocNums[i].DocNum;
                                obj.Cai = par.DocNums[i].Cai;
                                obj.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < par.DocNums.Count; i++)
                    {
                        if (par.DocNums[i].DocLet == "C" & par.DocNums[i].Doc == obj.Doc)
                        {
                            obj.DocLet = par.DocNums[i].DocLet;
                            obj.Doc = par.DocNums[i].Doc;
                            obj.DocPto = par.DocNums[i].DocPto;
                            obj.DocNum = par.DocNums[i].DocNum;
                            obj.Cai = par.DocNums[i].Cai;
                            obj.CaiExp = par.DocNums[i].CaiExp;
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
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {

                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    obj.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    obj.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    obj.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    obj.AccDeuName = FacTipoID.oEntity.AccDeuName;

                    obj.DiscountG = FacTipoID.oEntity.DiscountG;
                    obj.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    obj.PayMethID = FacTipoID.oEntity.PayMethID;
                    obj.PayTypeName = FacTipoID.oEntity.PayTypeName;
                    obj.PayMethName = FacTipoID.oEntity.PayMethName;
                    obj.DaysVal = FacTipoID.oEntity.DaysVal;
                    obj.DaysExp = FacTipoID.oEntity.DaysExp;
                    obj.DiscExp = FacTipoID.oEntity.DiscExp;
                    obj.DaysFin = FacTipoID.oEntity.DaysFin;
                    obj.DiscFin = FacTipoID.oEntity.DiscFin;
                    obj.ExpDate = obj.DocDate.AddDays(FacTipoID.oEntity.DaysExp);
                    obj.FinDate = obj.DocDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysExp : FacTipoID.oEntity.DaysFin);
                    obj.SPersonID = FacTipoID.oEntity.SPersonID;
                    obj.PerSale = FacTipoID.oEntity.PerSale;
                    obj.PerPaid = FacTipoID.oEntity.PerPaid;

                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    Concepto.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.ConceptoID, true);
                    obj.UpdEntry();
                }
            }
            else
            {
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.SetTaxes(true);
                obj.UpdEntry();
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.Doc);
                    SetTaxes(obj);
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
                    EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;

                    BrlERP.Deudores.brAfipFElect oBrl = new BrlERP.Deudores.brAfipFElect();
                    obj.CbteTipo = oBrl.GetCbteTipo(obj.FCE == null ? false : (bool)obj.FCE, obj.DocLet, obj.Doc);
                    oBrl = null;

                    //AQUI SE CARGAN LOS DATOS DE UNA FACTURA AUTORIZADA//
                    //obj.Cai = "69419007632803";
                    //obj.CaiExp = obj.DocDate.AddDays(10);
                    //obj.CbteTipo = 6;
                    //////////////////////////////////////////////////////
                    if (String.IsNullOrEmpty(obj.Cai))
                    {
                        BrlERP.Deudores.brAfipFElect oBiz = new BrlERP.Deudores.brAfipFElect();
                        RetVal = oBiz.GetCae(obj, Wpf256.bcApplication._UserLog);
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
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        #region SetTaxes
        private void SetTaxes(EdlERP.Deudores.cmDocInvDocs obj)
        {
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
            }

            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (obj.TaxBook != null)
                    obj.TaxBook.Clear();
                obj.Taxes = _Taxes;
            }
            else
            {
                List<EdlERP.enTaxBook> _TaxBook = new List<EdlERP.enTaxBook>();
                _TaxBook.AddRange(obj.TaxBook);
                obj.TaxBook.Clear();
                obj.TaxBook = _Taxes.Select(y => new EdlERP.enTaxBook
                {
                    TaxTypeID = y.TaxTypeID,
                    TaxID = y.TaxID,
                    Tasa = y.Tasa,
                    AccountID = y.AccountID,
                    AccountName = y.AccountName,
                    ShortName = y.ShortName
                }).ToList();
                foreach (EdlERP.enTaxBook item in obj.TaxBook)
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
                    foreach (EdlERP.enTaxBook itez in obj.TaxBook)
                    {
                        if (item.TaxID == itez.TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        obj.TaxBook.Add(new EdlERP.enTaxBook()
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
            obj.SetTaxes(false);
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Deudores.cmDocInvDocs obj = (EdlERP.Deudores.cmDocInvDocs)_oEntContext;
        }
    }
}

