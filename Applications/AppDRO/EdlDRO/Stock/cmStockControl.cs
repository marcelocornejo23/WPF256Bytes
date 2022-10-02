using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region cmStockControl
    public class cmStockControl : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "SC";
        }
        private DateTime _docdate;
        private int _warehid;
        private string _warehname;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _ctempid;
        private string _ctempname;
        private string _producto;
        public string Producto
        {
            get { return _producto; }
            set { _producto = value; RaisePropertyChanged("Producto"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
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
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_productname))
                    RetVal = _productname.Trim() + (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
                return RetVal;
            }
        }
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set { _ctempname = value; RaisePropertyChanged("CTempName"); }
        }
    }
    #endregion

    #region dgStockControlVtos
    public class dgStockControlVtos : Edl256.dgRow
    {
        #region Fields
        private int _productid;
        private string _proddesc;
        private string _expdate;
        private int _qtysto;
        private int _qtycon;
        #endregion

        #region Properties
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProdDesc
        {
            get { return _proddesc; }
            set { _proddesc = value; RaisePropertyChanged("ProdDesc"); }
        }
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public int QtySto
        {
            get { return _qtysto; }
            set
            {
                _qtysto = value; RaisePropertyChanged("QtySto");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyCon
        {
            get { return _qtycon; }
            set
            {
                _qtycon = value; RaisePropertyChanged("QtyCon");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get { return _qtysto - QtyCon; }
        }
        public string Flag
        {
            get { return _qtysto > _qtycon ? "red" : ""; }
        }
        #endregion
    }
    #endregion

    #region dgStockControlResu
    public class dgStockControlResu : Edl256.dgRow
    {
        #region Fields
        private int _entityid;
        private string _description;
        private int _qtyres;
        #endregion

        #region Properties
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public int QtyRes
        {
            get { return _qtyres; }
            set { _qtyres = value; RaisePropertyChanged("QtyRes"); }
        }
        #endregion
    }
    #endregion

    #region dgStockControlProd
    public class dgStockControlProd : EdlDRO.dgProdSerDetail
    {
        private int _quantity;
        private bool _incidence;
        private bool _loss;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public bool Incidence
        {
            get { return _incidence; }
            set { _incidence = value; RaisePropertyChanged("Incidence"); }
        }
        public bool Loss
        {
            get { return _loss; }
            set { _loss = value; RaisePropertyChanged("Loss"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            if (!Serialized & !String.IsNullOrEmpty(ProductName))
            { }
            else
            {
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
                        if (Quantity < 1 & ProductID != 0 & Validate)
                            ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO";
                        break;
                }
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
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" +
                    SerialID.ToString() + "*" + LabelCode.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocStockControl
    public class cmDocStockControl : cmStockControl
    {
        public cmDocStockControl()
        {
            StockCont.CollectionChanged += StockCont_CollectionChanged;
            StockInci.CollectionChanged += StockInci_CollectionChanged;
            StockFalt.CollectionChanged += StockFalt_CollectionChanged;
            StockVtos.CollectionChanged += StockVtos_CollectionChanged;
            StockResu.CollectionChanged += StockResu_CollectionChanged;
        }

        #region Colecciones
        public Edl256.FullObservableCollection<dgStockControlProd> StockCont = new Edl256.FullObservableCollection<dgStockControlProd>();
        public Edl256.FullObservableCollection<dgStockControlProd> StockInci = new Edl256.FullObservableCollection<dgStockControlProd>();
        public Edl256.FullObservableCollection<dgStockControlProd> StockFalt = new Edl256.FullObservableCollection<dgStockControlProd>();
        public Edl256.FullObservableCollection<dgStockControlVtos> StockVtos = new Edl256.FullObservableCollection<dgStockControlVtos>();
        public Edl256.FullObservableCollection<dgStockControlResu> StockResu = new Edl256.FullObservableCollection<dgStockControlResu>();
        private void StockCont_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            foreach (dgStockControlProd item in StockCont.Where(x => x.Quantity>0 & !x.IsLocked))
            {
                bool IsFoundVto = false;
                foreach (dgStockControlVtos itev in StockVtos.Where(x => x.ProductID == item.ProductID & x.ExpDate == item.ExpDate))
                {
                    IsFoundVto = true;
                    itev.QtyCon += item.Quantity == 0 ? 1 : item.Quantity;
                }
                if (!IsFoundVto)
                {
                    StockVtos.Add(new dgStockControlVtos
                    {
                        ProductID = item.ProductID,
                        ProdDesc = item.ProdDesc,
                        ExpDate = item.ExpDate,
                        QtyCon = item.Quantity==0 ? 1 : item.Quantity
                    }); ;
                }
                bool Incidende = true;
                dgStockControlProd falt = new dgStockControlProd();
                foreach (dgStockControlProd itef in StockFalt.Where(x => x.SerialID == item.SerialID))
                {
                    Incidende = false;
                    falt = itef;
                }
                if (Incidende)
                    StockInci.Add(item);
                else
                {
                    StockFalt.Remove(falt);
                    StockResu.Where(x => x.EntityID == 1).First().QtyRes += item.Quantity;
                }
                item.IsLocked = true;
                item.Incidence = Incidende;
            }
            RaisePropertyChanged("SubQtyCon");
        }
        public int SubQtyCon
        {
            get { return StockCont.Select(x => x.Quantity).Sum(); }
        }
        private void StockInci_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            StockResu.Where(x => x.EntityID == 2).Update(x => x.QtyRes = StockInci.Select(y => y.Quantity).Sum());
            RaisePropertyChanged("SubQtyInc");
        }
        public int SubQtyInc
        {
            get { return StockInci.Select(x => x.Quantity).Sum(); }
        }
        private void StockFalt_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            StockResu.Where(x => x.EntityID == 3).Update(x => x.QtyRes = StockFalt.Select(y => y.Quantity).Sum());
            RaisePropertyChanged("SubQtyFal");
        }
        public int SubQtyFal
        {
            get { return StockFalt.Select(x => x.Quantity).Sum(); }
        }
        private void StockVtos_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtySto");
            RaisePropertyChanged("SumQtyCon");
            RaisePropertyChanged("SumQtyFal");
        }
        public int SumQtySto
        {
            get { return StockVtos.Where(x => x.ProductID != 0).Select(x => x.QtySto).Sum(); }
        }
        public int SumQtyCon
        {
            get { return StockVtos.Where(x => x.ProductID != 0).Select(x => x.QtyCon).Sum(); }
        }
        public int SumQtyFal
        {
            get { return StockVtos.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        private void StockResu_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyRes");
        }
        public int SumQtyRes
        {
            get { return StockResu.Select(x => x.QtyRes).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (StockCont != null) StockCont.Clear();
            if (StockInci != null) StockInci.Clear();
            if (StockFalt != null) StockFalt.Clear();
            if (StockVtos != null) StockVtos.Clear();
            if (StockResu != null)
            {
                StockResu.Clear();
                StockResu.Add(new dgStockControlResu { EntityID = 1, Description = "SERIES CORRECTAS" });
                StockResu.Add(new dgStockControlResu { EntityID = 2, Description = "SERIES CON INCIDENCIAS" });
                StockResu.Add(new dgStockControlResu { EntityID = 3, Description = "SERIES FALTANTES" });
                foreach (dgStockControlResu item in StockResu)
                {
                    item.QtyRes = 0;
                }
            }
        }
        #endregion
    }
    #endregion

    #region rpStockControl
    public class rpStockControl : Edl256.cmReps
    {
        public int StockID { get; set; }
        public int WarehID { get; set; }
        public int LaboratoryID { get; set; }
        public int ProductID { get; set; }
        public int CTempID { get; set; }
    }
    #endregion

    #region enStockControl
    public class enStockControl 
    {
        public DateTime DocDate { get; set; }
        public int DocID { get; set; }
        public int StockID { get; set; }
        public string StockName { get; set; }
        public int WarehID { get; set; }
        public string WarehName { get; set; }
        public int LaboratoryID { get; set; }
        public string LaboratoryName { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Detail { get; set; }
        public int CTempID { get; set; }
        public string CTempName { get; set; }
        public int QtySer { get; set; }
        public int QtyInc { get; set; }
        public int QtyLos { get; set; }
        public int QtyCon { get; set; }
        public int QtyTot { get; set; }
        public DateTime CreDate { get; set; }
        public string CreUser { get; set; }
    }
    #endregion
}
