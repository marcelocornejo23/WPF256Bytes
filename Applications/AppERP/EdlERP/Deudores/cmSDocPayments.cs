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
                return Math.Round((AmountDoc-AmountTax) * DiscFinc / 100, 2);
            }
        }
        #endregion
    }
    #endregion
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _customerid;
        private string _customername;
        private int _custpayid;
        private DateTime _prvdate;
        private int _prvnum;
        private int _paytypeid;
        private string _paytypename;
        #endregion

        #region Properties
        public string Cuit;
        public int IvaID;
        public string IvaName;
        public string Address;
        public string CityName;
        public string PostalCode;
        public string ProvinceName;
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
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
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
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }

        public int SCustInvID { get; set; }
        public int SInvTypeID { get; set; }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgDiscFinc> DiscFinc = new Edl256.FullObservableCollection<dgDiscFinc>();
        public cmDocInvDes NCFinc = new cmDocInvDes();
        public cmDocPayments()
        {
            Entity = new EdlERP.cmCustomer();
            DiscFinc.CollectionChanged += DiscFinc_CollectionChanged;
        }

        private void DiscFinc_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDto");
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDto
        {
            get { return DiscFinc.Select(x => x.AmountDto).Sum(); }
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
        }
        #endregion

        #region SetTotal
        public override void SetTotal()
        {
            SetDiscFinc();
            AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
            Amount = SumChecTTot + SumTranTTot + SumTaxesTot + SumCashsTot;
            decimal toto = Invoices.Sum(x => x.AmountPag);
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
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, Amount, 0, null, ValEntry());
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
                if(item.ApplyDisc)
                {
                    DiscFinc.Add(new dgDiscFinc()
                    {
                        DocID = item.DocID,
                        Doc = item.Doc,
                        AmountDoc=item.AmountDoc,
                        DiscFinc=item.DiscFinc,
                        AmountTax=item.AmountTax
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
            NCFinc.ProvinceID = oEntity.ProvinceID;
            NCFinc.ProvinceName = oEntity.ProvinceName;
            NCFinc.ProvinceID = oEntity.ProvinceID;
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
            if(NCFinc.Amount!=SumAmountDto)
            {
                if (SumAmountDto- NCFinc.Amount<1 & NCFinc.Detail.Count>0)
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
    }
}

