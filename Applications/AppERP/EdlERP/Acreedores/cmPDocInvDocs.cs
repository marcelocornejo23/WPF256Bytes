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
        private int _ivatasaid;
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
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set {  _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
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
                    List<enTaxBook> oTaxIva = Detail.Where(x => x.IvaTasa > 0 & x.Amount > 0).Select(y => new EdlERP.enTaxBook
                    {
                        TaxID = y.TaxID,
                        IvaTasaID = y.IvaTasaID,
                        Tasa = y.IvaTasa,
                        AmountGrav = Math.Round(y.Amount * y.IvaTasa / 100, 2),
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
                                         IvaTasaID = Col1.IvaTasaID,
                                         AmountTax = Col1.AmountTax,
                                         IsModified = Col1.IsModified,
                                         TaxName = Col2.ShortName,
                                         TaxTypeID = Col2.TaxTypeID,
                                         AmountGrav = Col1.AmountGrav,
                                         AccountID = Col2.AccountID,
                                         AccountName = Col2.AccountName,
                                         ShortName = Col2.ShortName,
                                     }).ToList());
                    decimal AmountGrav= AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountGrav).Sum();
                    AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
                    AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
                    AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
                    AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
                    AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
                    AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
                    AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
                    TaxBook = oTaxes;
                    RetVal= (subtotal-AmountGrav) + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                }
                else
                {
                    RetVal = Amount;
                }
                return RetVal;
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
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (Doc != "" & Amount != 0 & TaxBook != null)
                {
                    SetEntry(Doc, Amount, Amount - TaxBook.Sum(x => x.AmountTax), TaxBook);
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
    }
    #endregion
}
