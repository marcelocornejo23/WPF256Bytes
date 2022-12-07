using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgProdInfDetailZZZ
    //Obtengo y grabo los datos en UnitPrice,UnitPCost,Disc1,Disc2
    //Edito en UnixPrice,UnixPCost,PriceUnix
    public class dgProdInfDetailZZZ : dgProductDetail
    {
        #region UnitPrice
        private decimal _unitprice;
        private decimal _unixprice;
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set 
            { 
                _unitprice = value; 
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("UnidPrice");
                _unixprice = PriceUnit ? UnidPrice : UnitPrice;
                RaisePropertyChanged("UnixPrice");
                _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                RaisePropertyChanged("Price");
            }
        }
        public decimal UnidPrice
        {
            get { return EdlDRO.DrogPricesHelper.GetUnidPriceByUnitPrice(_unitprice, Units, _decprice);  }
        }
        public decimal UnixPrice
        {
            get { return _unixprice; }
            set
            {
                _unixprice = value;
                RaisePropertyChanged("UnixPrice");
                if ((bool)InEdition)
                {
                    _unitprice = PriceUnit ? Math.Round(_unixprice * Units, DecPrice) : _unixprice;
                    RaisePropertyChanged("UnitPrice");
                    _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(_unitprice, _disc1, _disc2, _decprice);
                    _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(_unitprice, _pdisc1, _pdisc2, _decprice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, _decprice);
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("UnitPCost");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region UnitPCost
        private decimal _unitpcost;
        private decimal _unixpcost;
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set
            {
                _unitpcost = value;
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("UnidPCost");
                _unixpcost = PriceUnit ? UnidPCost : UnitPCost;
                RaisePropertyChanged("UnixPCost");
            }
        }
        public decimal UnidPCost
        {
            get { return EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, _decprice); }
        }

        public decimal UnixPCost
        {
            get { return _unixpcost; }
            set
            {
                _unixpcost = value;
                RaisePropertyChanged("UnixPCost");
                if ((bool)InEdition)
                {
                    _unitpcost = PriceUnit ? Math.Round(_unixpcost * Units, DecPrice) : _unixpcost;
                    RaisePropertyChanged("UnitPCost");
                    _price = EdlDRO.DrogPricesHelper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                    _pdisc1 = EdlDRO.DrogPricesHelper.GetPDiscByUnitPCost(UnitPrice, UnitPCost, DecPrice);
                    _pdisc2 = 0;
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PDisc1");
                    RaisePropertyChanged("PDisc2");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region Price
        private decimal _price;
        private decimal _priceunix;
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                _priceunix = PriceUnit ? PriceUnid : Price;
                RaisePropertyChanged("PriceUnix");
            }
        }
        public decimal PriceUnid
        {
            get { return EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(Price, Units, DecPrice); }
        }
        public decimal PriceUnix
        {
            get { return _priceunix; }
            set
            {
                _priceunix = value;
                RaisePropertyChanged("PriceUnix");
                if ((bool)InEdition)
                {
                    _price = PriceUnit ? Math.Round(_priceunix * Units, DecPrice) : _priceunix;
                    RaisePropertyChanged("Price");
                    _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(_unitprice, _disc1, _disc2, _decprice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, _decprice);
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region PDisc
        private decimal _pdisc1;
        private decimal _pdisc2;
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value;
                RaisePropertyChanged("PDisc1");
                if ((bool)InEdition)
                {
                    _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(UnitPrice, PDisc1, PDisc2, DecPrice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
                    RaisePropertyChanged("UnidPCost");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value;
                RaisePropertyChanged("PDisc2");
                if ((bool)InEdition)
                {
                    _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(UnitPrice, PDisc1, PDisc2, DecPrice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
                    RaisePropertyChanged("UnidPCost");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region Disc
        private decimal _disc1;
        private decimal _disc2;
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                if ((bool)InEdition)
                {
                    _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                if ((bool)InEdition)
                {
                    _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                    _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PUtil");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region PUtil
        private decimal _putil;
        public decimal PUtil
        {
            get { return _putil; }
            set
            {
                _putil = value;
                RaisePropertyChanged("PUtil");
                if ((bool)InEdition)
                {
                    _price = EdlDRO.DrogPricesHelper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                    _disc1 = EdlDRO.DrogPricesHelper.GetDiscByPrice(UnitPrice, _price, DecPrice);
                    _disc2 = 0;
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("Disc1");
                    RaisePropertyChanged("Disc2");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region Varios
        public bool IsTotalPrice;
        private string _pricetype = "";
        private bool _pricecost;
        private bool _priceunit;
        private int _decprice;
        private decimal _averagecost;
        private bool _pbase;
        private DateTime _upricedate;

        public DateTime UPriceDate
        {
            get { return _upricedate; }
            set { _upricedate = value; RaisePropertyChanged("UPriceDate"); }
        }

        public string PriceType
        {
            get { return _pricetype; }
            set { _pricetype = value; RaisePropertyChanged("PriceType"); }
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
                return PriceUnit ? "lightgray" : "";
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
        public virtual void UpdTotPrice() { }

        public void UpdTotUnid()
        {
            RaisePropertyChanged("Units");
            RaisePropertyChanged("PriceUnit");

            RaisePropertyChanged("UnixPrice");
            RaisePropertyChanged("UnixPCost");
            ;
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("FlagUnd");
        }
        #endregion

        #region RaiseProperties
        public void RaiseProperties()
        {
            RaisePropertyChanged("SaleType");
            RaisePropertyChanged("PriceType");
            RaisePropertyChanged("UnitPrice");
            RaisePropertyChanged("Disc1");
            RaisePropertyChanged("Disc2");
            RaisePropertyChanged("Price");
        }
        #endregion
    }
    #endregion
}
