using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region dgInvoiceDetail
    public class dgInvoiceDetail : EdlDRO.dgProdStoDetail
    {
        #region Fields
        private int _disid;
        private int _ordid;
        private string _note;
        private string _destyp;
        private int _desid;
        private int _quantity;
        private int _rempto;
        private int _remnum;
        private DateTime _remdate;
        #endregion

        #region Properties
        public int DisID
        {
            get { return _disid; }
            set
            {
                _disid = value;
                RaisePropertyChanged("DisID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int OrdID
        {
            get { return _ordid; }
            set
            {
                _ordid = value;
                RaisePropertyChanged("OrdID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string DesTyp
        {
            get { return _destyp; }
            set { _destyp = value; RaisePropertyChanged("DesTyp"); }
        }
        public int DesID
        {
            get { return _desid; }
            set { _desid = value; RaisePropertyChanged("DesID"); }
        }
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("Total");
            }
        }
        public virtual void UpdTotPrice()
        {
            RaisePropertyChanged("Total");
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = IsTotalPrice ? Math.Round(Price * Quantity, DecPrice) : Math.Round(UnitPrice * Quantity, DecPrice);
                return RetVal;
            }
        }

        public int RemPto
        {
            get { return _rempto; }
            set
            {
                _rempto = value;
                RaisePropertyChanged("RemPto");
                RaisePropertyChanged("RemDesc");
            }
        }
        public int RemNum
        {
            get { return _remnum; }
            set
            {
                _remnum = value;
                RaisePropertyChanged("RemNum");
                RaisePropertyChanged("RemDesc");
            }
        }
        public DateTime RemDate
        {
            get { return _remdate; }
            set
            {
                _remdate = value;
                RaisePropertyChanged("RemDate");
                RaisePropertyChanged("RemDesc");
            }
        }
        public string RemDesc
        {
            get
            {
                string RetVal = RemNum == 0 ? "" : "RVX" + Edl256.Helper.StrZero(RemPto, 5) + Edl256.Helper.StrZero(RemNum, 8) + Edl256.Helper.DateToDDMMYY(RemDate);
                return RetVal;
            }
        }
        #endregion

        #region Precio
        public bool IsTotalPrice;
        private string _costtype;
        private string _pricetype;
        private bool _pricecost;
        private bool _priceunit;
        private int _decprice;
        private decimal _unitprice;
        private decimal _unidprice;
        private decimal _unixprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        private decimal _unidpcost;
        private decimal _unixpcost;
        private decimal _putil;
        private decimal _price;
        private decimal _priceunid;
        private decimal _priceunix;
        private decimal _averagecost;
        private bool _pbase;

        public string CostType
        {
            get { return _costtype; }
            set { _costtype = value; RaisePropertyChanged("CostType"); }
        }
        public string PriceType
        {
            get { return _pricetype; }
            set { _pricetype = value; RaisePropertyChanged("PriceType"); }
        }
        private DateTime _unitpcostdate;
        public DateTime UnitPCostDate
        {
            get { return _unitpcostdate; }
            set { _unitpcostdate = value; RaisePropertyChanged("UnitPCostDate"); }
        }
        private DateTime _unitpricedate;
        public DateTime UnitPriceDate
        {
            get { return _unitpricedate; }
            set { _unitpricedate = value; RaisePropertyChanged("UnitPriceDate"); }
        }
        public bool PriceCost
        {
            get { return _pricecost; }
            set
            {
                _pricecost = value;
                RaisePropertyChanged("PriceCost");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
            }
        }
        public bool PriceUnit
        {
            get { return _priceunit; }
            set
            {
                _priceunit = value;
                RaisePropertyChanged("PriceUnit");
                //UpdTotUnid();
            }
        }

        public string FlagUnd
        {
            get
            {
                return PriceUnit ? "gray" : "";
            }
        }
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set { _unitprice = value; RaisePropertyChanged("UnitPrice"); }
        }
        public decimal UnidPrice
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPrice / Units, DecPrice);
                _unidprice = RetVal;
                return RetVal;
            }
            set
            {
                _unidprice = value;
                _unitprice = Math.Round(_unidprice * Units, DecPrice);
                RaisePropertyChanged("UnidPrice");
                RaisePropertyChanged("UnitPrice");
            }
        }

        public decimal UnixPrice
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = PriceUnit ? Math.Round(UnitPrice / Units, DecPrice) : UnitPrice;
                _unixprice = RetVal;
                return RetVal;
            }
            set
            {
                _unixprice = value;
                _unitprice = PriceUnit ? Math.Round(_unixprice * Units, DecPrice) : _unixprice;
                _unidprice = PriceUnit ? Math.Round(_unixprice / Units, DecPrice) : _unixprice;
                RaisePropertyChanged("UnixPrice");
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("UnidPrice");
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                _putil = UnitPCost > 0 ? (100 * Price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("PUtil");
                UpdTotPrice();
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                _putil = UnitPCost > 0 ? (100 * Price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("PUtil");
                UpdTotPrice();
            }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set
            {
                _decprice = value;
                RaisePropertyChanged("DecPrice");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                UpdTotPrice();
            }
        }
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set
            {
                _unitpcost = value;
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("UnidPCost");
                UpdTotPrice();
            }
        }
        public decimal UnidPCost
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPCost / Units, DecPrice);
                _unidpcost = RetVal;
                return RetVal;
            }
            set
            {
                _unidpcost = value;
                _unitpcost = Math.Round(_unidpcost * Units, DecPrice);
                RaisePropertyChanged("UnidPCost");
                RaisePropertyChanged("UnitPCost");
            }
        }

        public decimal UnixPCost
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = PriceUnit ? Math.Round(UnitPCost / Units, DecPrice) : UnitPCost;
                _unixpcost = RetVal;
                return RetVal;
            }
            set
            {
                _unixpcost = value;
                _unitpcost = PriceUnit ? Math.Round(_unixpcost * Units, DecPrice) : _unixpcost;
                _unidpcost = PriceUnit ? Math.Round(_unixpcost / Units, DecPrice) : _unixpcost;
                RaisePropertyChanged("UnixPCost");
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("UnidPCost");
            }
        }
        public decimal PUtil
        {
            get { return _putil; }
            set
            {
                _putil = value;
                RaisePropertyChanged("PUtil");
                Price = Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                PriceUnid = Units > 0 ? Math.Round(Price / Units, DecPrice) : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                if (_disc1 == 0)
                {
                    _disc1 = UnitPrice > 0 ? Math.Round(((100 * Price / UnitPrice) - 100) * -1, 7) : 0;
                    _disc2 = 0;
                    RaisePropertyChanged("Disc1");
                    RaisePropertyChanged("Disc2");
                }
                UpdTotPrice();
            }
        }
        public decimal Price
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                }
                return RetVal;
            }
            set
            {
                _price = value;
                if (_disc1 == 0)
                {
                    _disc1 = UnitPrice > 0 ? Math.Round(((100 * _price / UnitPrice) - 100) * -1, 7) : 0;
                    _disc2 = 0;
                    RaisePropertyChanged("Disc1");
                    RaisePropertyChanged("Disc2");
                }
                _priceunid = Units > 0 ? Math.Round(_price / Units, DecPrice) : 0;
                _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");

            }
        }

        public decimal PriceUnid
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice);
                }
                _priceunid = RetVal;
                return RetVal;
            }
            set
            {
                _priceunid = value;
                if (_disc1 == 0)
                {
                    _disc1 = UnidPrice > 0 ? ((100 * _priceunid / UnidPrice) - 100) * -1 : 0;
                    _disc2 = 0;
                    RaisePropertyChanged("Disc1");
                    RaisePropertyChanged("Disc2");
                }
                _price = Units > 0 ? Math.Round(_priceunid * Units, DecPrice) : 0;
                _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");
            }
        }

        public decimal PriceUnix
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = PriceUnit ? Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PUtil, DecPrice) :
                        Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = PriceUnit ? Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice) :
                        Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                }
                return RetVal;
            }
            set
            {
                _priceunix = value;
                if (PriceUnit)
                {
                    _priceunid = value;
                    if (_disc1 == 0)
                    {
                        _disc1 = UnidPrice > 0 ? ((100 * _priceunid / UnidPrice) - 100) * -1 : 0;
                        _disc2 = 0;
                    }
                    _price = Units > 0 ? Math.Round(_priceunid * Units, DecPrice) : 0;
                    _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                }
                else
                {
                    _price = value;
                    if (_disc1 == 0)
                    {
                        _disc1 = UnitPrice > 0 ? ((100 * _price / UnitPrice) - 100) * -1 : 0;
                        _disc2 = 0;
                    }
                    _priceunid = Units > 0 ? Math.Round(_price / Units, DecPrice) : 0;
                    _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                }
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");
                RaisePropertyChanged("PriceUnix");
            }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }

        public bool PBase
        {
            get { return _pbase; }
            set { _pbase = value; RaisePropertyChanged("PBase"); }
        }


        public void UpdTotUnid()
        {
            PUtil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
            RaisePropertyChanged("PUtil");
            RaisePropertyChanged("Units");
            RaisePropertyChanged("PriceUnit");

            RaisePropertyChanged("UnixPrice");
            RaisePropertyChanged("UnixPCost");

            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("FlagUnd");
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DisID.ToString() + "*" + OrdID.ToString() + "*" +
                    ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + 
                    UnitPrice.ToString() + "*" + Disc1.ToString() + "*" + Disc2.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmInvoice
    //public class cmInvoice : EdlERP.Acreedores.cmInvoice
    public class cmInvoice : EdlERP.Acreedores.cmDocInvDocs
    {
        #region Fields
        private int _stockid;
        private int _templateid;
        private int _agentid;
        #endregion

        #region Properties
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string AgentName;
        public string AgentCityName;
        public string AgentProvCode;
        public string AgentAddress;
        public string AgentPostalCode;
        public string AgentCuit;
        public string AgentGln;
        #endregion
    }
    #endregion

    #region rgDocInvoice
    public class rgDocInvoice : cmInvoice
    {
        public bool IsTotalPrice;

        #region SubTotales
        public decimal ZumTotal;
        public decimal AmountDisc1;
        public decimal AmountDisc2;
        public decimal AmountDiscG;
        public decimal SubTotal;
        #endregion

        private string _remito;
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }

        public Edl256.FullObservableCollection<dgInvoiceDetail> Detail = new Edl256.FullObservableCollection<dgInvoiceDetail>();

        #region SubTotales
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Total
        public void SetTotal()
        {
            //subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            //subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            //AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            //if (AmountGrav > 0)
            //    IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            //else IvaTasas = 0;
            //AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();

            //if (Edl256.Helper.ConvertToBool(InEdition))
            //{
            //    List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
            //    if (Taxes != null)
            //    {
            //        List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
            //        Select(y => new EdlERP.enTaxBook
            //        {
            //            TaxID = IvaTaxID,
            //            Tasa = y.First().IvaTasa,
            //            AmountGrav = y.Sum(z => Math.Round(z.Total - Math.Round(z.Total * z.Disc1 / 100, 2) -
            //                    (z.Total - Math.Round(z.Total * z.Disc1 / 100, 2)) * z.Disc2 / 100, 2)),
            //            AmountTax = y.Sum(z => Math.Round((Math.Round(z.Total - Math.Round(z.Total * z.Disc1 / 100, 2) -
            //                    (z.Total - Math.Round(z.Total * z.Disc1 / 100, 2)) * z.Disc2 / 100, 2)) * z.IvaTasa / 100, 2))
            //        }).ToList();
            //        // en consultas taxes tiene las tasas de iva por eso se vincula incluyendo la tasa
            //        oTaxes = (from Col1 in TaxIva
            //                  join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
            //                  select new EdlERP.enTaxBook
            //                  {
            //                      TaxID = Col1.TaxID,
            //                      TaxName = Col2.ShortName,
            //                      TaxTypeID = Col2.TaxTypeID,
            //                      AmountGrav = Col1.AmountGrav,
            //                      Tasa = Col1.Tasa,
            //                      AmountTax = Col1.AmountTax,
            //                      AccountID = Col2.AccountID,
            //                      AccountName = Col2.AccountName,
            //                      ShortName = Col2.ShortName
            //                  }).ToList();
            //        // en altas la tasa esta en cero por eso la consulta anterior falla y se vuelve a vincular sin incluir la tasa
            //        if (oTaxes.Count == 0)
            //        {
            //            oTaxes = (from Col1 in TaxIva
            //                      join Col2 in Taxes on Col1.TaxID equals Col2.TaxID
            //                      select new EdlERP.enTaxBook
            //                      {
            //                          TaxID = Col1.TaxID,
            //                          TaxName = Col2.ShortName,
            //                          TaxTypeID = Col2.TaxTypeID,
            //                          AmountGrav = Col1.AmountGrav,
            //                          Tasa = Col1.Tasa,
            //                          AmountTax = Col1.AmountTax,
            //                          AccountID = Col2.AccountID,
            //                          AccountName = Col2.AccountName,
            //                          ShortName = Col2.ShortName
            //                      }).ToList();
            //        }

            //        List<EdlERP.enTaxBook> TaxVar = Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
            //        {
            //            TaxID = y.TaxID,
            //            TaxTypeID = y.TaxTypeID,
            //            AmountGrav = subtotal,
            //            Tasa = y.Tasa,
            //            AmountTax = Math.Round(subtotal * y.Tasa / 100, 2)
            //        }).ToList();
            //        oTaxes.AddRange((from Col1 in TaxVar
            //                         join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
            //                         select new EdlERP.enTaxBook
            //                         {
            //                             TaxID = Col1.TaxID,
            //                             TaxName = Col2.ShortName,
            //                             TaxTypeID = Col2.TaxTypeID,
            //                             AmountGrav = Col1.AmountGrav,
            //                             Tasa = Col1.Tasa,
            //                             AmountTax = Col1.AmountTax,
            //                             AccountID = Col2.AccountID,
            //                             AccountName = Col2.AccountName,
            //                             ShortName = Col2.ShortName
            //                         }).Where(x => x.AmountTax > 0).ToList());

            //        AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
            //        AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
            //        AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
            //        AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
            //        AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
            //        AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
            //        AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
            //    }
            //    TaxBook = oTaxes;
            //}
            //else
            //{
            //    if (TaxBook != null & Detail != null)
            //    {
            //        List<EdlERP.enTaxBook> CalIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
            //        Select(y => new EdlERP.enTaxBook
            //        {
            //            Tasa = y.First().IvaTasa,
            //            IvaTasaID = y.First().IvaTasaID,
            //        }).ToList();
            //        for (int i = 0; i < CalIva.Count; i++)
            //        {
            //            for (int j = 0; j < TaxBook.Count; j++)
            //            {
            //                if (TaxBook[j].TaxID == IvaTaxID &
            //                    CalIva[i].Tasa == TaxBook[j].Tasa)
            //                {
            //                    TaxBook[j].IvaTasaID = CalIva[i].IvaTasaID;
            //                    break;
            //                }
            //            }
            //        }
            //    }
            //}

            //ZumTotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            //if (ZumTotal > 0)
            //{
            //    decimal amount = 0;
            //    decimal amountdisc1 = 0;
            //    decimal amountdisc2 = 0;
            //    if (!IsTotalPrice)
            //    {
            //        amountdisc1 = Detail.Select(x => Math.Round(x.Total * x.Disc1 / 100, 2)).Sum();
            //        amountdisc2 = Detail.Select(x => (x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100).Sum();
            //    }
            //    if (FDiscount)
            //    {
            //        AmountDisc1 = 0;
            //        AmountDisc2 = 0;
            //        AmountDiscG = 0;
            //        SubTotal = ZumTotal;
            //        amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
            //        decimal amountdiscg = Math.Round((ZumTotal - amountdisc1 - amountdisc2) * DiscountG / 100, 2);
            //        decimal amountdiscf = amountdisc1 + amountdisc2 + amountdiscg;
            //        DiscFinc = Math.Round(amountdiscf * 100 / SubTotal, 2);
            //    }
            //    else
            //    {
            //        AmountDisc1 = amountdisc1;
            //        AmountDisc2 = amountdisc2;
            //        AmountDiscG = Math.Round((ZumTotal - AmountDisc1 - AmountDisc2) * DiscountG / 100, 2);
            //        SubTotal = ZumTotal - AmountDisc1 - AmountDisc2 - AmountDiscG;
            //        amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
            //        DiscFinc = 0;
            //    }
            //    if (Edl256.Helper.ConvertToBool(InEdition))
            //    {
            //        Amount = amount;
            //        RaisePropertyChanged("AmountFinc");
            //    }
            //}
        }
        public decimal SumTotal
        {
            get
            {
                SetTotal();
                return ZumTotal;
            }
        }
        #endregion

        #region UpdEntry
        private decimal subtotal = 0;
        public override void UpdEntry()
        {
            // Subdiario Ventas
            SubDiaID = 3;
            EntDate = DocDate;
            EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
            if (Doc != "" & Amount != 0)
            {
                SetEntry(Doc, Amount, subtotal, 0, TaxBook);
            }
        }
        #endregion
    }
    #endregion

    #region cmDocInvoice
    public class cmDocInvoice : rgDocInvoice
    {
        public override void Init()
        {
            DocTyp = "FC";
        }

        public List<cmReceiving> Receivings = new List<cmReceiving>();
        public List<cmOrder> Orders = new List<cmOrder>();

        #region Detail
        public cmDocInvoice()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }
        private void TotalList()
        {
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.DisID, x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgInvoiceDetail
                        {
                            DocID = y.First().DocID,
                            DisID = y.First().DisID,
                            OrdID = y.First().OrdID,
                            Item = y.First().Item,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            LaboratoryName = y.First().LaboratoryName,
                            BarCode = y.First().BarCode,
                            UnitPrice = y.First().UnitPrice,
                            Disc1 = y.First().Disc1,
                            Disc2 = y.First().Disc2,
                            Troquel = y.First().Troquel,
                            CTempID = y.First().CTempID,
                            CTypeID = y.First().CTypeID,
                            Certificate = y.First().Certificate,
                            Note = y.First().Note,
                            RemDate = y.First().RemDate,
                            RemPto = y.First().RemPto,
                            RemNum = y.First().RemNum,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                if (Detail.Count > 0 && Detail[0].Item == 0)
                {
                    for (int i = 0; i < Pgroup.Count; i++)
                    {
                        Pgroup[i].Item = i + 1;
                    }
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.DisID, x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgInvoiceDetail
                        {
                            DocID = y.First().DocID,
                            DisID = y.First().DisID,
                            OrdID = y.First().OrdID,
                            Item = y.First().Item,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            LaboratoryName = y.First().LaboratoryName,
                            BarCode = y.First().BarCode,
                            UnitPrice = y.First().UnitPrice,
                            Disc1 = y.First().Disc1,
                            Disc2 = y.First().Disc2,
                            Troquel = y.First().Troquel,
                            CTempID = y.First().CTempID,
                            CTypeID = y.First().CTypeID,
                            Certificate = y.First().Certificate,
                            Note = y.First().Note,
                            RemDate = y.First().RemDate,
                            RemPto = y.First().RemPto,
                            RemNum = y.First().RemNum,
                            Batch = y.First().Batch,
                            VtoDate = y.First().VtoDate,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                if (Detail.Count > 0 && Detail[0].Item == 0)
                {
                    for (int i = 0; i < Lgroup.Count; i++)
                    {
                        Lgroup[i].Item = i + 1;
                    }
                }
            }
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SumTotal");
            RaisePropertyChanged("FlagSnt");
            RaisePropertyChanged("AmountDisc1");
            RaisePropertyChanged("AmountDisc2");
            RaisePropertyChanged("SubTotal");
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SupTotal");
            RaisePropertyChanged("SulQuantity");
            RaisePropertyChanged("SulTotal");
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgInvoiceDetail> Pgroup = new Edl256.FullObservableCollection<dgInvoiceDetail>();
        public int SupQuantity
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SupTotal
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgInvoiceDetail> Lgroup = new Edl256.FullObservableCollection<dgInvoiceDetail>();
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SulTotal
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        #endregion

        #region Importes
        public List<EdlERP.enInvAmount> InvAmount
        {
            get
            {
                List<EdlERP.enInvAmount> Col = new List<EdlERP.enInvAmount>();
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 1,
                    Description = "Subtotal",
                    Amount = ZumTotal,
                });
                if (AmountDisc1 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento ",
                        Amount = AmountDisc1,
                    });
                }
                if (AmountDisc2 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento ",
                        Amount = AmountDisc2,
                    });
                }
                if (AmountDiscG > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento " + (DiscountG > 0 ? DiscountG.ToString("N2", CultureInfo.InvariantCulture) + " %" : ""),
                        Amount = AmountDiscG,
                    });
                }
                if (ZumTotal != SubTotal & SubTotal != Amount)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Subtotal",
                        Amount = SubTotal,
                    });
                }
                if (TaxBook != null)
                {
                    List<EdlERP.enInvAmount> oTaxes = TaxBook.
                    Select(z => new EdlERP.enInvAmount
                    {
                        TaxID = z.TaxID,
                        Description = z.ShortName.Trim() + " " + (z.Tasa != 0 ? z.Tasa.ToString("N2") + " %" : ""),
                        TaxTypeID = z.TaxTypeID,
                        AccountID = z.AccountID,
                        AccountName = z.AccountName,
                        Amount = z.AmountTax,
                        AlternationIndex = 0
                    }).ToList();
                    Col.AddRange(oTaxes);
                }
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 4,
                    Description = "T O T A L",
                    Amount = Amount,
                });
                if (DiscFinc > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 7,
                        Description = "Dto. Financiero " + DiscFinc.ToString("N2", CultureInfo.InvariantCulture) + " %",
                        Amount = AmountDiscf,
                    });
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 8,
                        Description = "TOTAL BONIFICADO ",
                        Amount = AmountFinc,
                    });
                }
                return Col;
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

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Detail.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Detail.RemoveAt(j);
                    j--;
                }
                j++;
            }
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
                TotalList();
            }
        }
        #endregion
    }
    #endregion
}
