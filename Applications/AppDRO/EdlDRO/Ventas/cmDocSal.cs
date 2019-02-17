using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    public class cmDocSal : EdlDRO.cmDroDocs
    {
        private int _invtypeid;
        private int _factypeid;
        private int _desid;
        private int _customerid;
        private string _customername;
        private string _provinceid;
        private string _cityname;
        private int _custsttid;
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int DesID
        {
            get { return _desid; }
            set { _desid = value; RaisePropertyChanged("DesID"); }
        }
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
        public string ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public int CustSttID
        {
            get { return _custsttid; }
            set { _custsttid = value; RaisePropertyChanged("CustSttID"); }
        }
    }
}
