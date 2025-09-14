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
        #region Fields
        private DateTime _docdate;
        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private string _factipoid;
        private string _destyp="";
        private int _desid;
        private int _supplierid;
        private string _suppliername;
        private int _suppsttid;
        private string _laboratoryname;
        private string _cityname;
        private string _provcode;
        #endregion

        #region Properties
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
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
        public int FacItemID
        {
            get { return _facitemid; }
            set
            {
                _facitemid = value;
                RaisePropertyChanged("FacItemID");
                if (String.IsNullOrEmpty(_factipoid))
                {
                    _factipoid = Edl256.Helper.StrZero(_factypeid, 3) + Edl256.Helper.StrZero(_facitemid, 3);
                    RaisePropertyChanged("FacTipoID");
                }
            }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string FacTipoID
        {
            get { return _factipoid; }
            set
            {
                _factipoid = value;
                RaisePropertyChanged("FacTipoID");
                if (!String.IsNullOrEmpty(_factipoid) && _factipoid.Length == 6)
                {
                    _factypeid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(0, 3));
                    _facitemid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(3, 3));
                    RaisePropertyChanged("FacTypeID");
                    RaisePropertyChanged("FacItemID");
                }
            }
        }
        public string DesTyp
        {
            get { return _destyp; }
            set { _destyp = value; RaisePropertyChanged("DesTyp"); }
        }
        public int DesID
        {
            get { return _desid; }
            set { _desid = value; RaisePropertyChanged("DesID"); }
        }

        [Edl256.Help(HelpText = "EntityKey")]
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
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        #endregion

        #region ReportFileName
        public override string ReportFileName()
        {
            return DocTyp + "_" + Edl256.Helper.StrZero(DocID, 8);
        }
        #endregion
    }
}
