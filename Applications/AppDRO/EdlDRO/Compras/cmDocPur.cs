using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    public class cmDocPur : EdlDRO.cmDroDocs
    {
        private int _invtypeid;
        private int _factypeid;
        private int _desid;
        private int _supplierid;
        private string _suppliername;
        private string _provinceid;
        private string _cityname;
        private int _suppsttid;
        private int _laboratoryid;
        private string _laboratoryname;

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
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public int SuppSttID
        {
            get { return _suppsttid; }
            set { _suppsttid = value; RaisePropertyChanged("SuppSttID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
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
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public bool? LabFilter;
    }
}
