using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enMember
    {
        public int MemberID { get; set; }
        public string Name { get; set; }
        public string MembCode { get; set; }
        public bool Active { get; set; }
    }

    public class cmMember : Edl256.cmCRUD
    {
        #region Fields
        private int _memberid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private string _membcode;
        private int _medinsid;
        private string _medinsname;
        private int _agentid;
        private int _diagnoseid;
        private int _physicianid;
        private string _cuil;
        private string _dni;
        private int _cityid;
        private string _postalcode;
        private string _provcode;
        private string _provincename;
        private string _cityname;
        private string _citypostalcode;
        private string _addressstreet;
        private string _addressnumber;
        private int _addressfloor;
        private string _addressnote;
        private string _email;
        private string _phone;
        private string _whatsapp;
        private string _contact;
        private string _note;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "PrimaryKey")]
        public int MemberID
        {
            get { return _memberid; }
            set { _memberid = value; RaisePropertyChanged("MemberID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string MembCode
        {
            get { return _membcode; }
            set { _membcode = value; RaisePropertyChanged("MembCode"); }
        }
        public int MedInsID
        {
            get { return _medinsid; }
            set { _medinsid = value; RaisePropertyChanged("MedInsID"); }
        }
        public string MedInsName
        {
            get { return _medinsname; }
            set { _medinsname = value; RaisePropertyChanged("MedInsName"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int DiagnoseID
        {
            get { return _diagnoseid; }
            set { _diagnoseid = value; RaisePropertyChanged("DiagnoseID"); }
        }
        public int PhysicianID
        {
            get { return _physicianid; }
            set { _physicianid = value; RaisePropertyChanged("PhysicianID"); }
        }
        public string Cuil
        {
            get { return _cuil; }
            set { _cuil = value; RaisePropertyChanged("Cuil"); }
        }
        public string Dni
        {
            get { return _dni; }
            set { _dni = value; RaisePropertyChanged("Dni"); }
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
        public string AddressNote
        {
            get { return _addressnote; }
            set { _addressnote = value; RaisePropertyChanged("AddressNote"); }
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
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }

        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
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
        public string Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; RaisePropertyChanged("Phone"); }
        }
        public string WhatsApp
        {
            get { return _whatsapp; }
            set { _whatsapp = value; RaisePropertyChanged("WhatsApp"); }
        }
        public string Contact
        {
            get { return _contact; }
            set { _contact = value; RaisePropertyChanged("Contact"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        #endregion
    }
}
