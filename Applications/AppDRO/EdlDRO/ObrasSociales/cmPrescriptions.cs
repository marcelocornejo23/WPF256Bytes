using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    #region cmPrescription
    public class cmPrescription : Edl256.cmDocs
    {
        public override void Init()
        {
            DocTyp = "PM";
        }

        #region Fields
        private string _presnumb;
        private DateTime _presdate;
        private string _authcode;
        private DateTime _authdate;
        private int _factypeid;
        private int _medinsid;
        private string _medinsname;
        private string _rnos;
        private int _memberid;
        private string _membername;
        private string _membcode;
        private int _diagnoseid;
        private int _physicianid;
        #endregion

        #region Properties
        public string PresNumb
        {
            get { return _presnumb; }
            set { _presnumb = value; RaisePropertyChanged("PresNumb"); }
        }
        public DateTime PresDate
        {
            get { return _presdate; }
            set { _presdate = value; RaisePropertyChanged("PresDate"); }
        }
        public string AuthCode
        {
            get { return _authcode; }
            set { _authcode = value; RaisePropertyChanged("AuthCode"); }
        }
        public DateTime AuthDate
        {
            get { return _authdate; }
            set { _authdate = value; RaisePropertyChanged("AuthDate"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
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
        public string RNOS
        {
            get { return _rnos; }
            set { _rnos = value; RaisePropertyChanged("RNOS"); }
        }
        public int MemberID
        {
            get { return _memberid; }
            set { _memberid = value; RaisePropertyChanged("MemberID"); }
        }
        public string MemberName
        {
            get { return _membername; }
            set { _membername = value; RaisePropertyChanged("MemberName"); }
        }
        public string MembCode
        {
            get { return _membcode; }
            set { _membcode = value; RaisePropertyChanged("MembCode"); }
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
        #endregion
    }
    #endregion
}
