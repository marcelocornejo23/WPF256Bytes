using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region cnAdjustmentsAcc
    public class enAdjustmentsAcc: Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region cmAdjustmentsAcc
    public class cmAdjustmentsAcc : Edl256.cmDocs
    {
        public cmAdjustmentsAcc()
        {
            DocTyp = "AV";
        }

        public int InvTypeID = 1;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private DateTime _docdate;
        private int _customerid;
        private string _customername;
        private decimal _amount;
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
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
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
    }
    #endregion
}
