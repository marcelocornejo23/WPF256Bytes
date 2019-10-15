using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Acreedores
{
    public class cmFacTypesEnt : EdlERP.Acreedores.cmFacTypesEnt
    {
        #region Properties
        public int StockID { get; set; }
        public int TemplateID { get; set; }
        public int DecPrice { get; set; }
        public bool UniPrice { get; set; }
        #endregion

        #region FacCommercials
        public decimal Discount3 { get; set; }
        public decimal Discount4 { get; set; }
        #endregion
    }

    public class cdFacType : EdlERP.Acreedores.cmFacType
    {
        #region Properties
        private int _stockid;
        private int _templateid;
        private int _decprice;
        private bool _uniprice;

        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
        }
        #endregion

        #region FacCommercials
        private decimal _discount3;
        private decimal _discount4;
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal Discount4
        {
            get { return _discount4; }
            set { _discount4 = value; RaisePropertyChanged("Discount4"); }
        }
        #endregion
    }

    public class dgFacTypesEnt : EdlERP.Acreedores.dgFacTypesEnt
    {
        #region Properties
        private int _stockid;
        private int _templateid;
        private int _decprice;
        private bool _uniprice;

        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
        }
        #endregion

        #region FacCommercials
        private decimal _discount3;
        private decimal _discount4;
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal Discount4
        {
            get { return _discount4; }
            set { _discount4 = value; RaisePropertyChanged("Discount4"); }
        }
        #endregion
    }
}
