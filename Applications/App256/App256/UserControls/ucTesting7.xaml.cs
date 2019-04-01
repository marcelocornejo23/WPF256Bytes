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
using Microsoft.Office.Interop.Excel;

namespace App256
{
    public partial class ucTesting7 : Wpf256.bcChildWindow
    {
        public ucTesting7()
        {
            DataContext = new App256.cmTesting7();
            InitializeComponent();
            Loaded += OnLoaded;
            App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
            dtgInvoices.ItemsSource = obj.Invoices;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
            obj.Testing = true;
            obj.Cuit = "30698255141";
            obj.FilePath= @"C:\PDFCreator\";
            obj.FileName = "FACTURACION";
            obj.SqlCommand = "Select * From [SQL2016].[ERPRosfar].[Sales].[ufnFacturacion]";
            obj.DateFac= new DateTime(2019, 02, 10);
            Init();
        }
        #endregion

        #region Init
        private void Init()
        {
            App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
            obj.Invoices.Clear();
            DateFac.IsEnabled = true;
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
                App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
                brInvoices oBrl = new brInvoices();
                //oBrl.GetData(obj.Invoices, obj.SqlCommand);
                obj.Invoices.Add(new dgInvoice(){ ClienteID=11134, Cliente="OSDE METROPLITANO",Doc="NC",
                    ImporteNeto =10000000,ImportePerIB=5000000,ImporteTotal=15000000,
                    DocNum=869875,Cae="88997766443322",Cuit="23178498479",Concepto="PRO"});
                obj.SetTotales();
                DateFac.IsEnabled = false;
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
                App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
                WslAfipPCuit.Client client = new WslAfipPCuit.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWaws"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                    obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsInvoice"),
                    Wpf256.bcApplication._UserLog);
                btnProces.IsEnabled = false;
                btnCancel.IsEnabled = false;
                btnCancel.Content = "FINALIZAR";
                pgbProcess.Begin(obj.Invoices.Count);
                int index = 0;
                foreach (dgInvoice item in obj.Invoices)
                {
                    index++;
                    CheckCuit(client, item);
                    obj.SetTotales();
                    dtgInvoices.SelectedIndex = index;
                    dtgInvoices.ScrollIntoView(dtgInvoices.SelectedItem);
                    pgbProcess.Update(index);
                    //if (index == 120)
                    //{
                    //    break;
                    //}
                }
                pgbProcess.Begin(obj.Invoices.Count);
                index = 0;
                foreach (dgInvoice item in obj.Invoices)
                {
                    index++;
                    if (item.ErrorMsg == "WS-ERROR")
                    {
                        CheckCuit(client, item);
                        obj.SetTotales();
                        dtgInvoices.SelectedIndex = index;
                        dtgInvoices.ScrollIntoView(dtgInvoices.SelectedItem);
                    }
                    pgbProcess.Update(index);
                }
                pgbProcess.Begin(obj.Invoices.Count);
                index = 0;
                foreach (dgInvoice item in obj.Invoices)
                {
                    index++;
                    if (item.ErrorMsg == "WS-ERROR")
                    {
                        CheckCuit(client, item);
                        obj.SetTotales();
                        dtgInvoices.SelectedIndex = index;
                        dtgInvoices.ScrollIntoView(dtgInvoices.SelectedItem);
                    }
                    pgbProcess.Update(index);
                }
                WriteExcel(obj.FilePath, obj.FileName);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgbProcess.End();
                btnCancel.IsEnabled = true;
            }
        }
        #endregion

        #region dtgInvoices_MouseDoubleClick
        private void dtgInvoices_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep != null && dep is DataGridRow)
            {
                DataGridRow row = dep as DataGridRow;
                if (row.DetailsVisibility == Visibility.Collapsed)
                {
                    row.Height = 90;
                    row.DetailsVisibility = Visibility.Visible;
                }
                else
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Collapsed;
                }
            }
        }
        #endregion

        #region Excel
        private void WriteExcel(string FilePath, string FileName)
        {
            FileName=FileName + "_" + BaseHelper.DateToTime(DateTime.Now);
            App256.cmTesting7 obj = (App256.cmTesting7)DataContext;
            List<dgInvoice> oCol = obj.Invoices.Where(x => x.Flag == "green").ToList();
            List<enInvoice> FacturasAprobadas = new List<enInvoice>();
            for (int i = 0; i < oCol.Count; i++)
            {
                //FacturasAprobadas.Add(new enInvoice(){
                //    Actividades =oCol[i].Actividades,
                //    Categoria = oCol[i].Categoria,
                //    Cuit = oCol[i].Cuit,
                //    Facturas = oCol[i].Facturas,
                //    DomicilioCodigoPostal = oCol[i].DomicilioCodigoPostal,
                //    DomicilioDireccion = oCol[i].DomicilioDireccion,
                //    DomicilioLocalidad = oCol[i].DomicilioLocalidad,
                //    DomicilioProvincia = oCol[i].DomicilioProvincia,
                //    DocID = oCol[i].DocID,
                //    EntityName = oCol[i].EntityName,
                //    ErrorConstancia = oCol[i].ErrorConstancia,
                //    ErrorMensaje = oCol[i].ErrorMensaje,
                //    ErrorRegimen = oCol[i].ErrorRegimen,
                //    Estado = oCol[i].Estado,
                //    Impuestos = oCol[i].Impuestos,
                //    RazonSocial = oCol[i].RazonSocial,
                //    Regimen = oCol[i].Regimen,
                //    Regimenes = oCol[i].Regimenes,
                //    TipoPersona = oCol[i].TipoPersona
                //});
            }

            oCol = obj.Invoices.Where(x => x.Flag == "red").ToList();
            List<enInvoice> FacturasRechazadas = new List<enInvoice>();
            for (int i = 0; i < oCol.Count; i++)
            {
;
            }


            oCol = obj.Invoices.Where(x => x.Flag=="yellow").ToList();
            List<enInvoice> FacturasErroneas = new List<enInvoice>();
            for (int i = 0; i < oCol.Count; i++)
            {

            }


            ExportToExcel<enInvoice> expXLS = new ExportToExcel<enInvoice>();
            expXLS.excelApp = new Microsoft.Office.Interop.Excel.Application();
            expXLS.books = (Workbooks)expXLS.excelApp.Workbooks;
            expXLS.book = (Workbook)(expXLS.books.Add(expXLS.optionalValue));
            expXLS.sheets = (Sheets)expXLS.book.Worksheets;

            List<object> objHeaders = new List<object>();
            var props = typeof(enInvoice).GetProperties();
            foreach (var prop in props)
            {
                objHeaders.Add(prop.Name);
            }

            if (FacturasAprobadas.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "APROVADAS";
                expXLS.dataToPrint = FacturasAprobadas;
                expXLS.FillSheet();
            }
            if (FacturasRechazadas.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "RECHAZADAS";
                expXLS.dataToPrint = FacturasRechazadas;
                expXLS.FillSheet();
            }
            if (FacturasErroneas.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "ERRONEAS";
                expXLS.dataToPrint = FacturasErroneas;
                expXLS.FillSheet();
            }

            string path = FilePath;
            string fileName = FileName + ".xlsx";
            if (!Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path);
            }
            expXLS.SaveReport(path + fileName);
        }
        #endregion

        #region CheckCuit
        private void CheckCuit(WslAfipPCuit.Client client, dgInvoice item)
        {
            WslAfipPCuit.Constancia RetVal = client.CheckCuit(item.Cuit);
            if (RetVal.WSError)
            {
                bool wsOk = false;
                int milliseconds = 10;
                for (int i = 0; i < 2; i++)
                {
                    Thread.Sleep(milliseconds);
                    try
                    {
                        RetVal = client.CheckCuit(item.Cuit);
                    }
                    catch
                    {
                        RetVal.WSError = true;
                    }
                    if (!RetVal.WSError)
                    {
                        wsOk = true;
                        break;
                    }
                }
                if (!wsOk)
                {
                    Thread.Sleep(milliseconds);
                    RetVal = client.CheckCuit(item.Cuit);
                }
            }
            item.Valido = RetVal.IsValid;
        }
        #endregion
    }

    #region enInvoice
    public class enInvoice
    {
        public DateTime FechaFac { get; set; }
        public DateTime FechaVto { get; set; }
        public DateTime FechaIni { get; set; }
        public DateTime FechaEnd { get; set; }
        public int ClienteID { get; set; }
        public string Cliente { get; set; }
        public string Cuit { get; set; }
        public int ConceptoID { get; set; }
        public string Concepto { get; set; }
        public string Comprobante { get; set; }
        public decimal ImporteNeto { get; set; }
        public decimal ImportePerIB { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Cae { get; set; }
        public DateTime CaeVto { get; set; }
    }
    #endregion

    #region cmTributo
    public  class cmTributo: Edl256.cmBaseINPC
    {
        public int IDTributo { get; set; }
        public string Descripcion { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal Tasa { get; set; }
        public decimal Impuesto { get; set; }
    }
    #endregion

    #region dgInvoice
    public class dgInvoice : Edl256.dgRow
    {
        #region Fields
        private int _docid;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private DateTime _fechafac;
        private DateTime _fechavto;
        private DateTime _fechaini;
        private DateTime _fechaend;
        private int _clienteid;
        private string _cliente;
        private string _cuit;
        private int _conceptoid;
        private string _concepto;
        private string _comprobante;
        private decimal _importeneto;
        private decimal _importeperib;
        private decimal _importetotal;
        private DateTime _caevto;
        private string _cae;
        private bool? _valido;
        private string _errormsg;
        #endregion

        #region Validation Unique
        public int DocID
        {
            get { return _docid; }
            set
            {
                _docid = value;
                RaisePropertyChanged("DocID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return DocID.ToString();
            }
        }
        #endregion

        #region Properties
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public DateTime FechaFac
        {
            get { return _fechafac; }
            set { _fechafac = value; RaisePropertyChanged("FechaFac"); }
        }
        public DateTime FechaVto
        {
            get { return _fechavto; }
            set { _fechavto = value; RaisePropertyChanged("FechaVto"); }
        }
        public DateTime FechaIni
        {
            get { return _fechaini; }
            set { _fechaini = value; RaisePropertyChanged("FechaIni"); }
        }
        public DateTime FechaEnd
        {
            get { return _fechaend; }
            set { _fechaend = value; RaisePropertyChanged("FechaEnd"); }
        }
        public int ClienteID
        {
            get { return _clienteid; }
            set { _clienteid = value; RaisePropertyChanged("ClienteID"); }
        }
        public string Cliente
        {
            get { return _cliente; }
            set { _cliente = value; RaisePropertyChanged("Cliente"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int ConceptoID
        {
            get { return _conceptoid; }
            set { _conceptoid = value; RaisePropertyChanged("ConceptoID"); }
        }
        public string Concepto
        {
            get { return _concepto; }
            set { _concepto = value; RaisePropertyChanged("Concepto"); }
        }
        public decimal ImporteNeto
        {
            get { return _importeneto; }
            set
            {
                _importeneto = value;
                RaisePropertyChanged("ImporteNeto");
                RaisePropertyChanged("ImporteDif");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal ImportePerIB
        {
            get { return _importeperib; }
            set
            {
                _importeperib = value;
                RaisePropertyChanged("ImportePerIb");
                RaisePropertyChanged("ImporteDif");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal ImporteTotal
        {
            get { return _importetotal; }
            set
            {
                _importetotal = value;
                RaisePropertyChanged("ImporteTotal");
                RaisePropertyChanged("ImporteDif");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal ImporteDif
        {
            get
            {
                return _importetotal - _importeperib - _importeneto;
            }
        }
        public DateTime CaeVto
        {
            get { return _caevto; }
            set { _caevto = value; RaisePropertyChanged("CaeVto"); }
        }
        public string Cae
        {
            get { return _cae; }
            set
            {
                _cae = value;
                RaisePropertyChanged("Cae");
                RaisePropertyChanged("Flag");
            }
        }

        public bool? Valido
        {
            get { return _valido; }
            set
            {
                _valido = value;
                RaisePropertyChanged("Valido");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if (ImporteDif > 0 || ImportePerIB!=ImporteImpuesto)
                {
                    RetVal = "yellow";
                }
                else
                {
                    if (Valido != null)
                    {
                        if (!String.IsNullOrEmpty(Cae))
                            RetVal = "red";
                        else
                            RetVal = "green";
                    }
                }
                return RetVal;
            }
        }
        public string ErrorMsg
        {
            get { return _errormsg; }
            set { _errormsg = value; RaisePropertyChanged("ErrorMsg"); }
        }
        #endregion

        #region Tributos
        public Edl256.FullObservableCollection<cmTributo> Tributos = new Edl256.FullObservableCollection<cmTributo>();
        public dgInvoice()
        {
            Tributos.CollectionChanged += Tributos_CollectionChanged;
        }
        private void Tributos_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("ImporteImpuesto");
            RaisePropertyChanged("Flag");
        }
        public decimal ImporteImpuesto
        {
            get
            {
                decimal RetVal = 0;
                if (Tributos != null)
                    RetVal = Tributos.Select(x => x.Impuesto).Sum();
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region cmTesting7
    public class cmTesting7 : Edl256.cmBaseINPC
    {
        #region Fields
        private bool _testing=true;
        private string _cuit;
        private string _doclet;
        private int _docpto;
        private DateTime _datefac;
        private string _sqlcommand;
        private string _filepath;
        private string _filename;
        #endregion

        #region Properties
        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public DateTime DateFac
        {
            get { return _datefac; }
            set { _datefac = value; RaisePropertyChanged("DateFac"); }
        }
        public string SqlCommand
        {
            get { return _sqlcommand; }
            set { _sqlcommand = value; RaisePropertyChanged("SQLCommand"); }
        }
        public string FilePath
        {
            get { return _filepath; }
            set { _filepath = value; RaisePropertyChanged("FilePath"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        #endregion

        #region Collections
        public Edl256.FullObservableCollection<dgInvoice> Invoices = new Edl256.FullObservableCollection<dgInvoice>();

        public cmTesting7()
        {
            Invoices.CollectionChanged += Invoices_CollectionChanged;
        }
        private void Invoices_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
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
            get { return Invoices.Select(x => x.DocID).Count(); }
        }
        public decimal SumValid
        {
            get { return Invoices.Where(x => x.Flag == "green").Select(x => x.DocID).Count(); }
        }
        public decimal SumWarning
        {
            get { return Invoices.Where(x => x.Flag == "yellow").Select(x => x.DocID).Count(); }
        }
        public decimal SumError
        {
            get { return Invoices.Where(x => x.Flag == "red").Select(x => x.DocID).Count(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Invoices != null) Invoices.Clear();
        }
        #endregion
    }
    #endregion

    public class brInvoices
    {
        #region GetData
        public void GetData(Edl256.FullObservableCollection<dgInvoice> oCollection, string SQLCommand)
        {
            oCollection.Clear();
            daEntities oDal = new daEntities();
            try
            {
                Edl256.FullObservableCollection<dgInvoice> oEntities = new Edl256.FullObservableCollection<dgInvoice>();
                System.Data.DataTable dt = oDal.GetData(SQLCommand);
                foreach (DataRow dr in dt.Rows)
                {
                    dgInvoice oEntity = new dgInvoice();
                    oEntity.ClienteID = Bdl256.fnHelper.ConvertToInt32(dr["ClienteID"]);
                    oEntity.Cliente = dr["Cliente"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.ConceptoID = Bdl256.fnHelper.ConvertToInt32(dr["ConceptoID"]);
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

    public class daInvoice
    {
        #region GetData
        public System.Data.DataTable GetData(string SQLCommand)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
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