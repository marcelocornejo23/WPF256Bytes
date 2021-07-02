using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region dgInvDesCheck
    public class dgInvDesCheck : Edl256.dgDocDetail
    {
        private int _tbankid;
        private string _bankcityid;
        private int _bankid;
        private int _cityid;
        private int _currencyid;
        private int _custchecid;
        private int _customerid;
        private string _bankname;
        private string _cityname;
        private string _provcode;
        private string _checknum;
        private DateTime _checkdate;
        private int _ivatasaid;
        private decimal _ivatasa;
        private string _ivatasaname;
        private int _ivatypeid;
        private decimal _amount;
        private decimal _amountexp;

        #region Properties
        public string BankCityID
        {
            get { return _bankcityid; }
            set { _bankcityid = value; RaisePropertyChanged("BankCityID"); }
        }
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int CustChecID
        {
            get { return _custchecid; }
            set { _custchecid = value; RaisePropertyChanged("CustChecID"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set
            {
                _cityname = value;
                RaisePropertyChanged("CityName");
                RaisePropertyChanged("City");
            }
        }

        public string ProvCode
        {
            get { return _provcode; }
            set
            {
                _provcode = value;
                RaisePropertyChanged("ProvCode");
                RaisePropertyChanged("City");
            }
        }

        public string City
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvCode))
                    {
                        RetVal = RetVal + " (" + ProvCode.Trim() + ")";
                    }
                }
                return RetVal;
            }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set { _checknum = value; RaisePropertyChanged("CheckNum"); }
        }
        public DateTime CheckDate
        {
            get { return _checkdate; }
            set { _checkdate = value; RaisePropertyChanged("CheckDate"); }
        }
        public string IvaTasaName
        {
            get { return _ivatasaname; }
            set { _ivatasaname = value; RaisePropertyChanged("IvaTasaName"); }
        }
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set { _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
        }
        public int IvaTypeID
        {
            get { return _ivatypeid; }
            set { _ivatypeid = value; RaisePropertyChanged("IvaTypeID"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("Total");
            }
        }
        public decimal AmountExp
        {
            get { return _amountexp; }
            set
            {
                _amountexp = value;
                RaisePropertyChanged("AmountExp");
                RaisePropertyChanged("Total");
            }
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = Amount + AmountExp;
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }

        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CheckNum":
                    if (string.IsNullOrEmpty(CheckNum))
                        ErrorMsg = "DEBE INGRESAR EL CHEQUE";
                    break;
                case "CustomerID":
                    if(CustomerID==0)
                    {
                        ErrorMsg = "NO HA SELECCIONADO EL CLIENTE";
                    }
                    else
                    {
                        if (CustomerID != CustChecID & Amount > 0)
                            ErrorMsg = "ESTE CHEQUE PERTENECE AL CLIENTE: " + CustChecID.ToString();
                    }
                    break;
                case "Amount":
                    if (Amount==0)
                        ErrorMsg = "ESTE CHEQUE NO ESTA DISPONIBLE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmDocInvCheck
    public class cmDocInvCheck : cmDocInvoice
    {
        #region Detail
        new public Edl256.FullObservableCollection<dgInvDesCheck> Detail = new Edl256.FullObservableCollection<dgInvDesCheck>();
        public cmDocInvCheck()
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
                decimal subtotalexp= Detail.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.AmountExp - Math.Round(x.AmountExp * DiscountG / 100, 2)).Sum();
                subtotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
                AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.AmountExp - Math.Round(x.AmountExp * DiscountG / 100, 2)).Sum();
                if (AmountGrav > 0)
                    IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
                else IvaTasas = 0;
                // suma valores de los cheques
                AmountNGra = Detail.Select(x => x.Amount).Sum();
                if (Edl256.Helper.ConvertToBool(InEdition))
                {
                    List<enTaxBook> oTaxes = new List<enTaxBook>();
                    if (Taxes != null)
                    {
                        List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum) & x.IvaTasa != 0 & x.AmountExp>0).GroupBy(g => g.IvaTasa).
                        Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = IvaTaxID,
                            Tasa = y.First().IvaTasa,
                            AmountGrav = y.Sum(z => z.AmountExp - Math.Round(z.AmountExp * DiscountG / 100, 2)),
                            AmountTax = y.Sum(z => Math.Round((z.AmountExp - Math.Round(z.AmountExp * DiscountG / 100, 2)) * z.IvaTasa / 100, 2))
                        }).ToList();
                        // en consultas taxes tiene las tasas de iva por eso se vincula incluyendo la tasa
                        oTaxes = (from Col1 in TaxIva
                                  join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                                  select new EdlERP.enTaxBook
                                  {
                                      TaxID = Col1.TaxID,
                                      TaxName = Col2.ShortName,
                                      TaxTypeID = Col2.TaxTypeID,
                                      AmountGrav = Col1.AmountGrav,
                                      Tasa = Col1.Tasa,
                                      AmountTax = Col1.AmountTax,
                                      AccountID = Col2.AccountID,
                                      AccountName = Col2.AccountName,
                                      ShortName = Col2.ShortName
                                  }).ToList();
                        // en altas la tasa esta en cero por eso la consulta anterior falla y se vuelve a vincular sin incluir la tasa
                        if (oTaxes.Count == 0)
                        {
                            oTaxes = (from Col1 in TaxIva
                                      join Col2 in Taxes on Col1.TaxID equals Col2.TaxID
                                      select new EdlERP.enTaxBook
                                      {
                                          TaxID = Col1.TaxID,
                                          TaxName = Col2.ShortName,
                                          TaxTypeID = Col2.TaxTypeID,
                                          AmountGrav = Col1.AmountGrav,
                                          Tasa = Col1.Tasa,
                                          AmountTax = Col1.AmountTax,
                                          AccountID = Col2.AccountID,
                                          AccountName = Col2.AccountName,
                                          ShortName = Col2.ShortName
                                      }).ToList();
                        }

                        List<EdlERP.enTaxBook> TaxVar = Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = y.TaxID,
                            TaxTypeID = y.TaxTypeID,
                            AmountGrav = subtotalexp,
                            Tasa = y.Tasa,
                            AmountTax = Math.Round(subtotalexp * y.Tasa / 100, 2)
                        }).ToList();
                        oTaxes.AddRange((from Col1 in TaxVar
                                         join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                                         select new EdlERP.enTaxBook
                                         {
                                             TaxID = Col1.TaxID,
                                             TaxName = Col2.ShortName,
                                             TaxTypeID = Col2.TaxTypeID,
                                             AmountGrav = Col1.AmountGrav,
                                             Tasa = Col1.Tasa,
                                             AmountTax = Col1.AmountTax,
                                             AccountID = Col2.AccountID,
                                             AccountName = Col2.AccountName,
                                             ShortName = Col2.ShortName
                                         }).Where(x => x.AmountTax > 0).ToList());

                        AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
                        AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
                        AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
                        AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
                        AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
                        AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
                        AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
                    }
                    TaxBook = oTaxes;
                    Amount = subtotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                }
                else
                {
                    if (TaxBook != null & Detail != null)
                    {
                        List<EdlERP.enTaxBook> CalIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                        Select(y => new EdlERP.enTaxBook
                        {
                            Tasa = y.First().IvaTasa,
                            IvaTasaID = y.First().IvaTasaID,
                        }).ToList();
                        for (int i = 0; i < CalIva.Count; i++)
                        {
                            for (int j = 0; j < TaxBook.Count; j++)
                            {
                                if (TaxBook[j].TaxID == IvaTaxID &
                                    CalIva[i].Tasa == TaxBook[j].Tasa)
                                {
                                    TaxBook[j].IvaTasaID = CalIva[i].IvaTasaID;
                                    break;
                                }
                            }
                        }
                    }
                }
                ZumTotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Total).Sum();
                AmountDiscG = Math.Round(ZumTotal * DiscountG / 100, 2);
                SubTotal = ZumTotal - Math.Round(ZumTotal * DiscountG / 100, 2);
                return ZumTotal;
            }
        }
        #endregion

        #region UpdEntry
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                SubDiaID = 3;
                EntDate = DocDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
                if (Doc != "" & Amount != 0 & TaxBook != null)
                {
                    SetEntry(Doc, Amount, Amount - AmountNGra- TaxBook.Where(x => !String.IsNullOrEmpty(x.AccountID)).Sum(x => x.AmountTax), AmountNGra, TaxBook);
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

        #region ItemsList
        public override void ItemsList()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
            }
        }
        #endregion
    }
    #endregion
}
