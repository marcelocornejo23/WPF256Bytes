using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    #region edUser
    public class edUser
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmUser
    public class cmUser : Edl256.cmBaseINPC
    {
        private int _userid;
        private string _username;
        private bool _active;
        private bool _enabled;
        private bool? _openmenu;
        private int _userprofileid;
        private int _usergroupid;
        private int _themeid;
        private string _themeskin;
        private string _email;
        private string _resolution;
        private int _formzoom;
        private bool? _docadmin;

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
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public bool? OpenMenu
        {
            get { return _openmenu; }
            set { _openmenu = value; RaisePropertyChanged("OpenMenu"); }
        }
        public bool? DocAdmin
        {
            get { return _docadmin; }
            set { _docadmin = value; RaisePropertyChanged("DocAdmin"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public int ThemeID
        {
            get { return _themeid; }
            set { _themeid = value; RaisePropertyChanged("ThemeID"); }
        }
        public string ThemeSkin
        {
            get { return _themeskin; }
            set { _themeskin = value; RaisePropertyChanged("ThemeSkin"); }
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
}