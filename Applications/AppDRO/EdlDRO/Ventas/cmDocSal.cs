using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    public class cmDocSal : EdlDRO.cmDroDocs
    {
        public bool IsTotalPrice;

        #region Fields
        private int _custinvid;
        private int _custpayid;
        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private string _factipoid;
        private string _destyp="";
        private int _desid;
        private int _customerid;
        private string _customername;
        private string _provcode;
        private string _cityname;
        private int _custsttid;
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private int _daysval;
        private int _daysdue;
        private int _templateid;
        private int _decprice;
        private int _fixprice;
        private string _purchaseorder;
        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        private int _qtyfracc;
        private decimal _perutisug;
        private decimal _perutimin;
        #endregion

        #region Properties
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int FacItemID
        {
            get { return _facitemid; }
            set
            {
                _facitemid = value;
                RaisePropertyChanged("FacItemID");
                if (String.IsNullOrEmpty(_factipoid))
                {
                    _factipoid = Edl256.Helper.StrZero(_factypeid, 3) + Edl256.Helper.StrZero(_facitemid, 3);
                    RaisePropertyChanged("FacTipoID");
                }
            }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string FacTipoID
        {
            get { return _factipoid; }
            set
            {
                _factipoid = value;
                RaisePropertyChanged("FacTipoID");
                if (!String.IsNullOrEmpty(_factipoid) && _factipoid.Length == 6)
                {
                    _factypeid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(0, 3));
                    _facitemid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(3, 3));
                    RaisePropertyChanged("FacTypeID");
                    RaisePropertyChanged("FacItemID");
                }
            }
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
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public int CustSttID
        {
            get { return _custsttid; }
            set { _custsttid = value; RaisePropertyChanged("CustSttID"); }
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
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }

        public string PurchaseOrder
        {
            get { return _purchaseorder; }
            set { _purchaseorder = value; RaisePropertyChanged("PurchaseOrder"); }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale"); }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid"); }
        }
        public decimal PerUtiSug
        {
            get { return _perutisug; }
            set { _perutisug = value; RaisePropertyChanged("PerUtiSug"); }
        }
        public decimal PerUtiMin
        {
            get { return _perutimin; }
            set { _perutimin = value; RaisePropertyChanged("PerUtiMin"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int QtyFracc
        {
            get { return _qtyfracc; }
            set { _qtyfracc = value; RaisePropertyChanged("QtyFracc"); }
        }
        #endregion

        #region Impuestos
        public List<EdlERP.enTaxes> Taxes;
        public List<EdlERP.enTaxBook> TaxBook;
        public int IvaTaxID = 1;   // Iva Debito Fiscal

        private decimal _amount;
        private decimal _amountgrav;
        private decimal _amountngra;
        private decimal _amountiva;
        private int _ivatasas;
        private decimal _amountpiva;
        private decimal _amountpibr;
        private decimal _amountpmun;
        private decimal _amountiint;
        private decimal _amountotri;
        private decimal _amountifac;
        private bool _fdiscount;
        private decimal _discountg;
        private decimal _discfinc;
        private decimal _amountdiscf;

        [Edl256.Help(HelpText = "NotQuery")]
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountExen");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set
            {
                _amountgrav = value;
                RaisePropertyChanged("AmountGrav");
                RaisePropertyChanged("AmountExen");
            }
        }

        public decimal AmountNGra
        {
            get { return _amountngra; }
            set
            {
                _amountngra = value;
                RaisePropertyChanged("AmountNGra");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountIva
        {
            get { return _amountiva; }
            set
            {
                _amountiva = value;
                RaisePropertyChanged("AmountIva");
                RaisePropertyChanged("AmountExen");
            }
        }
        public int IvaTasas
        {
            get { return _ivatasas; }
            set { _ivatasas = value; RaisePropertyChanged("IvaTasas"); }
        }
        public decimal AmountPIva
        {
            get { return _amountpiva; }
            set
            {
                _amountpiva = value;
                RaisePropertyChanged("AmountPIva");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountPIBr
        {
            get { return _amountpibr; }
            set
            {
                _amountpibr = value;
                RaisePropertyChanged("AmountPIBr");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountPMun
        {
            get { return _amountpmun; }
            set
            {
                _amountpmun = value;
                RaisePropertyChanged("AmountPMun");
                RaisePropertyChanged("AmountExen");
            }
        }

        public decimal AmountIInt
        {
            get { return _amountiint; }
            set
            {
                _amountiint = value;
                RaisePropertyChanged("AmountIInt");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountOTri
        {
            get { return _amountotri; }
            set
            {
                _amountotri = value;
                RaisePropertyChanged("AmountOTri");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountExen
        {
            get
            {
                decimal retval = _amount - (_amountgrav + _amountngra + _amountiva + _amountpiva + _amountpibr + _amountpmun + _amountiint + _amountotri);
                return retval;
            }
        }
        public decimal AmountIFac
        {
            get { return _amountifac; }
            set { _amountifac = value; RaisePropertyChanged("AmountIFac"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public decimal DiscountG
        {
            get { return _discountg; }
            set { _discountg = value; RaisePropertyChanged("DiscountG"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool FDiscount
        {
            get { return _fdiscount; }
            set { _fdiscount = value; RaisePropertyChanged("FDiscount"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public decimal AmountDiscf
        {
            get { return _amountdiscf; }
            set
            {
                _amountdiscf = value;
                RaisePropertyChanged("AmountDiscf");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal AmountFinc
        {
            get
            {
                return _amount - Math.Round(_amount * _discfinc / 100, 2);
            }
        }
        #endregion

        #region SubTotales
        public decimal ZumTotal;
        public decimal AmountDisc1;
        public decimal AmountDisc2;
        public decimal AmountDiscG;
        public decimal SubTotal;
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
    }
}
