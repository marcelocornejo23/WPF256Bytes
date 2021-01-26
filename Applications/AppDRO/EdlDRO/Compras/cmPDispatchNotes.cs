using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region cmDispatchNote
    public class cmDispatchNote : EdlDRO.Compras.cmDocPur
    {
        public override void Init()
        {
            DocTyp = "RC";
        }
        private DateTime _docdate;
        private int _agentid;
        private string _doclet;
        private int _docpto;
        private string _invlet;
        private int _invpto;
        private int _invnum;
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public string InvLet
        {
            get { return _invlet; }
            set { _invlet = value; RaisePropertyChanged("InvLet"); }
        }
        public int InvPto
        {
            get { return _invpto; }
            set { _invpto = value; RaisePropertyChanged("InvPto"); }
        }
        public int InvNum
        {
            get { return _invnum; }
            set { _invnum = value; RaisePropertyChanged("InvNum"); }
        }
    }
    #endregion

    #region dgDispatchNoteDetail
    public class dgDispatchNoteDetail : EdlDRO.dgProdStoDetail
    {
        private int _quantity;

        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
    }
    #endregion

    #region cmDocDispatchNote
    public class cmDocDispatchNote : cmDispatchNote
    {
        public cmDocDispatchNote()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Detail = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail })
                        .Select(y => new dgDispatchNoteDetail
                        {
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Quantity= y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
            }
            RaisePropertyChanged("SumQuantity");
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Pgroup = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQuantity");
        }
        public int SupQuantity
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SusQuantity");
            RaisePropertyChanged("FlagSnt");
        }
        public int SusQuantity
        {
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }

        public string FlagSnt
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
                int totinf = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.SNTInf).Select(x => x.Quantity).Sum();
                int tottra = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.TransNum > 0).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totinf == 0)
                        retval = "l";
                    else
                    {
                        if (tottra == 0)
                            retval = "r";
                        else
                            retval = totinf > tottra ? "y" : "g";
                    }
                }
                return retval;
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Pgroup != null) Pgroup.Clear();
            if (Series != null) Series.Clear();
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            if (Edl256.Helper.ConvertToBool(InEdition) || (Detail.Count > 0 && Detail[0].Item == 0))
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
