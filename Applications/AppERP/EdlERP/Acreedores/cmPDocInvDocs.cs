using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region dgInvDocDetail
    public class dgInvDocDetail : Edl256.dgDocDetail
    {
        #region Fields
        private int _taxid;
        private int _taxtypeid;
        private decimal _ivatasa;
        private string _description;
        private decimal _amount;
        private string _accountid;
        private string _accountname;
        #endregion

        #region Properties
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
        public string AccountName
        {
            get { return _accountname; }
            set { _accountname = value; RaisePropertyChanged("AccountName"); }
        }
        public int TaxID
        {
            get { return _taxid; }
            set { _taxid = value; RaisePropertyChanged("TaxID"); }
        }
        public int TaxTypeID
        {
            get { return _taxtypeid; }
            set { _taxtypeid = value; RaisePropertyChanged("TaxTypeID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set { _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        #endregion

        #region Validation Unique
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                RaisePropertyChanged("Description");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return Description.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgInvAdjDetail
    public class dgInvAdjDetail : Edl256.dgDocDetail
    {
        private string _doc;
        private DateTime _docdate;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpan;
        private string _note;
        private bool _selected;
 
        #region Properties
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountPay
        {
            get { return _amountpay; }
            set
            {
                _amountpay = value;
                RaisePropertyChanged("AmountPay");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountPan
        {
            get { return _amountpan; }
            set
            {
                _amountpan = value;
                RaisePropertyChanged("AmountPan");
                RaisePropertyChanged("AmountSal");
            }
        }
        public decimal AmountSal
        {
            get { return AmountDoc - AmountPay - AmountPan; }
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; RaisePropertyChanged("Selected"); }
        }
        #endregion
    }
    #endregion

    #region cmDocInvDocs
    public class cmDocInvDocs : cmInvoice
    {

        #region Detail
        public Edl256.FullObservableCollection<dgInvDocDetail> Detail = new Edl256.FullObservableCollection<dgInvDocDetail>();
        public cmDocInvDocs()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTotal");
        }
        #endregion

        #region SubTotales
        public decimal SumTotal
        {
            get
            {
                decimal RetVal = 0;
                subtotal = Amount - Detail.Where(x => x.TaxID != 0).Select(x => x.Amount).Sum();
                if (Edl256.Helper.ConvertToBool(InEdition))
                {
                    SetTaxes(Edl256.Helper.ConvertToBool(InEdition));
                    RetVal = (subtotal - AmountGrav) + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                }
                else
                {
                    RetVal = Amount;
                }
                return RetVal;
            }
        }
        #endregion

        #region SetTaxes
        public void SetTaxes(bool InEdition)
        {
            if (InEdition)
            {
                List<enTaxBook> oTaxIva = Detail.Where(x => x.IvaTasa > 0 & x.Amount > 0).Select(y => new EdlERP.enTaxBook
                {
                    TaxID = y.TaxID,
                    Tasa = y.IvaTasa,
                    AmountGrav = Math.Round(y.Amount * 100 / y.IvaTasa, 2),
                    AmountTax = y.Amount
                }).ToList();
                List<enTaxBook> oTaxVar = Detail.Where(x => x.IvaTasa == 0 & x.Amount > 0).Select(y => new EdlERP.enTaxBook
                {
                    TaxID = y.TaxID,
                    AmountGrav = subtotal,
                    AmountTax = y.Amount
                }).ToList();
                List<enTaxBook> oTaxes = new List<enTaxBook>();
                var TaxFull = oTaxIva.Union(oTaxVar).ToList();
                oTaxes.Clear();
                oTaxes.AddRange((from Col1 in TaxFull
                                 join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                                 select new EdlERP.enTaxBook
                                 {
                                     TaxID = Col1.TaxID,
                                     Tasa = Col1.Tasa,
                                     AmountTax = Col1.AmountTax,
                                     IsModified = Col1.IsModified,
                                     TaxName = Col2.ShortName,
                                     TaxTypeID = Col2.TaxTypeID,
                                     AmountGrav = Col1.AmountGrav,
                                     AccountID = Col2.AccountID,
                                     AccountName = Col2.AccountName,
                                     ShortName = Col2.ShortName,
                                 }).ToList());
                AmountGrav = AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountGrav).Sum();
                AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
                AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
                AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
                AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
                AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
                AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
                AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
                TaxBook = oTaxes;
            }
            else
            {
                if (TaxBook == null || TaxBook.Count == 0)
                {
                    TaxBook = Taxes.Select(y => new enTaxBook
                    {
                        TaxTypeID = y.TaxTypeID,
                        TaxID = y.TaxID,
                        Tasa = y.Tasa,
                        AccountID = y.AccountID,
                        AccountName = y.AccountName,
                        ShortName = y.ShortName
                    }).ToList();
                }
                List<EdlERP.Acreedores.dgInvDocDetail> oDetail = TaxBook.Select(y => new EdlERP.Acreedores.dgInvDocDetail
                {
                    TaxTypeID = y.TaxTypeID,
                    TaxID = y.TaxID,
                    IvaTasa = y.Tasa,
                    AccountID = y.AccountID,
                    AccountName = y.AccountName,
                    Description = y.ShortName.Trim().ToUpper() + (y.Tasa == 0 ? "" : " " + y.Tasa.ToString("N2", CultureInfo.InvariantCulture) + " %"),
                    Amount = y.AmountTax
                }).ToList();
                Detail.Clear();
                Detail.AddRange(oDetail);
            }
        }
        #endregion

        #region UpdEntry
        private decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Compras
                SubDiaID = 1;
                EntDate = RegDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (Doc != "" & Amount != 0 & TaxBook != null)
                {
                    SetEntry(Doc, Amount, Amount - TaxBook.Where(x => !String.IsNullOrEmpty(x.AccountID)).Sum(x => x.AmountTax), 0, TaxBook);
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            if (Detail != null) Detail.Clear();
            Entity = new EdlERP.cmCustomer();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
