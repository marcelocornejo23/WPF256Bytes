using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    #region edFileType
    public class edFileType
    {
        public int FileTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region edFileTypeMe
    public class edFileTypeMe
    {
        public int MenuID { get; set; }
        public int FileTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region edFile
    public class edFile
    {
        public int FileID { get; set; }
        public string FileName { get; set; }
    }
    #endregion

    #region cmAttachFile
    public class cmAttacFile : Edl256.cmBaseINPC
    {
        private int _menuid;
        private int _filetypeid;
        private string _filetypename;
        private bool _deleteaftersave = true;
        public int MenuID
        {
            get { return _menuid; }
            set { _menuid = value; RaisePropertyChanged("MenuID"); }
        }
        public int FileTypeID
        {
            get { return _filetypeid; }
            set { _filetypeid = value; RaisePropertyChanged("FileTypeID"); }
        }
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public bool DeleteAfterSave
        {
            get { return _deleteaftersave; }
            set { _deleteaftersave = value; RaisePropertyChanged("DeleteAfterSave"); }
        }
    }
    #endregion

    #region dgFile
    public class dgFile : dgRow
    {
        private int _fileid;
        private string _name;
        private string _filename;
        private string _extension;
        private string _filepath;
        private int _filetypeid;
        private string _filetypename;
        private int _menuid;
        private string _menuname;
        private int _parentid;
        private byte[] _databinary;
        private string _creuser;
        private DateTime _credate;
        private bool _deleteaftersave = true;
        private bool _flagdelete;
        private bool _sendemail;

        #region Properties
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Extension
        {
            get { return _extension; }
            set { _extension = value; RaisePropertyChanged("Extension"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public string FilePath
        {
            get { return _filepath; }
            set { _filepath = value; RaisePropertyChanged("FilePath"); }
        }
        public int FileTypeID
        {
            get { return _filetypeid; }
            set { _filetypeid = value; RaisePropertyChanged("FileTypeID"); }
        }
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public int MenuID
        {
            get { return _menuid; }
            set { _menuid = value; RaisePropertyChanged("MenuID"); }
        }
        public string MenuName
        {
            get { return _menuname; }
            set { _menuname = value; RaisePropertyChanged("MenuName"); }
        }
        public int ParentID
        {
            get { return _parentid; }
            set { _parentid = value; RaisePropertyChanged("ParentID"); }
        }
        public byte[] DataBinary
        {
            get { return _databinary; }
            set { _databinary= value; RaisePropertyChanged("DataBinary"); }
        }
        public string CreUser
        {
            get { return _creuser; }
            set { _creuser = value; RaisePropertyChanged("CreUser"); }
        }
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
        public bool DeleteAfterSave
        {
            get { return _deleteaftersave; }
            set { _deleteaftersave = value; RaisePropertyChanged("DeleteAfterSave"); }
        }
        public bool SendEmail
        {
            get { return _sendemail; }
            set { _sendemail = value; RaisePropertyChanged("SendEmail"); }
        }
        public bool FlagDelete
        {
            get { return _flagdelete; }
            set
            {
                _flagdelete = value;
                RaisePropertyChanged("FlagDelete");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return (_flagdelete) ? "red": "";
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Name":
                    if (String.IsNullOrEmpty(Name))
                        ErrorMsg = "EL NOMBRE DEL ARCHIVO NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public int FileID
        {
            get { return _fileid; }
            set
            {
                _fileid = value;
                RaisePropertyChanged("FileID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return FileID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmAttachmentFile
    public class cmAttachmentFile : cmAttacFile
    {
        public Edl256.FullObservableCollection<dgFile> Files = new Edl256.FullObservableCollection<dgFile>();
    }
    #endregion
}