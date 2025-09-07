using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region enAdjustmentsAcc
    public class enAdjustmentsAcc: Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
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
            DocTyp = "AC";
        }

        public int InvTypeID = 1;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private DateTime _docdate;
        private int _supplierid;
        private string _suppliername;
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
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
    }
    #endregion
}
