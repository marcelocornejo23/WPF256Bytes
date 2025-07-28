using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    #region cmDocLink
    public class cmDocLink : Edl256.cmBaseINPC
    {
        public string FormID { get; set; }

        #region Fields
        private string _linkid;
        private string _datasource;
        private int _dataid;
        private string _fieldname;
        private string _urladdress;
        private string _name;
        private string _header;
        private int _usergroupid;
        private int _userprofileid;
        private int _userlevelid;
        private int _ordnum;
        private int _doctypeid;
        private string _doctypename;
        private int _docgroupid;
        private string _docgroupname;
        private bool _duplicate;
        private DateTime _expdate;
        private string _urlnewlink;
        private string _urlnavigate;
        private string _urlinilink;
        #endregion

        #region Properties
        public string LinkID
        {
            get { return _linkid; }
            set { _linkid = value; RaisePropertyChanged("LinkID"); }
        }
        public string DataSource
        {
            get { return _datasource; }
            set { _datasource = value; RaisePropertyChanged("DataSource"); }
        }
        public int DataID
        {
            get { return _dataid; }
            set { _dataid = value; RaisePropertyChanged("DataID"); }
        }
        public string FieldName
        {
            get { return _fieldname; }
            set { _fieldname = value; RaisePropertyChanged("FieldName"); }
        }
        public string UrlAddress
        {
            get { return _urladdress; }
            set { _urladdress = value; RaisePropertyChanged("UrlAddress"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Header
        {
            get { return _header; }
            set { _header = value; RaisePropertyChanged("Header"); }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; RaisePropertyChanged("UserLevelID"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        public string DocTypeName
        {
            get { return _doctypename; }
            set { _doctypename = value; RaisePropertyChanged("DocTypeName"); }
        }
        public int DocGroupID
        {
            get { return _docgroupid; }
            set { _docgroupid = value; RaisePropertyChanged("DocGroupID"); }
        }
        public string DocGroupName
        {
            get { return _docgroupname; }
            set { _docgroupname = value; RaisePropertyChanged("DocGroupName"); }
        }
        public bool Duplicate
        {
            get { return _duplicate; }
            set { _duplicate = value; RaisePropertyChanged("Duplicate"); }
        }
        public DateTime ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public string UrlNewLink
        {
            get { return _urlnewlink; }
            set { _urlnewlink = value; RaisePropertyChanged("UrlNewLink"); }
        }
        public string UrlNavigate
        {
            get { return _urlnavigate; }
            set { _urlnavigate = value; RaisePropertyChanged("UrlNavigate"); }
        }
        public string UrlIniLink
        {
            get { return _urlinilink; }
            set { _urlinilink = value; RaisePropertyChanged("UrlIniLink"); }
        }
        #endregion
    }
    #endregion
}
