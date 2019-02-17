using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLog
{
    #region enResources
    public class enPrinter
    {
        public string Name { get; set; }
        public string Printer { get; set; }
        public bool InLocation { get; set; }
        public string Location { get; set; }
        public bool IsDefaultPrinter { get; set; }
        public bool IsNetworkPrinter { get; set; }
    }
    public abstract class cmBaseINot : INotifyPropertyChanged
    {
        #region Implementacion INotifyPropertyChanged
        protected void RaisePropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;

            if (handler != null)
            {
                handler(this,
                        new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion
    }
    public class enResources : cmBaseINot
    {
        private string _username;
        private string _computername;
        private string _computerlocation;
        private string _computerdescription;
        private string _ipaddress;
        private string _logicaldisks;
        private string _printers;
        private string _defaultprinter;

        public string UserName
        {
            get { return _username; }
            set
            {
                _username = value;
                RaisePropertyChanged("UserName");
                RaisePropertyChanged("UserLog");
            }
        }
        public string UserLog
        {
            get
            {
                if (String.IsNullOrEmpty(_username))
                    return "";
                else
                    return _username.ToUpper();
            }
        }
        public string ComputerName
        {
            get { return _computername; }
            set { _computername = value; RaisePropertyChanged("ComputerName"); }
        }
        public string ComputerLocation
        {
            get { return _computerlocation; }
            set { _computerlocation = value; RaisePropertyChanged("ComputerLocation"); }
        }

        public string ComputerDescription
        {
            get { return _computerdescription; }
            set
            {
                _computerdescription = value;
                RaisePropertyChanged("ComputerDescription");
                RaisePropertyChanged("ComputerDefPrn");
            }
        }
        public string ComputerDefPrn
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(ComputerDescription))
                {
                    if (ComputerDescription.Contains("PREDETERMINADA"))
                    {
                        RetVal = ComputerDescription.Replace("PREDETERMINADA", "");
                        RetVal = RetVal.Replace("-", "").TrimStart().TrimEnd();
                    }
                }
                return RetVal;
            }
        }
        public string IpAddress
        {
            get { return _ipaddress; }
            set { _ipaddress = value; RaisePropertyChanged("IpAddress"); }
        }
        public string LogicalDisks
        {
            get { return _logicaldisks; }
            set { _logicaldisks = value; RaisePropertyChanged("LogicalDisks"); }
        }
        public string Printers
        {
            get { return _printers; }
            set { _printers = value; RaisePropertyChanged("Printers"); }
        }
        public string DefaultPrinter
        {
            get { return _defaultprinter; }
            set { _defaultprinter = value; RaisePropertyChanged("DefaultPrinter"); }
        }
    }
    #endregion
}
