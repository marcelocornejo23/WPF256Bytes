using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enEvent
    {
        public int EventID { get; set; }
        public int EventTypeID { get; set; }
        public string EventTypeName { get; set; }
        public int ATypeNID { get; set; }
        public string ATypeNName { get; set; }
        public int ATypeSID { get; set; }
        public string ATypeSName { get; set; }
        public int ATypeTID { get; set; }
        public string ATypeTName { get; set; }
    }

    public class cmEvent : Edl256.cmCRUD
    {
        private int _eventid;
        private int _eventtypeid;
        private string _eventtypename;
        private int _atypenid;
        private string _atypenname;
        private int _atypesid;
        private string _atypesname;
        private int _atypetid;
        private string _atypetname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int EventID
        {
            get { return _eventid; }
            set { _eventid = value; RaisePropertyChanged("EventID"); }
        }
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public string EventTypeName
        {
            get { return _eventtypename; }
            set { _eventtypename = value; RaisePropertyChanged("EventTypeName"); }
        }
        public int ATypeNID
        {
            get { return _atypenid; }
            set { _atypenid = value; RaisePropertyChanged("ATypeNID"); }
        }
        public string ATypeNName
        {
            get { return _atypenname; }
            set { _atypenname = value; RaisePropertyChanged("ATypeNName"); }
        }
        public int ATypeSID
        {
            get { return _atypesid; }
            set { _atypesid = value; RaisePropertyChanged("ATypeSID"); }
        }
        public string ATypeSName
        {
            get { return _atypesname; }
            set { _atypesname = value; RaisePropertyChanged("ATypeSName"); }
        }
        public int ATypeTID
        {
            get { return _atypetid; }
            set { _atypetid = value; RaisePropertyChanged("ATypeTID"); }
        }
        public string ATypeTName
        {
            get { return _atypetname; }
            set { _atypetname = value; RaisePropertyChanged("ATypeTName"); }
        }
    }
}
