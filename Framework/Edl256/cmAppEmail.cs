using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    #region dgEmailContact
    public class dgEmailContact : Edl256.dgRow
    {
        private string _email;
        private bool _active = true;

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        public string Email
        {
            get { return _email; }
            set
            {
                _email = value;
                RaisePropertyChanged("Email");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return String.IsNullOrEmpty(Email) ? "" : Email.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Email":
                    if (String.IsNullOrEmpty(_email))
                        ErrorMsg = "DEBE INGRESAR LA DIRECCION DE EMAIL";
                    else
                    {
                        if (!Edl256.Helper.IsValidEmail(_email))
                        {
                            ErrorMsg = "LA DIRECCION DE EMAIL NO ES VALIDA";
                        }
                    }
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmEntityContact
    public class cmEntityContact : Edl256.cmBaseINPC
    {
        #region Properties
        private string _emailsubject;
        private string _emailbody;
        private bool _emailsendattachments;
        private string _inftyp = "D";
        private string _doctyp;
        private int _entityid;

        public string EmailSubject
        {
            get { return _emailsubject; }
            set { _emailsubject = value; RaisePropertyChanged("EmailSubject"); }
        }
        public string EmailBody
        {
            get { return _emailbody; }
            set { _emailbody = value; RaisePropertyChanged("EmailBody"); }
        }
        public bool EmailSendAttachments
        {
            get { return _emailsendattachments; }
            set { _emailsendattachments = value; RaisePropertyChanged("EmailSendAttachments"); }
        }
        public string InfTyp
        {
            get { return _inftyp; }
            set { _inftyp = value; RaisePropertyChanged("InfTyp"); }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        #endregion

        public List<string> EmailAttachments = new List<string>();

        public Edl256.FullObservableCollection<dgEmailContact> Emails = new Edl256.FullObservableCollection<dgEmailContact>();

        public cmEntityContact()
        {
            Emails.CollectionChanged += Emails_CollectionChanged;
        }

        private void Emails_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("EmailAddresses");
            RaisePropertyChanged("Total");
        }

        public string EmailAddresses
        {
            get
            {
                string RetVal = "";
                foreach (dgEmailContact item in Emails)
                {
                    if (item.Active)
                        RetVal += item.Email + ";";
                }
                if (RetVal.Length > 0)
                    RetVal = RetVal.Substring(0, RetVal.Length - 1);
                return RetVal;
            }
        }

        public int Total
        {
            get { return Emails.Count;}
        }

        #region ResetList
        public override void ResetList()
        {
            if (EmailAttachments != null) EmailAttachments.Clear();
            if (Emails != null) Emails.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Emails.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
