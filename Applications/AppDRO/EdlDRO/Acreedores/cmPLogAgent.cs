using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enPLogAgent
    public class enPLogAgent
    {
        public int LogAgentID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool GlnActive { get; set; }
        public string ProvinceID { get; set; }
        public int CityID { get; set; }
        public string CityName { get; set; }
        public string PostalCode { get; set; }
        public string Address { get; set; }
        public string AddressNote { get; set; }
        public string Cuit { get; set; }
        public string Gln { get; set; }
        public int ATypeID { get; set; }
        public string ATypeName { get; set; }
        public int OrdNum { get; set; }
    }
    #endregion

    #region dgLogAgentSupp
    public class dgLogAgentSupp : Edl256.dgRowCrud
    {
        private int _logagentid;
        private string _logagentname;
        private string _gln;
        private string _city;
        private bool _active;
        private int _ordnum;

        #region Properties
        public string LogAgentName
        {
            get { return _logagentname; }
            set { _logagentname = value; RaisePropertyChanged("LogAgentName"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string City
        {
            get { return _city; }
            set { _city = value; RaisePropertyChanged("City"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        #endregion

        #region Validation Unique
        public int LogAgentID
        {
            get { return _logagentid; }
            set
            {
                _logagentid = value;
                RaisePropertyChanged("LogAgentID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return LogAgentID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "LogAgentID":
                    if (LogAgentID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL AGENTE LOGISTICO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgLaboratoriesSupp
    public class dgLaboratoriesSupp : Edl256.dgRowCrud
    {
        private int _laboratoryid;
        private string _laboratoryname;
        private bool _active;
        private int _supppayid;
        private string _supppayname;

        #region Properties
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }
        public string SuppPayName
        {
            get { return _supppayname; }
            set { _supppayname = value; RaisePropertyChanged("SuppPayName"); }
        }
        #endregion

        #region Validation Unique
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set
            {
                _laboratoryid = value;
                RaisePropertyChanged("LaboratoryID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return LaboratoryID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "LaboratoryID":
                    if (LaboratoryID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL LABORATORIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmPLogAgent
    public class cmPLogAgent : Edl256.cmCRUD
    {
        private int _logagentid;
        private string _name;
        private bool? _active;
        private string _cuit;
        private int _ivaid;
        private string _gln;
        private bool? _glnactive;
        private int _atypeid;
        private int _cityid;
        private string _postalcode;
        private string _provinceid;
        private string _cityname;
        private string _citypostalcode;
        private string _addressstreet;
        private string _addressnumber;
        private int _addressfloor;
        private string _addressnote;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int LogAgentID
        {
            get { return _logagentid; }
            set { _logagentid = value; RaisePropertyChanged("LogAgentID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public bool? GlnActive
        {
            get { return _glnactive; }
            set { _glnactive = value; RaisePropertyChanged("GlnActive"); }
        }
        public string AddressStreet
        {
            get { return _addressstreet; }
            set
            {
                _addressstreet = value;
                RaisePropertyChanged("AddressStreet");
                RaisePropertyChanged("Address");
            }
        }
        public string AddressNumber
        {
            get { return _addressnumber; }
            set
            {
                _addressnumber = value;
                RaisePropertyChanged("AddressNumber");
                RaisePropertyChanged("Address");
            }
        }
        public int AddressFloor
        {
            get { return _addressfloor; }
            set
            {
                _addressfloor = value;
                RaisePropertyChanged("AddressFloor");
                RaisePropertyChanged("Address");
            }
        }
        public string Address
        {
            get
            {
                string retval = "";
                if (!String.IsNullOrEmpty(_addressstreet))
                    retval = retval + _addressstreet.Trim();
                if (!String.IsNullOrEmpty(_addressnumber))
                    retval = retval + " " + _addressnumber.Trim();
                if (_addressfloor != 0)
                    retval = retval + " " + _addressfloor.ToString().Trim();
                return retval.Trim();
            }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }

        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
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
        public string CityPostalCode
        {
            get { return _citypostalcode; }
            set { _citypostalcode = value; RaisePropertyChanged("CityPostalCode"); }
        }
        public string AddressNote
        {
            get { return _addressnote; }
            set { _addressnote = value; RaisePropertyChanged("AddressNote"); }
        }
    }
    #endregion
}

