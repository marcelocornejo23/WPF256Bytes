using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bdl256;
using Wpf256;

namespace App256
{
    public partial class ucTesting6 : Wpf256.bcChildWindow
    {
        public ucTesting6()
        {
            DataContext = new App256.cmTesting6();
            InitializeComponent();
            Loaded += OnLoaded;
            App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
            dtgAfipCuits.ItemsSource = obj.AfipCuits;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
            obj.Testing = false;
            obj.SqlCommand = "Select EntityID=CustomerID,EntityName=Name,Cuit From [SQL2016].[ERPRosfar].[Sales].[Customers] Where Active=1";
            Init();
        }
        #endregion

        #region Init
        private void Init()
        {
            App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
            obj.AfipCuits.Clear();
            btnSearch.IsEnabled = true;
            btnCancel.IsEnabled = false;
            btnProces.IsEnabled = false;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
                btnSearch.IsEnabled = false;
                btnCancel.IsEnabled = true;
                btnProces.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnCancel
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Init();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnProces
        private void btnProces_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
                Init();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region dgAfipCuit
    public class dgAfipCuit : Edl256.dgRow
    {
        private int _entityid;
        private string _entityname;
        private string _cuit;
        private string _razonsocial;
        private string _actividad;
        private string _estado;

        #region Validation Unique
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
                return EntityID.ToString();
            }
        }
        #endregion

        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string RazonSocial
        {
            get { return _razonsocial; }
            set { _razonsocial = value; RaisePropertyChanged("RazonSocial"); }
        }
        public string Actividad
        {
            get { return _actividad; }
            set { _actividad = value; RaisePropertyChanged("Actividad"); }
        }
        public string Estado
        {
            get { return _estado; }
            set
            {
                _estado = value;
                RaisePropertyChanged("Estado");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(Estado))
                {
                    if (Estado.ToLower() == "invalido")
                        RetVal = "red";
                }
                return RetVal;
            }
        }
    }
    #endregion

    #region cmTesting6
    public class cmTesting6 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private string _sqlcommand;
        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public string SqlCommand
        {
            get { return _sqlcommand; }
            set { _sqlcommand = value; RaisePropertyChanged("SQLCommand"); }
        }

        public Edl256.FullObservableCollection<dgAfipCuit> AfipCuits = new Edl256.FullObservableCollection<dgAfipCuit>();

        private void AfipCuits_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTotal");
            RaisePropertyChanged("SumValid");
            RaisePropertyChanged("SumError");
        }

        #region SubTotales
        public decimal SumTotal
        {
            get { return AfipCuits.Select(x => x.EntityID).Count(); }
        }
        public decimal SumValid
        {
            get { return AfipCuits.Where(x => x.Flag == "").Select(x => x.EntityID).Count(); ; }
        }
        public decimal SumError
        {
            get { return AfipCuits.Where(x => x.Flag != "").Select(x => x.EntityID).Count(); ; }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (AfipCuits != null) AfipCuits.Clear();
        }
        #endregion
    }
    #endregion
}