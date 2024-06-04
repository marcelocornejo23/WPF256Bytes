using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enPLabPricesList
    public class enPLabPricesList
    {
        public int DocID { get; set; }
        public string ListNum { get; set; }
        public DateTime DocDate { get; set; }
        public int LaboratoryID { get; set; }
        public string LaboratoryName { get; set; }
        public string PTypeName { get; set; }
        public string PListName { get; set; }
    }
    #endregion

    #region cmPLabPricesList
    public class cmPLabPricesList : EdlDRO.Compras.cmDocPur
    {
        public override void Init()
        {
            DocTyp = "LL";
        }

        public decimal TasIva;
        public decimal DiscDrog;
        private bool? _labfilter;
        private string _listnum;
        private DateTime _docdate;
        private int _ptypeid;
        private int _llistid;
        private int _plistid;
        private string _filename;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _disc3;
        private string _formula;
        private string _llistname;
        private string _ptypename;
        private string _plistname;
        private bool? _lastrecord;
        private string _llistnote;

        public bool? LastRecord
        {
            get { return _lastrecord; }
            set { _lastrecord = value; RaisePropertyChanged("LastRecord"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? LabFilter
        {
            get { return _labfilter; }
            set { _labfilter = value; RaisePropertyChanged("LabFilter"); }
        }
        public string ListNum
        {
            get { return _listnum; }
            set { _listnum = value; RaisePropertyChanged("ListNum"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int LListID
        {
            get { return _llistid; }
            set { _llistid = value; RaisePropertyChanged("LListID"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string Formula
        {
            get { return _formula; }
            set { _formula = value; RaisePropertyChanged("Formula"); }
        }
        public string PListName
        {
            get { return _plistname; }
            set { _plistname = value; RaisePropertyChanged("PListName"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public string LListName
        {
            get { return _llistname; }
            set { _llistname = value; RaisePropertyChanged("LListName"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string LListNote
        {
            get { return _llistnote; }
            set { _llistnote = value; RaisePropertyChanged("LListNote"); }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value; RaisePropertyChanged("Disc1");
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value; RaisePropertyChanged("Disc2");
            }
        }
        public decimal Disc3
        {
            get { return _disc3; }
            set
            {
                _disc3 = value; RaisePropertyChanged("Disc3");
            }
        }
    }
    #endregion

    #region enLabPricesListLab
    public class enLabPricesListLab
    {
        public int LaboratoryID;
        public int Item;
        public string LabCode;
        public string DisCode;
        public string LabProduct;
        public string LabDetail;
        public int AlfaBetaID;
        public string BarCode;
        public string Troquel;
        public string Gtin;
        public string Certificate;
        public string DatAdic;
    }
    #endregion

    #region enLabPricesListProd
    public class enLabPricesListProd
    {
        public int Item;
        public int ProductID;
        public string ProductName;
        public string Detail;
        public int AlfaBetaID;
        public string BarCode;
        public string Troquel;
        public string Gtin;
        public string Certificate;
        public int Units;
        public decimal PriceLis;
        public decimal Disc1;
        public decimal Disc2;
        public decimal Disc3;
        public decimal Disc4;
        public int QtyIng;
        public int QtyPay;
        public decimal PriceFix;
    }
    #endregion

    #region dgLabPricesListProducts
    public class dgLabPricesListProducts : EdlDRO.dgProductDetail
    {
        #region Fields
        private int _labprodid;
        private int _alfabetaid;
        private string _labcode;
        private string _discode;
        private string _labproduct;
        private string _labdetail;
        private int _unitpack;
        private decimal _pricepubsi;
        private decimal _pricepubci;
        private decimal _pricedrosi;
        private decimal _pricedroci;
        private decimal _pricepursi;
        private decimal _pricepurci;
        private decimal _priceunisi;
        private decimal _priceunici;
        private decimal _priceunlsi;
        private decimal _priceunlci;
        private decimal _iva;
        private string _note;
        private decimal _impint;
        private string _datadic;
        private string _datvar1;
        private string _datvar2;
        private bool _templack;
        private bool _ivaexento;
        #endregion

        #region Properties
        public override void UpdateProductID()
        {
            RaisePropertyChanged("Flag");
            RaisePropertyChanged("UniqueID");
        }

        public override void UpdateBarCode()
        {
            RaisePropertyChanged("UniqueID");
        }
        public override void UpdateTroquel()
        {
            RaisePropertyChanged("UniqueID");
        }
        public override void UpdateGtin()
        {
            RaisePropertyChanged("UniqueID");
        }
        public int LabProdID
        {
            get { return _labprodid; }
            set { _labprodid = value; RaisePropertyChanged("LabProdID"); }
        }
        public int AlfaBetaID
        {
            get { return _alfabetaid; }
            set
            {
                _alfabetaid = value;
                RaisePropertyChanged("AlfaBetaID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabCode
        {
            get { return _labcode; }
            set
            {
                _labcode = value;
                RaisePropertyChanged("LabCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DisCode
        {
            get { return _discode; }
            set
            {
                _discode = value;
                RaisePropertyChanged("DisCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabProduct
        {
            get { return _labproduct; }
            set
            {
                _labproduct = value;
                RaisePropertyChanged("LabProduct");
                RaisePropertyChanged("LabProdDesc");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabDetail
        {
            get { return _labdetail; }
            set
            {
                _labdetail = value;
                RaisePropertyChanged("LabDetail");
                RaisePropertyChanged("LabProdDesc");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_labproduct) & !String.IsNullOrEmpty(_labdetail))
                    RetVal = _labproduct.Trim() + " " + _labdetail;
                return RetVal;
            }
        }

        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
        public decimal PricePubSI
        {
            get { return _pricepubsi; }
            set { _pricepubsi = value; RaisePropertyChanged("PricePubSI"); }
        }
        public decimal PricePubCI
        {
            get { return _pricepubci; }
            set { _pricepubci = value; RaisePropertyChanged("PricePubCI"); }
        }
        public decimal PriceDroSI
        {
            get { return _pricedrosi; }
            set { _pricedrosi = value; RaisePropertyChanged("PriceDroSI"); }
        }
        public decimal PriceDroCI
        {
            get { return _pricedroci; }
            set { _pricedroci = value; RaisePropertyChanged("PriceDroCI"); }
        }
        public decimal PricePurSI
        {
            get { return _pricepursi; }
            set { _pricepursi = value; RaisePropertyChanged("PricePurSI"); }
        }
        public decimal PricePurCI
        {
            get { return _pricepurci; }
            set { _pricepurci = value; RaisePropertyChanged("PricePurCI"); }
        }
        public decimal PriceUniSI
        {
            get { return _priceunisi; }
            set { _priceunisi = value; RaisePropertyChanged("PriceUniSI"); }
        }
        public decimal PriceUniCI
        {
            get { return _priceunici; }
            set { _priceunici = value; RaisePropertyChanged("PriceUniCI"); }
        }
        public decimal PriceUnlSI
        {
            get { return _priceunlsi; }
            set { _priceunlsi = value; RaisePropertyChanged("PriceUnlSI"); }
        }
        public decimal PriceUnlCI
        {
            get { return _priceunlci; }
            set { _priceunlci = value; RaisePropertyChanged("PriceUnlCI"); }
        }
        public decimal Iva
        {
            get { return _iva; }
            set { _iva = value; RaisePropertyChanged("Iva"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public decimal ImpInt
        {
            get { return _impint; }
            set { _impint = value; RaisePropertyChanged("ImpInt"); }
        }
        public string DatAdic
        {
            get { return _datadic; }
            set { _datadic = value; RaisePropertyChanged("DatAdic"); }
        }
        public string DatVar1
        {
            get { return _datvar1; }
            set { _datvar1 = value; RaisePropertyChanged("DatVar1"); }
        }
        public string DatVar2
        {
            get { return _datvar2; }
            set { _datvar2 = value; RaisePropertyChanged("DatVar2"); }
        }
        public bool TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }
        public bool IvaExento
        {
            get { return _ivaexento; }
            set { _ivaexento = value; RaisePropertyChanged("IvaExento"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (Item != 0)
                {
                    if (ProductID == 0)
                        retval = "red";
                    else
                    {
                        if (LabProdID == 0)
                        {
                            retval = "green";
                        }
                    }
                }
                return retval;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + AlfaBetaID.ToString() + "*" +
                     (String.IsNullOrEmpty(LabCode) ? "" : LabCode) + "*" +
                     (String.IsNullOrEmpty(DisCode) ? "" : DisCode) + "*" +
                     (String.IsNullOrEmpty(BarCode) ? "" : BarCode) + "*" +
                     (String.IsNullOrEmpty(Troquel) ? "" : Troquel) + "*" +
                     (String.IsNullOrEmpty(Gtin) ? "" : Gtin) + "*" +
                     (String.IsNullOrEmpty(LabProduct) ? "" : LabProduct) + "*" +
                     (String.IsNullOrEmpty(LabDetail) ? "" : LabDetail) + "*" +
                    (String.IsNullOrEmpty(DatAdic) ? "" : DatAdic) + "*";
            }
        }
        #endregion

        #region Comparativa
        private decimal _ppricelis;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private decimal _pdisc4;
        private int _pqtying;
        private int _pqtypay;
        private decimal _ppricefix;
        private decimal _lpricelis;
        private decimal _ldisc1;
        private decimal _ldisc2;
        private decimal _ldisc3;
        private decimal _ldisc4;
        private int _lqtying;
        private int _lqtypay;
        private decimal _lpricefix;
        private bool _updprice;
        public decimal PPriceLis
        {
            get { return _ppricelis; }
            set
            {
                _ppricelis = value;
                RaisePropertyChanged("PPriceLis");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value;
                RaisePropertyChanged("PDisc1");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value;
                RaisePropertyChanged("PDisc2");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set
            {
                _pdisc3 = value;
                RaisePropertyChanged("PDisc3");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PDisc4
        {
            get { return _pdisc4; }
            set
            {
                _pdisc4 = value;
                RaisePropertyChanged("PDisc4");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public int PQtyIng
        {
            get { return _pqtying; }
            set
            {
                _pqtying = value;
                RaisePropertyChanged("PQtyIng");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public int PQtyPay
        {
            get { return _pqtypay; }
            set
            {
                _pqtypay = value;
                RaisePropertyChanged("PQtyPay");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PPriceFix
        {
            get { return _ppricefix; }
            set
            {
                _ppricefix = value;
                RaisePropertyChanged("PPriceFix");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal PPricePur
        {
            get
            {
                decimal RetVal = PPriceLis - Math.Round(PPriceLis * PDisc1 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc2 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc3 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc4 / 100, 2);
                if (PQtyIng > 0 & PQtyPay > 0)
                {
                    RetVal = Math.Round(RetVal * PQtyIng / PQtyPay, 2);
                }
                return RetVal;
            }
        }
        public decimal PPriceUni
        {
            get
            {
                decimal RetVal = PPriceLis - Math.Round(PPriceLis * PDisc1 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc2 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc3 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * PDisc4 / 100, 2);
                RetVal = Math.Round(RetVal / (Units == 0 ? 1 : Units), 3);
                return RetVal;
            }
        }

        public decimal LPriceLis
        {
            get { return _lpricelis; }
            set
            {
                _lpricelis = value;
                RaisePropertyChanged("LPriceLis");
                RaisePropertyChanged("LPricePur");
                RaisePropertyChanged("LPriceUni");
            }
        }
        public decimal LDisc1
        {
            get { return _ldisc1; }
            set
            {
                _ldisc1 = value;
                RaisePropertyChanged("LDisc1");
                RaisePropertyChanged("LPricePur");
                RaisePropertyChanged("LPriceUni");
            }
        }
        public decimal LDisc2
        {
            get { return _ldisc2; }
            set
            {
                _ldisc2 = value;
                RaisePropertyChanged("LDisc2");
                RaisePropertyChanged("LPricePur");
                RaisePropertyChanged("LPriceUni");
            }
        }
        public decimal LDisc3
        {
            get { return _ldisc3; }
            set
            {
                _ldisc3 = value;
                RaisePropertyChanged("LDisc3");
                RaisePropertyChanged("LPricePur");
                RaisePropertyChanged("LPriceUni");
            }
        }
        public decimal LDisc4
        {
            get { return _ldisc4; }
            set
            {
                _ldisc4 = value;
                RaisePropertyChanged("LDisc4");
                RaisePropertyChanged("LPricePur");
                RaisePropertyChanged("LPriceUni");
            }
        }
        public int LQtyIng
        {
            get { return _lqtying; }
            set
            {
                _lqtying = value;
                RaisePropertyChanged("LQtyIng");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public int LQtyPay
        {
            get { return _lqtypay; }
            set
            {
                _lqtypay = value;
                RaisePropertyChanged("LQtyPay");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal LPriceFix
        {
            get { return _lpricefix; }
            set
            {
                _lpricefix = value;
                RaisePropertyChanged("LPriceFix");
                RaisePropertyChanged("PPricePur");
                RaisePropertyChanged("PPriceUni");
                RaisePropertyChanged("Flag2");
            }
        }
        public decimal LPricePur
        {
            get
            {
                decimal RetVal = LPriceLis - Math.Round(LPriceLis * LDisc1 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc2 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc3 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc4 / 100, 2);
                if (LQtyIng > 0 & LQtyPay > 0)
                {
                    RetVal = Math.Round(RetVal * LQtyIng / LQtyPay, 2);
                }
                return RetVal;
            }
        }
        public decimal LPriceUni
        {
            get
            {
                decimal RetVal = LPriceLis - Math.Round(LPriceLis * LDisc1 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc2 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc3 / 100, 2);
                RetVal = RetVal - Math.Round(RetVal * LDisc4 / 100, 2);
                if (LQtyIng > 0 & LQtyPay > 0)
                {
                    RetVal = Math.Round(RetVal * LQtyIng / LQtyPay, 2);
                }
                RetVal = Math.Round(RetVal / (Units == 0 ? 1 : Units), 3);
                return RetVal;
            }
        }
        public bool UpdPrice
        {
            get { return _updprice; }
            set { _updprice = value; RaisePropertyChanged("UpdPrice"); }
        }
        public string Flag2
        {
            get
            {
                string retval = "";
                if (ProductID != 0 & PPricePur != LPricePur)
                    retval = "red";
                return retval;
            }
        }
        #endregion
    }
    #endregion

    #region cmDocPLabPricesList
    public class cmDocPLabPricesList : cmPLabPricesList
    {
        #region Products
        public Edl256.FullObservableCollection<dgLabPricesListProducts> Products = new Edl256.FullObservableCollection<dgLabPricesListProducts>();
        public List<EdlDRO.enPLabPriceListCol> ColsDefs = new List<EdlDRO.enPLabPriceListCol>();

        public cmDocPLabPricesList()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdPriceLis();
        }

        public void UpdPriceLis()
        {
            RaisePropertyChanged("SumTotLis");
            RaisePropertyChanged("SumTotRel");
            RaisePropertyChanged("SumTotNor");
            RaisePropertyChanged("SumTotPre");
            RaisePropertyChanged("SumTotIgu");
            RaisePropertyChanged("SumTotDif");
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].PricePurCI != 0 || Products[i].PricePurSI != 0 ||
                    Products[i].PriceUniCI != 0 || Products[i].PriceUniSI != 0 ||
                    Products[i].PriceUnlCI != 0 || Products[i].PriceUnlSI != 0)
                {

                }
                else
                {
                    if (Products[i].PricePubCI != 0)
                    {
                        Products[i].LPriceLis = Products[i].PricePubCI;
                    }
                    else
                    {
                        if (Products[i].PricePubSI != 0)
                        {
                            Products[i].LPriceLis = Products[i].PricePubSI + Math.Round(Products[i].PricePubSI * TasIva / 100, 2);
                        }
                        else
                        {
                            if (Products[i].PriceDroCI != 0)
                            {
                                Products[i].LPriceLis = Math.Round(Products[i].PriceDroCI * 100 / (100 - DiscDrog), 2);
                                Products[i].LDisc1 = DiscDrog;
                            }
                            else
                            {
                                if (Products[i].PriceDroSI != 0)
                                {
                                    Products[i].LPriceLis = Products[i].PriceDroSI + Math.Round(Products[i].PriceDroSI * TasIva / 100, 2);
                                    Products[i].LPriceLis = Math.Round(Products[i].LPriceLis * 100 / (100 - DiscDrog), 2);
                                    Products[i].LDisc1 = DiscDrog;
                                }
                            }
                        }
                    }
                }
            }
        }
        public int SumTotLis
        {
            get { return Products.Select(x => x.Item).Count(); }
        }
        public int SumTotRel
        {
            get { return Products.Where(x => x.ProductID != 0).Select(x => x.Item).Count(); }
        }
        public int SumTotNor
        {
            get { return Products.Where(x => x.ProductID == 0).Select(x => x.Item).Count(); }
        }
        public int SumTotPre
        {
            get { return Products.Where(x => x.ProductID != 0).Select(x => x.Item).Count(); }
        }
        public int SumTotIgu
        {
            get { return Products.Where(x => x.ProductID != 0 & x.LPricePur == x.PPricePur).Select(x => x.Item).Count(); }
        }
        public int SumTotDif
        {
            get { return Products.Where(x => x.ProductID != 0 & x.LPricePur != x.PPricePur).Select(x => x.Item).Count(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
            if (ColsDefs != null) ColsDefs.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Products.RemoveAt(currIndex);
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Products.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Products.RemoveAt(j);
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
                for (int i = 0; i < Products.Count; i++)
                {
                    Products[i].Item = i + 1;
                }
            }
        }
        #endregion
    }
    #endregion
}
