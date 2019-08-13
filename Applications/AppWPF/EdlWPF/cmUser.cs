using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enUser
    public class enUser
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmUser
    public class cmUser : Edl256.cmCRUD
    {
        private int _userid;
        private string _username;
        private bool? _active;
        private bool? _enabled;
        private bool? _openmenu;
        private int _userprofileid;
        private int _usergroupid;
        private int _themeid;
        private string _email;
        private string _resolution;
        private int _formzoom;
        private string _userprofilename;
        private string _usergroupname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
        public string UserName
        {
            get { return _username; }
            set { _username = value; RaisePropertyChanged("UserName"); }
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
        public bool? OpenMenu
        {
            get { return _openmenu; }
            set { _openmenu = value; RaisePropertyChanged("OpenMenu"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
        }
        public string UserProfileName
        {
            get { return _userprofilename; }
            set { _userprofilename = value; RaisePropertyChanged("UserProfileName"); }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public string UserGroupName
        {
            get { return _usergroupname; }
            set { _usergroupname = value; RaisePropertyChanged("UserGroupName"); }
        }
        public int ThemeID
        {
            get { return _themeid; }
            set { _themeid = value; RaisePropertyChanged("ThemeID"); }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string Resolution
        {
            get { return _resolution; }
            set { _resolution = value; RaisePropertyChanged("Resolution"); }
        }
        public int FormZoom
        {
            get { return _formzoom; }
            set { _formzoom = value; RaisePropertyChanged("FormZoom"); }
        }
    }
    #endregion

    #region rfUser
    public class rfUser : Edl256.cmReps
    {
        public int UserGroupID { get; set; }
        public int UserProfileID { get; set; }
    }
    #endregion
}
