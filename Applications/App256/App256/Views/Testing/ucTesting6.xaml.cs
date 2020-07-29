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
            obj.FilePath= @"C:\PDFCreator\";
            obj.FileName = "CLIENTES_CUIT";
            obj.SqlCommand = "Select * From [SQL2016].[ERPRosfar].[Sales].[vCustomersCuit]";
            obj.FileName = "PROVEEDORES_CUIT";
            obj.SqlCommand = "Select * From [SQL2016].[ERPRosfar].[Purchasing].[vSuppliersCuit]";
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
                btnCancel.IsEnabled = false;
                btnCancel.Content = "FINALIZAR";
                pgbProcess.Begin(obj.AfipCuits.Count);
                int index = 0;
                foreach (dgAfipCuit item in obj.AfipCuits)
                {
                    index++;
                    CheckCuit(client, item);
                    obj.SetTotales();
                    dtgAfipCuits.SelectedIndex = index;
                    dtgAfipCuits.ScrollIntoView(dtgAfipCuits.SelectedItem);
                    pgbProcess.Update(index);
                    //if (index == 120)
                    //{
                    //    break;
                    //}
                }
                pgbProcess.Begin(obj.AfipCuits.Count);
                index = 0;
                foreach (dgAfipCuit item in obj.AfipCuits)
                {
                    index++;
                    if (item.Estado == "WS-ERROR")
                    {
                        CheckCuit(client, item);
                        obj.SetTotales();
                        dtgAfipCuits.SelectedIndex = index;
                        dtgAfipCuits.ScrollIntoView(dtgAfipCuits.SelectedItem);
                    }
                    pgbProcess.Update(index);
                }
                pgbProcess.Begin(obj.AfipCuits.Count);
                index = 0;
                foreach (dgAfipCuit item in obj.AfipCuits)
                {
                    index++;
                    if (item.Estado == "WS-ERROR")
                    {
                        CheckCuit(client, item);
                        obj.SetTotales();
                        dtgAfipCuits.SelectedIndex = index;
                        dtgAfipCuits.ScrollIntoView(dtgAfipCuits.SelectedItem);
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

        #region dtgAfipCuits_MouseDoubleClick
        private void dtgAfipCuits_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                    row.Height = 230;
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
            App256.cmTesting6 obj = (App256.cmTesting6)DataContext;
            List<dgAfipCuit> oCol = obj.AfipCuits.Where(x => x.Estado == "ACTIVO").ToList();
            List<enAfipCuit> CuitActivos = new List<enAfipCuit>();
            for (int i = 0; i < oCol.Count; i++)
            {
                CuitActivos.Add(new enAfipCuit(){
                    Actividades =oCol[i].Actividades,
                    Categoria = oCol[i].Categoria,
                    Cuit = oCol[i].Cuit,
                    Facturas = oCol[i].Facturas,
                    DomicilioCodigoPostal = oCol[i].DomicilioCodigoPostal,
                    DomicilioDireccion = oCol[i].DomicilioDireccion,
                    DomicilioLocalidad = oCol[i].DomicilioLocalidad,
                    DomicilioProvincia = oCol[i].DomicilioProvincia,
                    EntityID = oCol[i].EntityID,
                    EntityName = oCol[i].EntityName,
                    ErrorConstancia = oCol[i].ErrorConstancia,
                    ErrorMensaje = oCol[i].ErrorMensaje,
                    ErrorRegimen = oCol[i].ErrorRegimen,
                    Estado = oCol[i].Estado,
                    Impuestos = oCol[i].Impuestos,
                    RazonSocial = oCol[i].RazonSocial,
                    Regimen = oCol[i].Regimen,
                    Regimenes = oCol[i].Regimenes,
                    TipoPersona = oCol[i].TipoPersona
                });
            }

            oCol = obj.AfipCuits.Where(x => x.Estado == "INVALIDO").ToList();
            List<enAfipCuit> CuitInvalidos = new List<enAfipCuit>();
            for (int i = 0; i < oCol.Count; i++)
            {
                CuitInvalidos.Add(new enAfipCuit()
                {
                    Actividades = oCol[i].Actividades,
                    Categoria = oCol[i].Categoria,
                    Cuit = oCol[i].Cuit,
                    Facturas = oCol[i].Facturas,
                    DomicilioCodigoPostal = oCol[i].DomicilioCodigoPostal,
                    DomicilioDireccion = oCol[i].DomicilioDireccion,
                    DomicilioLocalidad = oCol[i].DomicilioLocalidad,
                    DomicilioProvincia = oCol[i].DomicilioProvincia,
                    EntityID = oCol[i].EntityID,
                    EntityName = oCol[i].EntityName,
                    ErrorConstancia = oCol[i].ErrorConstancia,
                    ErrorMensaje = oCol[i].ErrorMensaje,
                    ErrorRegimen = oCol[i].ErrorRegimen,
                    Estado = oCol[i].Estado,
                    Impuestos = oCol[i].Impuestos,
                    RazonSocial = oCol[i].RazonSocial,
                    Regimen = oCol[i].Regimen,
                    Regimenes = oCol[i].Regimenes,
                    TipoPersona = oCol[i].TipoPersona
                });
            }


            oCol = obj.AfipCuits.Where(x => x.Estado == "OBSERVADO" || x.Estado == "WS-ERROR").ToList();
            List<enAfipCuit> CuitObservados = new List<enAfipCuit>();
            for (int i = 0; i < oCol.Count; i++)
            {
                CuitObservados.Add(new enAfipCuit()
                {
                    Actividades = oCol[i].Actividades,
                    Categoria = oCol[i].Categoria,
                    Cuit = oCol[i].Cuit,
                    Facturas = oCol[i].Facturas,
                    DomicilioCodigoPostal = oCol[i].DomicilioCodigoPostal,
                    DomicilioDireccion = oCol[i].DomicilioDireccion,
                    DomicilioLocalidad = oCol[i].DomicilioLocalidad,
                    DomicilioProvincia = oCol[i].DomicilioProvincia,
                    EntityID = oCol[i].EntityID,
                    EntityName = oCol[i].EntityName,
                    ErrorConstancia = oCol[i].ErrorConstancia,
                    ErrorMensaje = oCol[i].ErrorMensaje,
                    ErrorRegimen = oCol[i].ErrorRegimen,
                    Estado = oCol[i].Estado,
                    Impuestos = oCol[i].Impuestos,
                    RazonSocial = oCol[i].RazonSocial,
                    Regimen = oCol[i].Regimen,
                    Regimenes = oCol[i].Regimenes,
                    TipoPersona = oCol[i].TipoPersona
                });
            }


            ExportToExcel<enAfipCuit> expXLS = new ExportToExcel<enAfipCuit>();
            expXLS.excelApp = new Microsoft.Office.Interop.Excel.Application();
            expXLS.books = (Workbooks)expXLS.excelApp.Workbooks;
            expXLS.book = (Workbook)(expXLS.books.Add(expXLS.optionalValue));
            expXLS.sheets = (Sheets)expXLS.book.Worksheets;

            List<object> objHeaders = new List<object>();
            var props = typeof(enAfipCuit).GetProperties();
            foreach (var prop in props)
            {
                objHeaders.Add(prop.Name);
            }

            if (CuitActivos.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "ACTIVOS";
                expXLS.dataToPrint = CuitActivos;
                expXLS.FillSheet();
            }
            if (CuitInvalidos.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "INVALIDOS";
                expXLS.dataToPrint = CuitInvalidos;
                expXLS.FillSheet();
            }
            if (CuitObservados.Count > 0)
            {
                expXLS.sheet = (Worksheet)(expXLS.sheets.Add());
                expXLS.header = objHeaders.ToArray();
                expXLS.sheet.Name = "OBSERVADOS";
                expXLS.dataToPrint = CuitObservados;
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
        private void CheckCuit(WslAfipPCuit.Client client, dgAfipCuit item)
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
            item.RazonSocial = RetVal.RazonSocial;
            item.ErrorMensaje = RetVal.ErrorMensaje;
            item.Estado = RetVal.Estado;
            item.Regimen = RetVal.Regimen;
            item.TipoPersona = RetVal.TipoPersona;
            item.DomicilioDireccion = RetVal.Domicilio.Direccion == null ? "" : RetVal.Domicilio.Direccion;
            item.DomicilioCodigoPostal = RetVal.Domicilio.CodigoPostal == null ? "" : RetVal.Domicilio.CodigoPostal;
            item.DomicilioLocalidad = RetVal.Domicilio.CodigoPostal == null ? "" : RetVal.Domicilio.Localidad;
            item.DomicilioProvincia = RetVal.Domicilio.Provincia == null ? "" : RetVal.Domicilio.Provincia;
            item.Actividades = "";
            for (int i = 0; i < RetVal.Actvidades.Count; i++)
            {
                string idactividad = RetVal.Actvidades[i].IdActividad.ToString();
                string descripcion = RetVal.Actvidades[i].Descripcion.ToString().ToUpper();
                string nomenclador = RetVal.Actvidades[i].Nomenclador.ToString();
                string periodo = RetVal.Actvidades[i].Periodo.ToString();
                string orden = RetVal.Actvidades[i].Orden.ToString();
                item.Actividades += descripcion.ToUpper() + " (id:" + idactividad + ")" +
                    " (periodo:" + periodo + ")" +
                    " (orden:" + orden + ")" +
                    (i + 1 < RetVal.Actvidades.Count ? Environment.NewLine : "");
            }
            item.Impuestos = "";
            for (int i = 0; i < RetVal.Impuestos.Count; i++)
            {
                string idimpuesto = RetVal.Impuestos[i].IdImpuesto.ToString();
                string descripcion = RetVal.Impuestos[i].Descripcion.ToString().ToUpper();
                string periodo = RetVal.Impuestos[i].Periodo.ToString();
                item.Impuestos += descripcion.ToUpper() + " (id:" + idimpuesto + ")" +
                    " (periodo:" + periodo + ")" +
                    (i + 1 < RetVal.Impuestos.Count ? Environment.NewLine : "");
            }
            item.Regimenes = "";
            for (int i = 0; i < RetVal.Regimenes.Count; i++)
            {
                string idregimen = RetVal.Regimenes[i].IdRegimen.ToString();
                string descripcion = RetVal.Regimenes[i].Descripcion.ToString().ToUpper();
                string idimpuesto = RetVal.Regimenes[i].IdImpuesto.ToString();
                string periodo = RetVal.Regimenes[i].Periodo.ToString();
                string tiporegimen = RetVal.Regimenes[i].TipoRegimen.ToString();
                item.Regimenes += descripcion.ToUpper() + " (id:" + idregimen + ")" +
                    " (idimpuesto: " + idimpuesto + ")" + " (tipo:" + tiporegimen + ")" +
                    " (periodo:" + periodo + ")" +
                    (i + 1 < RetVal.Regimenes.Count ? Environment.NewLine : "");
            }
            item.Categoria = "";
            if (RetVal.Categoria.Descripcion != null)
            {
                item.Categoria = RetVal.Categoria.Descripcion.ToUpper() + "(id:" + RetVal.Categoria.IdCategoria + ")" +
                    " (idimpuesto: " + RetVal.Categoria.IdImpuesto + ")" + " (periodo:" + RetVal.Categoria.Periodo + ")";
            }
            item.ErrorConstancia = "";
            if (RetVal.ErrorConstancia != null)
            {
                for (int i = 0; i < RetVal.ErrorConstancia.Length; i++)
                {
                    item.ErrorConstancia += RetVal.ErrorConstancia[i].ToString().ToUpper() +
                        (i + 1 < RetVal.ErrorConstancia.Length ? Environment.NewLine : "");
                }
            }
            item.ErrorRegimen = "";
            if (RetVal.ErrorRegimen != null)
            {
                for (int i = 0; i < RetVal.ErrorRegimen.Length; i++)
                {
                    item.ErrorRegimen += RetVal.ErrorRegimen[i].ToString().ToUpper() +
                        (i + 1 < RetVal.ErrorRegimen.Length ? Environment.NewLine : "");
                }
            }
        }
        #endregion
    }

    #region enAfipCuit
    public class enAfipCuit 
    {
        public string Estado { get; set; }
        public int EntityID { get; set; }
        public string EntityName { get; set; }
        public string Cuit { get; set; }
        public int Facturas { get; set; }
        public string RazonSocial { get; set; }
        public string ErrorMensaje { get; set; }
        public string ErrorConstancia { get; set; }
        public string ErrorRegimen { get; set; }
        public string TipoPersona { get; set; }
        public string Regimen { get; set; }
        public string Actividades { get; set; }
        public string Impuestos { get; set; }
        public string Regimenes { get; set; }
        public string Categoria { get; set; }

        public string DomicilioDireccion { get; set; }
        public string DomicilioLocalidad { get; set; }
        public string DomicilioCodigoPostal { get; set; }
        public string DomicilioProvincia { get; set; }
    }
    #endregion

    #region dgAfipCuit
    public class dgAfipCuit : Edl256.dgRow
    {
        #region Fields
        private int _entityid;
        private string _entityname;
        private string _cuit;
        private int _facturas;
        private string _razonsocial;
        private string _actividades;
        private string _impuestos;
        private string _regimenes;
        private string _categoria;
        private string _errorconstancia;
        private string _errorregimen;
        private string _errormensaje;
        private string _estado;
        private string _domiciliodireccion;
        private string _domiciliolocalidad;
        private string _domiciliocodigopostal;
        private string _domicilioprovincia;
        private string _tipopersona;
        private string _regimen;
        private bool? _valido;
        #endregion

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

        #region Properties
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
        public int Facturas
        {
            get { return _facturas; }
            set { _facturas = value; RaisePropertyChanged("Facturas"); }
        }
        public string RazonSocial
        {
            get { return _razonsocial; }
            set { _razonsocial = value; RaisePropertyChanged("RazonSocial"); }
        }
        public string Impuestos
        {
            get { return _impuestos; }
            set { _impuestos = value; RaisePropertyChanged("Impuestos"); }
        }
        public string Regimenes
        {
            get { return _regimenes; }
            set { _regimenes = value; RaisePropertyChanged("Regimenes"); }
        }
        public string Categoria
        {
            get { return _categoria; }
            set { _categoria = value; RaisePropertyChanged("Categoria"); }
        }
        public string ErrorConstancia
        {
            get { return _errorconstancia; }
            set
            {
                _errorconstancia = value;
                RaisePropertyChanged("ErrorConstancia");
                RaisePropertyChanged("ErrorDetalle");
            }
        }
        public string ErrorRegimen
        {
            get { return _errorregimen; }
            set
            {
                _errorregimen = value;
                RaisePropertyChanged("ErrorRegimen");
                RaisePropertyChanged("ErrorDetalle");
            }
        }

        public string ErrorDetalle
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(ErrorConstancia))
                {
                    RetVal = ErrorConstancia;
                }
                else
                {
                    if (!String.IsNullOrEmpty(ErrorRegimen))
                    {
                        RetVal = ErrorRegimen;
                    }
                }
                return RetVal;
            }
        }
        public string TipoPersona
        {
            get { return _tipopersona; }
            set { _tipopersona = value; RaisePropertyChanged("TipoPersona"); }
        }
        public string Regimen
        {
            get { return _regimen; }
            set { _regimen = value; RaisePropertyChanged("Regimen"); }
        }
        public string DomicilioDireccion
        {
            get { return _domiciliodireccion; }
            set { _domiciliodireccion = value; RaisePropertyChanged("DomicilioDireccion"); }
        }
        public string DomicilioLocalidad
        {
            get { return _domiciliolocalidad; }
            set { _domiciliolocalidad = value; RaisePropertyChanged("DomicilioLocalidad"); }
        }
        public string DomicilioCodigoPostal
        {
            get { return _domiciliocodigopostal; }
            set { _domiciliocodigopostal = value; RaisePropertyChanged("DomicilioCodigoPostal"); }
        }
        public string DomicilioProvincia
        {
            get { return _domicilioprovincia; }
            set { _domicilioprovincia = value; RaisePropertyChanged("DomicilioProvincia"); }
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
        public string Actividades
        {
            get { return _actividades; }
            set
            {
                _actividades = value;
                RaisePropertyChanged("Actividades");
                RaisePropertyChanged("MsgResult");
            }
        }
        public string ErrorMensaje
        {
            get { return _errormensaje; }
            set
            {
                _errormensaje = value;
                RaisePropertyChanged("ErrorMensaje");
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
                    if (Estado == "ACTIVO")
                        RetVal = Actividades;
                    else
                        RetVal = ErrorMensaje;
                }
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string RetVal = "";
                if (Valido != null)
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
        #endregion
    }
    #endregion

    #region cmTesting6
    public class cmTesting6 : Edl256.cmBaseINPC
    {
        #region Fields
        private bool _testing;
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
            get { return AfipCuits.Where(x => x.Flag == "green").Select(x => x.EntityID).Count(); }
        }
        public decimal SumWarning
        {
            get { return AfipCuits.Where(x => x.Flag == "yellow").Select(x => x.EntityID).Count(); }
        }
        public decimal SumError
        {
            get { return AfipCuits.Where(x => x.Flag == "red").Select(x => x.EntityID).Count(); }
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
                System.Data.DataTable dt = oDal.GetData(SQLCommand);
                foreach (DataRow dr in dt.Rows)
                {
                    dgAfipCuit oEntity = new dgAfipCuit();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.Facturas = Bdl256.fnHelper.ConvertToInt32(dr["Facturas"]);
                    oEntity.RazonSocial = "";
                    oEntity.Actividades = "";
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