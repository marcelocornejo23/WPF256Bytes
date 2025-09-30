using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmTender
    public class cmTender : EdlDRO.Ventas.cmDocSal
    {
        public override void Init()
        {
            DocTyp = "LI";
        }

        #region Fields
        private DateTime _docdate;
        private int _priority;
        private int _tendertypeid;
        private string _tendernum;
        private DateTime _tendate;
        private string _tenhour;
        private int _daysbid;
        private int _daysdis;
        private string _expediente;
        private decimal _amountgar;
        private decimal _amountsel;
        private decimal _amountpli;
        private string _noteheader;
        private string _notefooter;
        private string _notedispatch;
        private string _noteinvoice;
        private bool? _priceqped;
        private bool? _finprice;
        private bool? _rowautomatic;
        private int _qtyitems;
        private decimal _perutivar;
        private bool? _perutiapl;
        #endregion

        #region Properties
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int TenderTypeID
        {
            get { return _tendertypeid; }
            set { _tendertypeid = value; RaisePropertyChanged("TenderTypeID"); }
        }
        public string TenderNum
        {
            get { return _tendernum; }
            set { _tendernum = value; RaisePropertyChanged("TenderNum"); }
        }
        public DateTime TenDate
        {
            get { return _tendate; }
            set { _tendate = value; RaisePropertyChanged("TenDate"); }
        }
        public string TenHour
        {
            get { return _tenhour; }
            set { _tenhour = value; RaisePropertyChanged("TenHour"); }
        }

        public int DaysBid
        {
            get { return _daysbid; }
            set { _daysbid = value; RaisePropertyChanged("DaysBid"); }
        }
        public int DaysDis
        {
            get { return _daysdis; }
            set { _daysdis = value; RaisePropertyChanged("DaysDis"); }
        }
        public string Expediente
        {
            get { return _expediente; }
            set { _expediente = value; RaisePropertyChanged("Expediente"); }
        }
        public decimal AmountGar
        {
            get { return _amountgar; }
            set { _amountgar = value; RaisePropertyChanged("AmountGar"); }
        }
        public decimal AmountSel
        {
            get { return _amountsel; }
            set { _amountsel = value; RaisePropertyChanged("AmountSel"); }
        }
        public decimal AmountPli
        {
            get { return _amountpli; }
            set { _amountpli = value; RaisePropertyChanged("AmountPli"); }
        }
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }
        public string NoteDispatch
        {
            get { return _notedispatch; }
            set { _notedispatch = value; RaisePropertyChanged("NoteDispatch"); }
        }
        public string NoteInvoice
        {
            get { return _noteinvoice; }
            set { _noteinvoice = value; RaisePropertyChanged("NoteInvoice"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? PriceQPed
        {
            get { return _priceqped; }
            set { _priceqped = value; RaisePropertyChanged("PriceQPed"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? RowAutomatic
        {
            get { return _rowautomatic; }
            set { _rowautomatic = value; RaisePropertyChanged("RowAutomatic"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int QtyItems
        {
            get { return _qtyitems; }
            set { _qtyitems = value; RaisePropertyChanged("QtyItems"); }
        }
        public decimal PerUtiVar
        {
            get { return _perutivar; }
            set { _perutivar = value; RaisePropertyChanged("PerUtiVar"); }
        }
        public bool? PerUtiApl
        {
            get { return _perutiapl; }
            set { _perutiapl = value; RaisePropertyChanged("PerUtiApl"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string Address;
        public string PostalCode;
        public string Cuit;
        public string IvaName;

        public bool DruPrice;

        private bool _enabledputil;
        private bool _enabledpbase;
        private bool _enableddisc1;
        private bool _enableddisc2;
        private bool _enabledpcost;
        private bool _enabledprice;

        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPUtil
        {
            get { return _enabledputil; }
            set { _enabledputil = value; RaisePropertyChanged("EnabledPUtil"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPBase
        {
            get { return _enabledpbase; }
            set { _enabledpbase = value; RaisePropertyChanged("EnabledPBase"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledDisc1
        {
            get { return _enableddisc1; }
            set { _enableddisc1 = value; RaisePropertyChanged("EnabledDisc1"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledDisc2
        {
            get { return _enableddisc2; }
            set { _enableddisc2 = value; RaisePropertyChanged("EnabledDisc2"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPCost
        {
            get { return _enabledpcost; }
            set { _enabledpcost = value; RaisePropertyChanged("EnabledPCost"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPrice
        {
            get { return _enabledprice; }
            set { _enabledprice = value; RaisePropertyChanged("EnabledPrice"); }
        }
        #endregion
    }
    #endregion

    #region dgProdTenDetail
    //Obtengo y grabo los datos en UnitPrice,UnitPCost,Disc1,Disc2,QtyOrd,QtyTen
    //Edito en UnixPrice,UnixPCost,PriceUnix,QtyOrdUnix,QtyTenUnix
    public class dgProdTenDetail : dgProdPreDetail
    {
        #region UpdPrices
        public void UpdPrices()
        {
            //_unidprice = EdlDRO.DrogPricesHelper.GetUnidPriceByUnitPrice(_unitprice, Units, _decprice);
            //_price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(_unitprice, _disc1, _disc2, _decprice);
            //_priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, _decprice);
            //_priceunix = PriceUnit ? _priceunid : _price;
            //_unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(_unitprice, _pdisc1, _pdisc2, _decprice);
            //_unidpcost = EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, _decprice);
            //UnixPCost = PriceUnit ? UnidPCost : UnitPCost;
            PUtil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
            RaisePropertyChanged("UnidPrice");
            RaisePropertyChanged("UnixPrice");
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("UnitPCost");
            RaisePropertyChanged("UnidPCost");
            RaisePropertyChanged("UnixPCost");
            RaisePropertyChanged("PUtil");
            RaisePropertyChanged("Units");
            UpdTotPrice();
        }
        #endregion
    }
    #endregion

    #region dgTenderDetail
    public class dgTenderBase : dgProdTenDetail
    {
        #region Fields
        private bool _fixprice;
        private int _qtyord;
        private int _qtyten;
        private int _qtypur;
        private string _itemalt = "";
        private bool _itemsup;
        private bool _itemcos;
        private bool _itemgan;
        private decimal _peruti;
        #endregion

        #region Properties
        public string ItemAlt
        {
            get { return _itemalt; }
            set
            {
                _itemalt = value; RaisePropertyChanged("ItemAlt");
                if (_itemalt == "N")//sin cotizacion
                {
                    UnitPrice = 0;
                    UnitPrice = 0;
                    Disc1 = 0;
                    Disc2 = 0;
                    PUtil = 0;
                    UpdPrices();
                }
            }
        }

        public bool ItemSup
        {
            get { return _itemsup; }
            set { _itemsup = value; RaisePropertyChanged("ItemSup"); }
        }
        public bool ItemCos
        {
            get { return _itemcos; }
            set { _itemcos = value; RaisePropertyChanged("ItemCos"); }
        }
        public bool ItemGan
        {
            get { return _itemgan; }
            set { _itemgan = value; RaisePropertyChanged("ItemGan"); }
        }
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotOrd");
            }
        }
        public int QtyTen
        {
            get { return _qtyten; }
            set
            {
                _qtyten = value;
                RaisePropertyChanged("QtyTen");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotTen");
            }
        }

        public int QtyPur
        {
            get { return _qtypur; }
            set
            {
                _qtypur = value;
                RaisePropertyChanged("QtyPur");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotPur");
            }
        }
        public decimal PerUti
        {
            get { return _peruti; }
            set { _peruti = value; RaisePropertyChanged("PerUti"); }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotOrd");
            RaisePropertyChanged("TotTen");
        }
        public decimal TotOrd
        {
            get
            {
                decimal RetVal = Math.Round(PriceUnix * QtyOrd, DecPrice);
                return RetVal;
            }
        }
        public decimal TotTen
        {
            get
            {
                decimal RetVal = Math.Round(PriceUnix * QtyTen, DecPrice);
                return RetVal;
            }
        }
        public decimal TotPur
        {
            get
            {
                decimal RetVal = Math.Round(PriceUnix * QtyPur, DecPrice);
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd != QtyTen)
                {
                    if (QtyTen > 0) retval = "yellow"; else retval = "red";
                }
                return retval;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ItemAlt":
                    if (String.IsNullOrEmpty(ItemAlt) || ItemAlt == "A" || ItemAlt == "C" || ItemAlt == "N" || ItemAlt == "R" || ItemAlt == "E")
                    {
                        ErrorMsg = "";
                    }
                    else
                    {
                        ErrorMsg = "LAS OPCIONES PERMITIDAS SON (A)-ALTERNATIVO, (E)-ALTERNATIVO EXCEPCIONAL, (C)-COMPLETAR, (N)-SIN COTIZAR, (R)-PRODUCTO REPETIDO, ( )-NORMAL O PRINCIPAL";
                    }
                    break;
                case "DrugID":
                    if (DrugID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA DROGA";
                    break;
                case "MUnitID":
                    if (MUnitID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA UNIDAD DE MEDIDA";
                    break;
                case "DosageID":
                    if (DosageID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA FORMA FARAMCEUTICA";
                    break;
                case "QtyOrd":
                    if (QtyOrd <= 0 & DrugID != 0)
                        ErrorMsg = "DEBE INGRESAR LA CANTIDAD PEDIDA";
                    break;
                case "QtyTen":
                    if (ProductID != 0 & QtyOrd > 0 & ItemAlt != "N")
                    {
                        if (QtyTen == 0)
                            ErrorMsg = "DEBE INGRESAR LA CANTIDAD OFRECIDA";
                        else
                        {
                            if (PriceUnit & QtyTen > 1)
                            {
                                if (ItemAlt == "C")
                                {
                                    if (!Edl256.Helper.IsDivisble(QtyTen, Units))
                                        ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                                            + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD OFRECIDA NO LO SEA"
                                            + "SE PERMITIRA UNA CANTIDAD APROXIMADA";
                                }
                                else
                                {
                                    if (!Edl256.Helper.IsDivisble(QtyTen, Units) || QtyTen > QtyOrd + Units)
                                        ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                                            + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD OFRECIDA NO LO SEA"
                                            + "SE PERMITIRA UNA CANTIDAD MENOR O SUPERIOR APROXIMADA";
                                }
                            }
                        }
                    }
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    public class dgTenderPliego : dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + (string.IsNullOrEmpty(DosageComp) ? "" : DosageComp.ToString());
            }
        }
        #endregion
    }
    public class dgTenderDetail : dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + (string.IsNullOrEmpty(DosageComp) ? "" :DosageComp.ToString()) + "*" + 
                    ProductID.ToString() + ItemAlt;
            }
        }
        #endregion
    }
    #endregion

    #region cmDocTender
    public class cmDocTender : cmTender
    {
        #region Detail
        public Edl256.FullObservableCollection<dgTenderPliego> Pliego = new Edl256.FullObservableCollection<dgTenderPliego>();
        public Edl256.FullObservableCollection<dgTenderDetail> Detail = new Edl256.FullObservableCollection<dgTenderDetail>();
        public cmDocTender()
        {
            Pliego.CollectionChanged += Pliego_CollectionChanged;
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Pliego_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyPli");
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }
        public void TotalList()
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyTen");
            RaisePropertyChanged("SumTotOrd");
            RaisePropertyChanged("SumTotTen");
        }
        #endregion

        #region SubTotales
        public int SumQtyPli
        {
            get { return Pliego.Select(x => x.QtyOrd).Sum(); }
        }
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A" & x.ItemAlt != "C").Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotOrd
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A" & x.ItemAlt != "C").Select(x => x.TotOrd).Sum(); }
        }
        public int SumQtyTen
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A").Select(x => x.QtyTen).Sum(); }
        }
        public decimal SumTotTen
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A").Select(x => x.TotTen).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Pliego != null) Pliego.Clear();
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgTenderPliego":
                    Pliego.RemoveAt(currIndex);
                    break;
                case "dgTenderDetail":
                    Detail.RemoveAt(currIndex);
                    break;
            }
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
                TotalList();
            }
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Detail.Count; i++)
            {
                if (Detail[i].ProductID != 0)
                {
                    retval = "ProductID=" + Detail[i].ProductID.ToString();
                    break;
                }
            }
            return retval;
        }
        #endregion

        #region ProdToPliego
        public void ProdToPliego()
        {
            foreach (dgTenderDetail item in Detail)
            {
                bool isfound = false;
                foreach (dgTenderPliego itep in Pliego.Where(x=>x.DrugID==item.DrugID & x.Power==item.Power &
                    x.MUnitID==item.MUnitID & x.DosageComp==item.DosageComp))
                {
                    isfound = true;
                }
                if(!isfound)
                {
                    Pliego.Add(new dgTenderPliego() { Item=item.Item,
                        DrugID=item.DrugID,
                        DrugName=item.DrugName,
                        Power=item.Power,
                        DosageID=item.DosageID,
                        DosageName=item.DosageName, 
                        DosageComp=item.DosageComp, 
                        DosageUnit=item.DosageUnit,
                        MUnitID=item.MUnitID,   
                        MUnitName=item.MUnitName,   
                        QtyTen=item.QtyTen
                    });
                }
            }
        }

        #endregion
    }
    #endregion
}
