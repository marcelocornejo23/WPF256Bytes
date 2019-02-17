using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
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
    public partial class ucTesting8 : Wpf256.bcChildWindow
    {
        public ucTesting8()
        {
            InitializeComponent();
            ObservableCollection<Job2> jb2 = new ObservableCollection<Job2>();
            jb2.Add(new Job2() { JobName = "Job1", JobNumber = "001" });
            jb2.Add(new Job2() { JobName = "Job2", JobNumber = "002" });
            jb2.Add(new Job2() { JobName = "Job3", JobNumber = "003" });
            dgbing.DataContext = jb2;

        }

    }

    public class Job2 : NotificationProcesstt
    {
        private string _JobName = string.Empty;
        public string JobName
        {
            get { return _JobName; }
            set
            {
                if (_JobName != value)
                {
                    _JobName = value;
                    RaisePropertyChanged("JobName");
                }
            }
        }

        private string _JobNumber = string.Empty;
        public string JobNumber
        {
            get { return _JobNumber; }
            set
            {
                if (_JobNumber != value)
                {
                    _JobNumber = value;
                    RaisePropertyChanged("JobNumber");
                }
            }
        }

        private ObservableCollection<Employee> _Employees;
        public ObservableCollection<Employee> Employees
        {
            get { return _Employees; }
            set
            {
                if (_Employees != value)
                {
                    if (_Employees != value)
                    {
                        _Employees = value;
                        RaisePropertyChanged("Employees");
                    }
                }
            }
        }

        public Job2()
        {
            Employees = new ObservableCollection<Employee>();
            Employees.Add(new Employee() { IsChecked = "000", EmployeeName = "Tes1" });
            Employees.Add(new Employee() { IsChecked = "1111", EmployeeName = "Tes2" });
        }
    }

    public class Employee : NotificationProcesstt
    {
        private string _EmployeeName = string.Empty;
        public string EmployeeName
        {
            get { return _EmployeeName; }
            set
            {
                if (_EmployeeName != value)
                {
                    _EmployeeName = value;
                    RaisePropertyChanged("EmployeeName");
                }
            }
        }

        private string _IsChecked = "";
        public string IsChecked
        {
            get { return _IsChecked; }
            set
            {
                if (_IsChecked != value)
                {
                    _IsChecked = value;
                    RaisePropertyChanged("IsChecked");
                }
            }
        }
    }


    public class NotificationProcesstt : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void RaisePropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
