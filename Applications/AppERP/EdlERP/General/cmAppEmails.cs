using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enEmailNotification
    public class enEmailNotification
    {
        public string InfTyp;
        public string DocTyp;
        public int EntityID;
        public string Email;
        public bool Active;
    }
    #endregion

    #region dgEmailContact
    public class dgEmailContact : Edl256.dgRow
    {
        private string _email;
        private bool _active;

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
                    if (String.IsNullOrEmpty(Email))
                        ErrorMsg = "DEBE INGRESAR LA DIRECCION DE EMAIL";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgEntityContact
    public class dgEntityContact : Edl256.dgRow
    {
        private string _inftyp;
        private string _doctyp;
        private string _infname;
        private int _entityid;

        #region Properties
        public string InfName
        {
            get { return _infname; }
            set { _infname = value; RaisePropertyChanged("InfName"); }
        }
        #endregion

        #region Validation Unique
        public string InfTyp
        {
            get { return _inftyp; }
            set
            {
                _inftyp = value;
                RaisePropertyChanged("InfTyp");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set
            {
                _doctyp = value;
                RaisePropertyChanged("DocTyp");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int EntityID
        {
            get { return _entityid; }
            set
            {
                _entityid = value;
                RaisePropertyChanged("EntityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return (String.IsNullOrEmpty(InfTyp) ? "" : InfTyp.ToString()) + "," +
                    (String.IsNullOrEmpty(DocTyp) ? "" : DocTyp.ToString()) + "," +
                    EntityID.ToString();
            }
        }
        #endregion

        public Edl256.FullObservableCollection<dgEmailContact> Emails = new Edl256.FullObservableCollection<dgEmailContact>();

        public dgEntityContact()
        {
            Emails.CollectionChanged += Emails_CollectionChanged;
        }

        private void Emails_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("EmailAddresses");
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
    }
    #endregion

    #region AppEmails
    public class AppEmails : Edl256.cmBaseINPC
    {
        public Edl256.FullObservableCollection<dgEntityContact> Contacts = new Edl256.FullObservableCollection<dgEntityContact>();
        public List<enEmailNotification> Emails = new List<enEmailNotification>();

        public AppEmails()
        {
            Contacts.CollectionChanged += Contacts_CollectionChanged;
        }

        private void Contacts_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Emails.Clear();
            foreach (dgEntityContact item in Contacts)
            {
                foreach (dgEmailContact email in item.Emails)
                {
                    Emails.Add(new enEmailNotification() {
                        InfTyp=item.InfTyp,
                        DocTyp=item.DocTyp,
                        EntityID=item.EntityID,
                        Email=email.Email,
                        Active=email.Active
                    });
                }
            }
        }

        #region ResetList
        public override void ResetList()
        {
            if (Contacts != null) Contacts.Clear();
        }
        #endregion
    }
    #endregion
}
