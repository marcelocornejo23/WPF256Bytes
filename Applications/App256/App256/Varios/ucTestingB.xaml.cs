using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;

namespace App256
{
    public partial class ucTestingB : Wpf256.bcChildWindow
    {
        public ucTestingB()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        public ObservableCollection<PersonVM> PersonList = new ObservableCollection<PersonVM>();

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            myDataGrid.ItemsSource = PersonList;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class PersonVM : IDataErrorInfo, INotifyPropertyChanged
    {
        private static readonly Regex MyNameEx = new Regex(@"^[A-Za-z ]+$");

        private string myFirstName;
        private string myLastName;
        private Boolean myHasJob;
        private String myJobName;

        #region Properties

        public string FirstName
        {
            get
            {
                return myFirstName;
            }
            set
            {
                myFirstName = value;
                NotifyErrorChanged();
            }
        }

        public string LastName
        {
            get
            {
                return myLastName;
            }
            set
            {
                myLastName = value;
                NotifyErrorChanged();
            }
        }

        public Boolean HasJob
        {
            get
            {
                return myHasJob;
            }
            set
            {
                myHasJob = value;
                NotifyPropertyChanged("JobName");
                NotifyErrorChanged();
            }
        }

        public string JobName
        {
            get
            {
                return myJobName;
            }
            set
            {
                myJobName = value;
                NotifyErrorChanged();
            }
        }

        #endregion

        #region Methods

        private void NotifyPropertyChanged(String property)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(property));
        }

        private void NotifyErrorChanged()
        {
            NotifyPropertyChanged("Error");
        }

        #endregion

        #region IDataErrorInfo Members

        public string Error
        {
            get
            {
                StringBuilder error = new StringBuilder();

                // iterate over all of the properties
                // of this object - aggregating any validation errors
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(this);
                foreach (PropertyDescriptor prop in props)
                {
                    String propertyError = this[prop.Name];
                    if (propertyError != string.Empty)
                    {
                        error.Append((error.Length != 0 ? ", " : "") + propertyError);
                    }
                }

                return error.Length == 0 ? null : error.ToString();
            }
        }

        public string this[string columnName]
        {
            get
            {
                // apply property level validation rules
                if (columnName == "FirstName")
                {
                    if (String.IsNullOrEmpty(this.FirstName))
                        return "First Name needs to be filled";

                    if (!MyNameEx.Match(this.FirstName).Success)
                        return "First Name may only contain characters or spaces";
                }

                if (columnName == "LastName")
                {
                    if (String.IsNullOrEmpty(this.LastName))
                        return "Last Name needs to be filled";

                    if (!MyNameEx.Match(this.LastName).Success)
                        return "Last Name may only contain characters or spaces";
                }

                // Method ValidateJob applies object level validation. In this example the consistency 
                // of the properties HasJob and JobName is checked on object level. An error is 
                // announced for JobName only. Otherwise the red error border would be presented for 
                // the JobName and the HasJob field and the error correction would be inconvenient 
                // for the user - try it out by uncommenting following line
                // if (columnName == "JobName" || columnName == "HasJob")
                if (columnName == "JobName")
                {
                    return ValidateJob();
                }

                return "";
            }
        }

        private string ValidateJob()
        {
            if (!this.HasJob && !String.IsNullOrEmpty(this.JobName))
            {
                return "Job Name is given, but Job Flag is not set!";
            }
            if (this.HasJob && String.IsNullOrEmpty(this.JobName))
            {
                return "Job Name is not given, but Job Flag is set!";
            }
            return "";
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}