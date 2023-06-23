using Edl256.Srv;
using SntDRO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enTransProd
    public class enTransProd : Edl256.enDocs
    {
        public int StockID { get; set; }
        public string StockName { get; set; }
    }
    #endregion

    #region cmTransProd
    public class cmTransProd : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "TP";
        }

        #region Doc
        private int _warehid;
        private string _warehname;
        private DateTime _docdate;
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        #endregion

        #region Product1
        private int _productid1;
        private string _detail1;
        private int _units1;
        private int _batchid;
        private string _batch;
        private DateTime _vtodate;
        private DateTime _eladate;
        private string _labelgs1;
        private string _serie;
        private string _gtin;
        private string _gln;
        public int ProductID1
        {
            get { return _productid1; }
            set { _productid1 = value; RaisePropertyChanged("ProductID1"); }
        }
        public string Detail1
        {
            get { return _detail1; }
            set { _detail1 = value; RaisePropertyChanged("Detail1"); }
        }
        public int Units1
        {
            get { return _units1; }
            set { _units1 = value; RaisePropertyChanged("Units1"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                string RetVal = "";
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    RetVal = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return RetVal;
            }
        }
        public DateTime ElaDate
        {
            get { return _eladate; }
            set { _eladate = value; RaisePropertyChanged("ElaDate"); }
        }
        public string LabelGS1
        {
            get { return _labelgs1; }
            set { _labelgs1 = value; RaisePropertyChanged("LabelGS1"); }
        }
        public string Serie
        {
            get { return _serie; }
            set { _serie = value; RaisePropertyChanged("Serie"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public int SepUno;
        public int SepDos;
        #endregion

        #region Product2
        private int _productid2;
        private string _detail2;
        private int _units2;
        private int _unititem;
        private int _unitpack;
        private bool _serialized;
        private bool _sntinf;
        private bool _labelled;
        private bool _genbatch;
        private bool _genpack;
        private bool _setpack;
        private int _prodfraid;
        public int ProductID2
        {
            get { return _productid2; }
            set { _productid2 = value; RaisePropertyChanged("ProductID2"); }
        }
        public string Detail2
        {
            get { return _detail2; }
            set { _detail2 = value; RaisePropertyChanged("Detail2"); }
        }
        public int Units2
        {
            get { return _units2; }
            set { _units2 = value; RaisePropertyChanged("Units2"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
        public bool Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Serialized"); }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        public bool Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public bool GenBatch
        {
            get { return _genbatch; }
            set { _genbatch = value; RaisePropertyChanged("GenBatch"); }
        }
        public bool GenPack
        {
            get { return _genpack; }
            set { _genpack = value; RaisePropertyChanged("GenPack"); }
        }
        public bool SetPack
        {
            get { return _setpack; }
            set { _setpack = value; RaisePropertyChanged("SetPack"); }
        }
        public int ProdFraID
        {
            get { return _prodfraid; }
            set { _prodfraid = value; RaisePropertyChanged("ProdFraID"); }
        }
        #endregion
    }
    #endregion

    #region dgTransProdDetail
    public class dgTransProdDetail : EdlDRO.dgProdSerDetail
    {
        private int _quantity;
        private string _msgerr;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public string MsgErr
        {
            get { return _msgerr; }
            set { _msgerr = value; RaisePropertyChanged("MsgErr"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProductID":
                    if (ProductID == 0 & Validate)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & (ProductID != 0 || Quantity != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WarehID":
                    if (WarehID == 0 & (ProductID != 0 || BatchID != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL DEPOSITO";
                    break;
                case "Quantity":
                    if ((Quantity > QtyDisp || Quantity < 1) & ProductID != 0 & Validate)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL AL STOCK DISPONIBLE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocTransProd
    public class cmDocTransProd : cmTransProd
    {
        public int PackCount = 0;
        public cmDocTransProd()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        public List<EdlDRO.enGS1Sep> GS1Separators = new List<EdlDRO.enGS1Sep>();
        public List<EdlDRO.enTraceCode> ActSerials = new List<EdlDRO.enTraceCode>();
        public EdlDRO.cmProdPack ProdPack = new cmProdPack();

        private string _printerlab;
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }

        #region ProductName1
        private string _productname1 = "";
        public string ProductName1
        {
            get { return _productname1; }
            set
            {
                _productname1 = value; RaisePropertyChanged("ProductName1");
                if (String.IsNullOrEmpty(_productname1))
                {
                    ProductID1 = 0;
                    Detail1 = "";
                    BatchID = 0;
                    Batch = "";
                    VtoDate = new DateTime(2001, 01, 01);
                    ElaDate = new DateTime(2001, 01, 01);
                    LabelGS1 = "";
                    Serie = "";
                    Gln = "";
                    SepUno = 0;
                    SepDos = 0;
                    WarehID = 0;
                    ResetList();
                }
            }
        }
        #endregion

        #region ProductName2
        private string _productname2 = "";
        public string ProductName2
        {
            get { return _productname2; }
            set
            {
                _productname2 = value; RaisePropertyChanged("ProductName2");
                if (String.IsNullOrEmpty(_productname2))
                {
                    ProductID2 = 0;
                    Detail2 = "";
                }
            }
        }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgTransProdDetail> Detail = new Edl256.FullObservableCollection<dgTransProdDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Products_CollectionChanged
        public Edl256.FullObservableCollection<dgSerProduct> Products = new Edl256.FullObservableCollection<dgSerProduct>();
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SusQuantity");
        }
        public int SupQuantity
        {
            get { return Products.Where(x => x.PackID != 0).GroupBy(x => x.PackID).ToList().Count; }
        }
        public int SusQuantity
        {
            get { return Products.Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Products != null) Products.Clear();
            if (GS1Separators != null) GS1Separators.Clear();
            if (ActSerials != null) ActSerials.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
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
            }
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Detail.Count; i++)
            {
                if (Detail[i].PackID != 0)
                {
                    retval = "PackID=" + Detail[i].PackID.ToString();
                    break;
                }
                if (Detail[i].SerialID != 0)
                {
                    retval = "SerialID=" + Detail[i].SerialID.ToString();
                    break;
                }
                if (Detail[i].ProductID != 0)
                {
                    retval = "ProductID=" + Detail[i].ProductID.ToString();
                    break;
                }

            }
            return retval;
        }
        #endregion
    }
    #endregion
}
