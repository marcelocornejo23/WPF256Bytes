using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    public class edUser
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
    }

    #region dgGroupLevelUser
    public class dgGroupLevelUser : dgRowCrud
    {
        private int _usergroupid;
        private string _usergroupname;
        private int _userlevelid;
        private string _userlevelname;
        private int _userid;
        private string _username;
        private bool? _include;

        #region Properties
        public string UserGroupName
        {
            get { return _usergroupname; }
            set { _usergroupname = value; RaisePropertyChanged("UserGroupName"); }
        }
        public string UserLevelName
        {
            get { return _userlevelname; }
            set { _userlevelname = value; RaisePropertyChanged("UserLevelName"); }
        }
        public string UserName
        {
            get { return _username; }
            set { _username = value; RaisePropertyChanged("UserName"); }
        }
        public bool? Include
        {
            get { return _include; }
            set
            {
                _include = value;
                RaisePropertyChanged("Include");
                RaisePropertyChanged("Exclude");
            }
        }
        public bool? Exclude
        {
            get { return !_include; }
        }
        #endregion

        #region Validation Unique
        public int UserGroupID
        {
            get { return _usergroupid; }
            set
            {
                _usergroupid = value;
                RaisePropertyChanged("UserGroupID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set
            {
                _userlevelid = value;
                RaisePropertyChanged("UserLevelID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int UserID
        {
            get { return _userid; }
            set
            {
                _userid = value;
                RaisePropertyChanged("UserID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return UserGroupID.ToString() + UserLevelID.ToString() + UserID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "UserID":
                    if (UserID == 0 & UserGroupID == 0 & UserLevelID == 0)
                        ErrorMsg = "DEBE SELECCIONAR UN GRUPO, NIVEL O USUARIO";
                    break;
                case "Include":
                    if (Include == null)
                        ErrorMsg = "DEBE INDICAR SI ESTE RENGLON SE INCLUYE O SE EXCLUYE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}