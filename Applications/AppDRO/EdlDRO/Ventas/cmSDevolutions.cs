using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enDevolution
    public class enDevolution : Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmDevolution
    public class cmDevolution : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "DV";
        }

        #region Properties
        private DateTime _docdate;
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        #endregion

        #region Entidad
        private int _customerid;
        private string _customername;
        private string _provcode;
        private string _cityname;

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
        private string _cuit;
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        private string _ivaname;
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        private string _postalcode;
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }

        private string _provincename;
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        #endregion

        #region Agente
        private int _agentid;
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        private string _agentname;
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        #endregion

        #region DevDoc
        private int _ingid;
        private int _ordid;
        private string _devlet;
        private string _devdoc;
        private bool? _devfce;
        private int _devpto;
        private int _devnum;
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        public int OrdID
        {
            get { return _ordid; }
            set { _ordid = value; RaisePropertyChanged("OrdID"); }
        }
        public string DevLet
        {
            get { return _devlet; }
            set
            {
                _devlet = value;
                if (String.IsNullOrEmpty(_devdoc) & !String.IsNullOrEmpty(_devlet))
                {
                    switch (_devlet)
                    {
                        case "R":
                            _devdoc = "RV";
                            break;
                        case "X":
                            _devdoc = "AN";
                            break;
                        default:
                            _devdoc = "FC";
                            break;
                    }
                }
                RaisePropertyChanged("DevLet");
                RaisePropertyChanged("DevDoc");
            }
        }
        public string DevDoc
        {
            get { return _devdoc; }
            set
            {
                _devdoc = value;
                if (String.IsNullOrEmpty(_devlet) & !String.IsNullOrEmpty(_devdoc))
                {
                    switch (_devdoc)
                    {
                        case "RV":
                            _devlet = "R";
                            break;
                        case "AN":
                            _devlet = "X";
                            break;
                        default:
                            _devlet = "C";
                            break;
                    }
                }
                RaisePropertyChanged("DevDoc");
                RaisePropertyChanged("DevLet");
            }
        }
        public bool? DevFCE
        {
            get { return _devfce; }
            set { _devfce = value; RaisePropertyChanged("DevFCE"); }
        }
        public int DevPto
        {
            get { return _devpto; }
            set { _devpto = value; RaisePropertyChanged("DevPto"); }
        }
        public int DevNum
        {
            get { return _devnum; }
            set { _devnum = value; RaisePropertyChanged("DevNum"); }
        }
        #endregion
    }
    #endregion

    #region dgDevolutionDetail
    public class dgDevolutionDetail : EdlDRO.dgProdSerDetail
    {
        private int _qtying;
        private int _qtyrev;
        private int _qtydes;
        private int _qtyrdv;

        #region Properties
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyRev
        {
            get { return _qtyrev; }
            set
            {
                _qtyrev = value;
                if (_qtyrev > 0)
                {
                    _qtydes = _qtydes > 0 ? _qtying - _qtyrev : _qtydes;
                    _qtyrdv = _qtyrdv > 0 ? _qtying - _qtyrev : _qtyrdv;
                }
                RaisePropertyChanged("QtyRev");
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyRdv");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                if (_qtydes > 0)
                {
                    _qtyrev = _qtyrev > 0 ? _qtying - _qtydes : _qtyrev;
                    _qtyrdv = _qtyrdv > 0 ? _qtying - _qtydes : _qtyrdv;
                }
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyRev");
                RaisePropertyChanged("QtyRdv");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyRdv
        {
            get { return _qtyrdv; }
            set
            {
                _qtyrdv = value;
                if (_qtyrdv > 0)
                {
                    _qtyrev = _qtyrev > 0 ? _qtying - _qtyrdv : _qtyrev;
                    _qtydes = _qtydes > 0 ? _qtying - _qtyrdv : _qtydes;
                }
                RaisePropertyChanged("QtyRdv");
                RaisePropertyChanged("QtyRev");
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDis
        {
            get
            {
                int RetVal = QtyIng - QtyRev - QtyDes - QtyRdv;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (QtyIng > 0 & QtyDis < QtyIng)
                {
                    if (QtyIng > 0 & QtyDis == 0) retval = "red"; else retval = "yellow";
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
                case "ProductID":
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "QtyRev":
                    if ((QtyDis < 0 || QtyRev < 0) & ProductID != 0)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL A LAS UNIDADES DISPONIBLE";
                    break;
                case "QtyDes":
                    if ((QtyDis < 0 || QtyDes < 0) & ProductID != 0)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL A LAS UNIDADES DISPONIBLE";
                    break;
                case "QtyRdv":
                    if ((QtyDis < 0 || QtyRdv < 0) & ProductID != 0)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL A LAS UNIDADES DISPONIBLE";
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

    #region cmDocDevolution
    public class cmDocDevolution : cmDevolution
    {
        public cmDocDevolution()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDevolutionDetail> Detail = new Edl256.FullObservableCollection<dgDevolutionDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }

        public void TotalList()
        {
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyDis");
            RaisePropertyChanged("SumQtyRev");
            RaisePropertyChanged("SumQtyDes");
            RaisePropertyChanged("SumQtyRdv");
        }
        public int SumQtyIng
        {
            get { return Detail.Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyDis
        {
            get { return Detail.Select(x => x.QtyDis).Sum(); }
        }
        public int SumQtyRev
        {
            get { return Detail.Select(x => x.QtyRev).Sum(); }
        }
        public int SumQtyDes
        {
            get { return Detail.Select(x => x.QtyDes).Sum(); }
        }
        public int SumQtyRdv
        {
            get { return Detail.Select(x => x.QtyRdv).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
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
            int i = 0;
            foreach (dgDevolutionDetail item in Detail.OrderBy(x => x.ProductName).ThenBy(x => x.Detail)
                .ThenBy(x => x.VtoDate).ThenBy(x => x.Batch).ThenBy(x => x.TraceCode))
            {
                i++;
                item.Item = i;
            }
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
