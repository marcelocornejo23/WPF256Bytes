using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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
            obj.SqlCommand = "Select EntityID=SupplierID,EntityName=Name,Cuit From [SQL2016].[ERPRosfar].[Purchasing].[Suppliers] Where Active=1";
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
            btnCancel.Content = "CANCELAR";
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
                brEntities oBrl = new brEntities();
                oBrl.GetData(obj.AfipCuits, obj.SqlCommand);
                btnSearch.IsEnabled = false;
                btnCancel.IsEnabled = true;
                btnProces.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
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
                WslAfipPCuit.Client client = new WslAfipPCuit.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWaws"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                    obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                    Wpf256.bcApplication._UserLog);
                btnProces.IsEnabled = false;
                btnCancel.Content = "FINALIZAR";
                pgbProcess.Begin(obj.AfipCuits.Count);
                int index = 0;
                foreach (dgAfipCuit item in obj.AfipCuits)
                {
                    index++;
                    //int milliseconds = 10;
                    //Thread.Sleep(milliseconds);
                    WslAfipPCuit.enRetVal RetVal = client.CheckCuit(item.Cuit);
                    item.Valido = RetVal.IsValid;
                    item.RazonSocial = RetVal.RazonSocial;
                    item.Actividad = RetVal.Actividad;
                    item.MsgError = RetVal.MsgError;
                    item.Estado = RetVal.Estado;
                    obj.SetTotales();
                    dtgAfipCuits.SelectedIndex = index;
                    dtgAfipCuits.ScrollIntoView(dtgAfipCuits.SelectedItem);
                    pgbProcess.Update(index);
                    //if (index == 50)
                    //{
                    //    break;
                    //}
                }
                List<dgAfipCuit> CuitErrors = new List<dgAfipCuit>();
                CuitErrors.AddRange(obj.AfipCuits.Where(x => x.Estado != "ACTIVO"));
                //List<Edl256.enXlsRow> colXlsRows = new List<Edl256.enXlsRow>();
                //foreach (dgAfipCuit item in CuitErrors)
                //{
                //    Edl256.enXlsCell cel1 = new Edl256.enXlsCell({ Value=item.EntityID.ToString()});
                //    cel.Value
                //    Edl256.enXlsRow xls=new Edl256.enXlsRow({ c})
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                pgbProcess.End();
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
        private string _msgerror;
        private string _estado;
        private bool? _valido;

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
        public string Estado
        {
            get { return _estado; }
            set
            {
                _estado = value;
                RaisePropertyChanged("Estado");
                RaisePropertyChanged("MsgResult");
                RaisePropertyChanged("Flag");
            }
        }
        public string Actividad
        {
            get { return _actividad; }
            set
            {
                _actividad = value;
                RaisePropertyChanged("Actividad");
                RaisePropertyChanged("MsgResult");
            }
        }
        public string MsgError
        {
            get { return _msgerror; }
            set
            {
                _msgerror = value;
                RaisePropertyChanged("MsgError");
                RaisePropertyChanged("MsgResult");
            }
        }
        public bool? Valido
        {
            get { return _valido; }
            set
            {
                _valido = value;
                RaisePropertyChanged("Valido");
                RaisePropertyChanged("MsgResult");
                RaisePropertyChanged("Flag");
            }
        }
        public string MsgResult
        {
            get
            {
                string RetVal = "";
                if (Valido != null)
                {
                    if (Estado=="ACTIVO")
                        RetVal = Actividad;
                    else
                        RetVal = MsgError;
                }
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string RetVal = "";
                if (Valido!=null)
                {
                    if (Estado == "ACTIVO")
                        RetVal = "green";
                    else
                    {
                        if (Estado == "INVALIDO")
                            RetVal = "red";
                        else
                            RetVal = "yellow";
                    }
                }
                return RetVal;
            }
        }
    }
    #endregion

    #region cmTesting6
    public class cmTesting6 : Edl256.cmBaseINPC
    {
        #region Fields
        private bool _testing;
        private string _sqlcommand;
        #endregion

        #region Properties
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
        #endregion

        #region Collections
        public Edl256.FullObservableCollection<dgAfipCuit> AfipCuits = new Edl256.FullObservableCollection<dgAfipCuit>();

        public cmTesting6()
        {
            AfipCuits.CollectionChanged += AfipCuits_CollectionChanged;
        }
        private void AfipCuits_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTotal");
        }
        public void SetTotales()
        {
            RaisePropertyChanged("SumValid");
            RaisePropertyChanged("SumWarning");
            RaisePropertyChanged("SumError");
        }
        #endregion

        #region SubTotales
        public decimal SumTotal
        {
            get { return AfipCuits.Select(x => x.EntityID).Count(); }
        }
        public decimal SumValid
        {
            get { return AfipCuits.Where(x => x.Flag=="green").Select(x => x.EntityID).Count() ; }
        }
        public decimal SumWarning
        {
            get { return AfipCuits.Where(x => x.Flag == "yellow").Select(x => x.EntityID).Count(); }
        }
        public decimal SumError
        {
            get { return AfipCuits.Where(x => x.Flag=="red").Select(x => x.EntityID).Count() ; }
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

    public class brEntities
    {
        #region GetData
        public void GetData(Edl256.FullObservableCollection<dgAfipCuit> oCollection, string SQLCommand)
        {
            oCollection.Clear();
            daEntities oDal = new daEntities();
            try
            {
                Edl256.FullObservableCollection<dgAfipCuit> oEntities = new Edl256.FullObservableCollection<dgAfipCuit>();
                DataTable dt = oDal.GetData(SQLCommand);
                foreach (DataRow dr in dt.Rows)
                {
                    dgAfipCuit oEntity = new dgAfipCuit();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.RazonSocial = "";
                    oEntity.Actividad = "";
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Cuit));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class daEntities
    {
        #region GetData
        public DataTable GetData(string SQLCommand)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetFiles]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.Text;
                oCmd.CommandText = SQLCommand;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion
    }
}