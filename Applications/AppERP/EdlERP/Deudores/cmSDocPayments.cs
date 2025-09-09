using EdlERP.Finanzas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region dgDiscFinc
    public class dgDiscFinc : Edl256.dgDocDetail
    {
        private string _doc;
        private decimal _discfinc;
        private decimal _amountdoc;
        private decimal _amounttax;

        #region Properties
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountDto");
            }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountDto");
                RaisePropertyChanged("AmountDtx");
            }
        }
        public decimal AmountDto
        {
            get
            {
                return Math.Round(AmountDoc * DiscFinc / 100, 2);
            }
        }
        public decimal AmountTax
        {
            get { return _amounttax; }
            set
            {
                _amounttax = value;
                RaisePropertyChanged("AmountTax");
                RaisePropertyChanged("AmountDtx");
            }
        }
        public decimal AmountDtx
        {
            get
            {
                return Math.Round((AmountDoc - AmountTax) * DiscFinc / 100, 2);
            }
        }
        #endregion

        public int AsocCbteTipo;
        public int AsocDocPto;
        public int AsocDocNum;
        public DateTime AsocCbteFch;
    }
    #endregion
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        public override void Init()
        {
            DocTyp = "RE";
            DocLet = "X";
        }

        #region Fields
        private int _customerid;
        private string _customername;
        private int _custpayid;
        private string _custpayname;
        private DateTime _prvdate;
        private int _prvnum;
        private bool? _flagpay;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "EntityKey")]
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string CustPayName
        {
            get { return _custpayname; }
            set { _custpayname = value; RaisePropertyChanged("CustPayName"); }
        }
        public DateTime PrvDate
        {
            get { return _prvdate; }
            set { _prvdate = value; RaisePropertyChanged("PrvDate"); }
        }
        public int PrvNum
        {
            get { return _prvnum; }
            set { _prvnum = value; RaisePropertyChanged("PrvNum"); }
        }
        public bool? FlagPay
        {
            get { return _flagpay; }
            set { _flagpay = value; RaisePropertyChanged("FlagPay"); }
        }
        public int SCustInvID { get; set; }
        public int SInvTypeID { get; set; }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgDiscFinc> DiscFinc = new Edl256.FullObservableCollection<dgDiscFinc>();
        public cmDocInvDes NCFinc = new cmDocInvDes();
        public Edl256.FullObservableCollection<EdlERP.Finanzas.dgRetencionesAct> Retenciones = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgRetencionesAct>();
        public Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook> OtrosConceptos = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTaxesBook>();
        public cmDocPayments()
        {
            Entity = new EdlERP.cmCustomer();
            DiscFinc.CollectionChanged += DiscFinc_CollectionChanged;
            Retenciones.CollectionChanged += Retenciones_CollectionChanged;
            OtrosConceptos.CollectionChanged += OtrosConceptos_CollectionChanged;
        }

        private void DiscFinc_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDto");
        }
        private void Retenciones_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumRetActTot");
            RetencionesRaise();
            TaxesBookRaise();

        }
        private void OtrosConceptos_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumOConcepTot");
            OtrosConceptosRaise();
            TaxesBookRaise();
        }
        #endregion

        #region RetencionesOtrosConceptos
        public void SetRetencionesOtrosConceptos()
        {
            OtrosConceptos.Clear();
            foreach (Finanzas.dgTaxesBook item in TaxesBook.Where(x => x.TaxTypeID != 9 & x.TaxTypeID != 10).ToList())
            {
                OtrosConceptos.Add(new Finanzas.dgTaxesBook()
                {
                    AccountID = item.AccountID,
                    AccountName = item.AccountName,
                    Amount = item.Amount,
                    AmountGrav = item.AmountGrav,
                    Coeficiente = item.Coeficiente,
                    DocID = item.DocID,
                    ShortName = item.ShortName,
                    TaxID = item.TaxID,
                    TaxName = item.TaxName,
                    TaxTypeID = item.TaxTypeID
                });
            }
            if (TaxesBook.Count > 0)
            {
                List<EdlERP.Finanzas.dgRetencionesAct> RetAct = new List<Finanzas.dgRetencionesAct>();
                RetAct.AddRange(Retenciones);
                Retenciones.Clear();
                foreach (EdlERP.Finanzas.dgTaxesBook item in TaxesBook.Where(x => x.TaxTypeID == 9 || x.TaxTypeID == 10).ToList())
                {
                    bool additem = false;
                    foreach (EdlERP.Finanzas.dgRetencionesAct iter in RetAct.Where(x => x.TaxID == item.TaxID))
                    {
                        Retenciones.Add(new EdlERP.Finanzas.dgRetencionesAct()
                        {
                            AccountID = item.AccountID,
                            AccountName = item.AccountName,
                            Amount = iter.Amount,
                            AmountGrav = iter.AmountGrav,
                            Coeficiente = iter.Coeficiente,
                            DocID = item.DocID,
                            Cuit = Cuit,
                            ShortName = item.ShortName,
                            Tasa = item.Tasa,
                            TaxID = item.TaxID,
                            TaxName = item.TaxName,
                            TaxTypeID = item.TaxTypeID,
                            DocPto = iter.DocPto,
                            DocNum = iter.DocNum
                        });
                        additem = true;
                    }
                    if (!additem)
                    {
                        Retenciones.Add(new EdlERP.Finanzas.dgRetencionesAct()
                        {
                            AccountID = item.AccountID,
                            AccountName = item.AccountName,
                            Amount = 0,
                            AmountGrav = 0,
                            Coeficiente = 0,
                            DocID = item.DocID,
                            Cuit = Cuit,
                            ShortName = item.ShortName,
                            Tasa = item.Tasa,
                            TaxID = item.TaxID,
                            TaxName = item.TaxName,
                            TaxTypeID = item.TaxTypeID,
                            DocPto = 0,
                            DocNum = ""
                        });
                    }
                }
            }
        }
        private void RetencionesRaise()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                foreach (EdlERP.Finanzas.dgTaxesBook itex in TaxesBook)
                {
                    if (itex.TaxTypeID == 9 || itex.TaxTypeID == 10)
                    {
                        itex.AmountGrav = 0;
                        itex.AmountTax = 0;
                        itex.Amount = 0;
                    }
                }
                foreach (EdlERP.Finanzas.dgRetencionesAct item in Retenciones)
                {
                    foreach (EdlERP.Finanzas.dgTaxesBook itex in TaxesBook)
                    {
                        if (item.TaxID == itex.TaxID)
                        {
                            itex.AmountGrav += item.AmountGrav;
                            itex.AmountTax += item.Amount;
                            itex.Amount += item.Amount;
                        }
                    }
                }
            }
        }
        public void OtrosConceptosRaise()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                foreach (EdlERP.Finanzas.dgTaxesBook item in OtrosConceptos)
                {
                    foreach (EdlERP.Finanzas.dgTaxesBook itex in TaxesBook)
                    {
                        if (item.TaxID == itex.TaxID)
                        {
                            itex.AmountGrav = item.AmountGrav;
                            itex.AmountTax = item.Amount;
                            itex.Amount = item.Amount;
                        }
                    }
                }
            }
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDto
        {
            get { return DiscFinc.Select(x => x.AmountDto).Sum(); }
        }
        public decimal SumRetActTot
        {
            get { return Retenciones.Select(x => x.Amount).Sum(); }
        }
        public decimal SumOConcepTot
        {
            get { return OtrosConceptos.Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
            if (AccRel != null) AccRel.Clear();
            if (DiscFinc != null) DiscFinc.Clear();
            if (Retenciones != null) Retenciones.Clear();
            if (OtrosConceptos != null) OtrosConceptos.Clear();
        }
        #endregion

        #region DuplicateItemList
        public override void DuplicateItemList(Edl256.dgRow oRow)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgRetencionesAct":
                    EdlERP.Finanzas.dgRetencionesAct obj = new EdlERP.Finanzas.dgRetencionesAct();
                    Edl256.InpcHelper.CopyObject((EdlERP.Finanzas.dgRetencionesAct)oRow, obj);
                    obj.DocID = 0;
                    obj.DocPto = 0;
                    obj.DocNum = "";
                    obj.Amount = 0;
                    Retenciones.Add(obj);
                    break;
            }
        }
        #endregion

        #region SetTotal
        public override void SetTotal()
        {
            SetDiscFinc();
            AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
            Amount = SumChecTTot + SumTranTTot + SumTaxesTot + SumCashsTot;
            AmountDif = (Amount + SumAmountDto) - Invoices.Sum(x => x.AmountPag);
            UpdEntry();
            SetAccRel();
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Financiero
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
                if (DocTyp != "")
                {
                    if (Amount != 0)
                        SetEntry(DocTyp, Amount, 0, 0, null, ValEntry());
                    else
                    {
                        EntriesDetail.Clear();
                    }
                }
            }
        }
        #endregion

        #region SetDiscFinc
        private void SetDiscFinc()
        {
            DiscFinc.Clear();
            foreach (EdlERP.Finanzas.dgInvoices item in Invoices)
            {
                if (item.ApplyDisc)
                {
                    DiscFinc.Add(new dgDiscFinc()
                    {
                        DocID = item.DocID,
                        Doc = item.Doc,
                        AmountDoc = item.AmountDoc,
                        DiscFinc = item.DiscFinc,
                        AmountTax = item.AmountTax,
                        AsocCbteFch = item.DocDate,
                        AsocDocPto = Convert.ToInt32(item.Doc.Substring(3, 5)),
                        AsocDocNum = Convert.ToInt32(item.Doc.Substring(8, 8)),
                        AsocCbteTipo = item.CbteTipo
                    });
                }
            }
        }
        #endregion

        #region SetNCFinc
        public void SetNCFinc()
        {
            EdlERP.cmCustomer oEntity = (EdlERP.cmCustomer)Entity;
            NCFinc.AccAcrID = AccAcrID;
            NCFinc.AccAcrName = AccAcrName;
            NCFinc.AccDeuID = AccDeuID;
            NCFinc.AccDeuName = AccDeuName;
            NCFinc.CustomerID = CustomerID;
            NCFinc.CustomerName = CustomerName;
            NCFinc.CustPayID = CustPayID;
            NCFinc.Cuit = oEntity.Cuit;
            NCFinc.IvaID = oEntity.IvaID;
            NCFinc.IvaName = oEntity.IvaName;
            NCFinc.PayTypeID = PayTypeID;
            NCFinc.PayTypeName = PayTypeName;
            NCFinc.Address = oEntity.Address;
            NCFinc.CityName = oEntity.CityName;
            NCFinc.PostalCode = oEntity.PostalCode;
            NCFinc.ProvCode = oEntity.ProvCode;
            NCFinc.ProvinceName = oEntity.ProvinceName;
            NCFinc.ProvCode = oEntity.ProvCode;
            NCFinc.Gln = "";
            NCFinc.Note = "";
            NCFinc.NoteFooter = "";
            NCFinc.NoteHeader = "";
            NCFinc.ObsAdicionales1 = "";
            NCFinc.ObsAdicionales2 = "";
            NCFinc.ObsAdicionales3 = "";
            NCFinc.ObsAdicionales4 = "";
            NCFinc.ObsAdicionales5 = "";
            NCFinc.ObsAdicionales6 = "";
            NCFinc.InEdition = true;
            NCFinc.IsGenByCode = true;
            NCFinc.Detail.Clear();
            int index = 0;
            foreach (dgDiscFinc item in DiscFinc)
            {
                if (NCFinc.AsocDocNum == 0)
                {
                    NCFinc.AsocCbteFch = item.AsocCbteFch;
                    NCFinc.AsocCbteTipo = item.AsocCbteTipo;
                    NCFinc.AsocDocPto = item.AsocDocPto;
                    NCFinc.AsocDocNum = item.AsocDocNum;
                }
                NCFinc.CbtesAsoc.Add(new enCbteAsoc()
                {
                    CbteTipo = item.AsocCbteTipo,
                    DocPto = item.AsocDocPto,
                    DocNum = item.AsocDocNum,
                    CbteFch = item.AsocCbteFch
                });
                index++;
                NCFinc.Detail.Add(new dgInvDesDetail()
                {
                    Item = index,
                    Description = Math.Round(item.DiscFinc, 0).ToString().Trim() + " % DTO SOBRE " + item.Doc,
                    Price = item.AmountDtx,
                    Quantity = 1
                });
            }
            NCFinc.CalTotal();
            if (NCFinc.Amount != SumAmountDto)
            {
                if (SumAmountDto - NCFinc.Amount < 1 & NCFinc.Detail.Count > 0)
                {
                    NCFinc.Detail[0].Price += SumAmountDto - NCFinc.Amount;
                }
                else
                {
                    index++;
                    NCFinc.Detail.Add(new dgInvDesDetail()
                    {
                        Item = index,
                        Description = "AJUSTE POR DIFERENCIA DE CALCULO",
                        Price = SumAmountDto - NCFinc.Amount,
                        Quantity = 1
                    });
                }
            }
            NCFinc.CalTotal();
        }
        #endregion

        #region SetNCFincAccRel
        public void SetNCFincAccRel()
        {
            foreach (EdlERP.Finanzas.dgInvoices item in Invoices)
            {
                if (item.AmountPag > 0 & item.ApplyDisc)
                {
                    AccRel.Add(new EdlERP.Finanzas.enAccRel
                    {
                        DocIDD = item.DocID,
                        DocD = item.Doc,
                        DocIDC = NCFinc.DocID,
                        DocC = NCFinc.DocFull,
                        Amount = item.AmountDto
                    });
                }
            }
        }
        #endregion

        #region ReportFileName
        public override string ReportFileName()
        {
            return DocTyp + "_" + Edl256.Helper.StrZero(DocPto, 5) + "_" + Edl256.Helper.StrZero(DocNum, 8);
        }
        #endregion
    }
}

