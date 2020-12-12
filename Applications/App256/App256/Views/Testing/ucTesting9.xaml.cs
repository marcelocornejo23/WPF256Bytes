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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Win32.TaskScheduler;
using WslSNT.ServiceReference;

namespace App256
{
    public partial class ucTesting9 : Wpf256.bcChildWindow
    {
        private App256.cmSnt obj;
        public ucTesting9()
        {
            DataContext = new App256.cmSnt();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (App256.cmSnt)DataContext;
        }
        #endregion

        #region btnSNT07
        private void btnSNT07_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess07.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess07.Update(10);
                long idtransaccion = string.IsNullOrEmpty(obj.idTransaccion07) ? -1 : Convert.ToInt64(obj.idTransaccion07);
                long idevento = string.IsNullOrEmpty(obj.idEvento07) ? -1 : Convert.ToInt64(obj.idEvento07);
                long idestado = string.IsNullOrEmpty(obj.idEstado07) ? -1 : Convert.ToInt64(obj.idEstado07);
                getTransaccionesNoConfirmadasResponse response = client.GetTransaccionesNoConfirmadas(idtransaccion,
                    obj.GLNInformador07, obj.GLNOrigen07, obj.GLNDestino07, obj.GTIN07, idevento,
                    obj.FechaOperacionDesde07, obj.FechaOperacionHasta07,
                    obj.FechaTransaccionDesde07, obj.FechaTransaccionHasta07,
                    obj.FechaVencimientoDesde07, obj.FechaVencimientoHasta07,
                    obj.Remito07, obj.Factura07, idestado, obj.Lote07, obj.Serie07,
                    obj.Pagina07, obj.Renglones07);
                pgbProcess07.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess07.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSNT08
        private void btnSNT08_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess08.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess08.Update(10);
                long cantidadunidades = string.IsNullOrEmpty(obj.CantidadUnidades08) ? -1 : Convert.ToInt64(obj.CantidadUnidades08);
                getConsultaStockResponse response = client.GetConsultaStock(obj.GTIN08,
                    obj.GLN08, obj.NombreMedicamento08, cantidadunidades, obj.PresentacionMedicamento08,
                    obj.Lote08, obj.Serie08, obj.Pagina08, obj.Renglones08);
                pgbProcess08.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess08.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSNT10
        private void btnSNT10_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess10.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess10.Update(10);
                long idtransaccion = string.IsNullOrEmpty(obj.idTransaccion10) ? -1 : Convert.ToInt64(obj.idTransaccion10);
                long idevento = string.IsNullOrEmpty(obj.idEvento10) ? -1 : Convert.ToInt64(obj.idEvento10);
                getEnviosPropiosAlertadosResponse response = client.GetEnviosPropiosAlertados(idtransaccion,
                    obj.GLNInformador10, obj.GLNOrigen10, obj.GLNDestino10, obj.GTIN10, idevento,
                    obj.FechaOperacionDesde10, obj.FechaOperacionHasta10,
                    obj.FechaTransaccionDesde10, obj.FechaTransaccionHasta10,
                    obj.FechaVencimientoDesde10, obj.FechaVencimientoHasta10,
                    obj.Remito10, obj.Factura10, obj.Pagina10, obj.Renglones10);
                pgbProcess10.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess10.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSNT11
        private void btnSNT11_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess11.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess11.Update(10);
                long idtransaccion = string.IsNullOrEmpty(obj.idTransaccion11) ? -1 : Convert.ToInt64(obj.idTransaccion11);
                long idevento = string.IsNullOrEmpty(obj.idEvento11) ? -1 : Convert.ToInt64(obj.idEvento11);
                long idestado = string.IsNullOrEmpty(obj.idEstado11) ? -1 : Convert.ToInt64(obj.idEstado11);
                getTransaccionesWSResponse response = client.GetTransaccionesWS(idtransaccion,
                    obj.GLNOrigen11, obj.GLNDestino11, obj.GTIN11, idevento,
                    obj.FechaOperacionDesde11, obj.FechaOperacionHasta11,
                    obj.FechaTransaccionDesde11, obj.FechaTransaccionHasta11,
                    obj.FechaVencimientoDesde11, obj.FechaVencimientoHasta11,
                    obj.Remito11, obj.Factura11, idestado, obj.Pagina11, obj.idPrograma11);
                pgbProcess11.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess11.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSNT12
        private void btnSNT12_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess12.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess12.Update(10);
                long idprovincia = string.IsNullOrEmpty(obj.idProvincia12) ? -1 : Convert.ToInt64(obj.idProvincia12);
                long idtipoagente = string.IsNullOrEmpty(obj.idTipoAgente12) ? -1 : Convert.ToInt64(obj.idTipoAgente12);
                getCatalogoElectronicoByGLNResponse response = client.GetCatalogoElectronicoByGLN(obj.GLN12, obj.CUIT12,
                    obj.Descripcion12, idprovincia, idtipoagente, obj.Pagina12, obj.Renglones12);
                pgbProcess12.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess12.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSNT13
        private void btnSNT13_Click(object sender, RoutedEventArgs e)
        {
            pgbProcess13.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess13.Update(10);
                getCatalogoElectronicoByGTINResponse response = client.GetCatalogoElectronicoByGTIN(obj.CUIT13, obj.GTIN13,
                    obj.Descripcion13, obj.idMonodroga13, obj.Pagina13, obj.Renglones13);
                pgbProcess13.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess13.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnGLN
        private void btnGLN_Click(object sender, RoutedEventArgs e)
        {
            int provincias = 24;
            int tiposagentes = 10;
            int paginas = 1000;
            int maxrenglones = 90;
            int totalagentes = 30000;
            string gln = "";
            string cuit = "";
            string description = "";
            pgbProcessGLN.Begin(totalagentes);
            List<agente> Agentes = new List<agente>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                for (int x = 1; x <= provincias; x++)
                {
                    for (int y = 1; y <= tiposagentes; y++)
                    {
                        int renglones = maxrenglones;
                        bool processpag = true;
                        for (int z = 1; z <= paginas; z++)
                        {
                            int intentos = 1;
                            bool process = true;
                            while (process)
                            {
                                try
                                {
                                    int idprovincia = x;
                                    int idtipoagente = y;
                                    int pagina = z;
                                    getCatalogoElectronicoByGLNResponse response = client.GetCatalogoElectronicoByGLN(gln, cuit,
                                        description, idprovincia, idtipoagente, pagina, renglones);
                                    if (response.@return.errores != null)
                                    {
                                        Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                                            response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                                    }
                                    else
                                    {
                                        if (response.@return.list != null)
                                        {
                                            string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                            Agentes Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Agentes>(XmlCollection);
                                            Agentes.AddRange(Catalogo.agentes);
                                            obj.GLNRegistros = Agentes.Count.ToString();
                                            pgbProcessGLN.Update(Agentes.Count);
                                        }
                                        else
                                        {
                                            processpag = false;
                                            break;
                                        }
                                    }
                                    process = false;
                                }
                                catch (Exception ex)
                                {
                                    if (ex.Message.Contains("maximum"))
                                    {
                                        renglones -= 10;
                                        if (renglones <= 0)
                                            break;
                                    }
                                    else
                                    {
                                        if (ex.Message.Contains("timed out"))
                                        {
                                            intentos++;
                                            if (intentos > 5) throw ex;
                                        }
                                        else throw ex;
                                    }
                                }
                            }
                            if (!processpag) break;
                        }
                    }
                }
                string Msg = "REGISTROS OBTENIDOS: " + Agentes.Count.ToString();
                Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                    Wpf256.CustomControls.TaskDialogIcon.Information);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgbProcessGLN.End();
            }
        }
        #endregion

        #region btnGTIN
        private void btnGTIN_Click(object sender, RoutedEventArgs e)
        {
            int paginas = 1000;
            int maxrenglones = 90;
            int totalagentes = 20000;
            string gtin = "";
            string cuit = "";
            string description = "";
            string idmonodroga = "";
            pgbProcessGTIN.Begin(totalagentes);
            List<medicamento> Medicamentos = new List<medicamento>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                bool processpag = true;
                for (int z = 1; z <= paginas; z++)
                {
                    int renglones = maxrenglones;
                    int intentos = 1;
                    bool process = true;
                    while (process)
                    {
                        try
                        {
                            int pagina = z;
                            getCatalogoElectronicoByGTINResponse response = client.GetCatalogoElectronicoByGTIN(cuit, gtin,
                                description, idmonodroga, pagina, renglones);
                            if (response.@return.errores != null)
                            {
                                Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                                    response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                            }
                            else
                            {
                                if (response.@return.list != null)
                                {
                                    string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                    Medicamentos Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Medicamentos>(XmlCollection);
                                    Medicamentos.AddRange(Catalogo.medicamentos);
                                    obj.GTINRegistros = Medicamentos.Count.ToString();
                                    pgbProcessGTIN.Update(Medicamentos.Count);
                                }
                                else
                                {
                                    processpag = false;
                                    break;
                                }
                            }
                            process = false;
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("maximum"))
                            {
                                renglones -= 10;
                                if (renglones <= 0)
                                    break;
                            }
                            else
                            {
                                if (ex.Message.Contains("timed out"))
                                {
                                    intentos++;
                                    if (intentos > 5) throw ex;
                                }
                                else throw ex;
                            }
                        }
                    }
                    if (!processpag) break;
                }
                string Msg = "REGISTROS OBTENIDOS: " + Medicamentos.Count.ToString();
                Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                    Wpf256.CustomControls.TaskDialogIcon.Information);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgbProcessGTIN.End();
            }
        }
        #endregion

        #region btnNoConf
        private void btnNoConf_Click(object sender, RoutedEventArgs e)
        {
            int paginas = 1000;
            int maxrenglones = 80;
            int totalagentes = 20000;
            long idtransaccion = -1;
            string glninformador = "";
            string glnorigen = "";
            string glndestino = "7798168090003";
            string gtin = "";
            string fechaoperaciondesde = "";
            string fechaoperacionhasta = "";
            string fechatransacciondesde = "";
            string fechatranasaccionhasta = "";
            string fechavencimientodesde = "";
            string fechavencimientohasta = "";
            string remito = "";
            string factura = "";
            long idestado = -1;
            string lote = "";
            string serie = "";
            int totaleventos = 30;
            pgbProcessNoConf.Begin(totalagentes);
            List<transacnoconfirmada> TransacNoConfirmadas = new List<transacnoconfirmada>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                bool processpag = true;
                for (int i = 1; i <= totaleventos; i++)
                {
                    int idevento = i;
                    for (int z = 1; z <= paginas; z++)
                    {
                        int renglones = maxrenglones;
                        int intentos = 1;
                        bool process = true;
                        while (process)
                        {
                            try
                            {
                                int pagina = z;
                                getTransaccionesNoConfirmadasResponse response = client.GetTransaccionesNoConfirmadas(idtransaccion,
                                    glninformador, glnorigen, glndestino, gtin, idevento,
                                    fechaoperaciondesde, fechaoperacionhasta,
                                    fechatransacciondesde, fechatranasaccionhasta,
                                    fechavencimientodesde, fechavencimientohasta,
                                    remito, factura, idestado, lote, serie,
                                    pagina, renglones);
                                if (response.@return.errores != null)
                                {
                                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                                }
                                else
                                {
                                    if (response.@return.list != null)
                                    {
                                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                        TransacNoConfirmadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacNoConfirmadas>(XmlCollection);
                                        TransacNoConfirmadas.AddRange(Catalogo.transacnoconfirmadas);
                                        obj.NoConfRegistros = TransacNoConfirmadas.Count.ToString();
                                        pgbProcessNoConf.Update(TransacNoConfirmadas.Count);
                                    }
                                    else
                                    {
                                        processpag = false;
                                        break;
                                    }
                                }
                                process = false;
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("maximum"))
                                {
                                    renglones -= 10;
                                    if (renglones <= 0)
                                        break;
                                }
                                else
                                {
                                    if (ex.Message.Contains("timed out"))
                                    {
                                        intentos++;
                                        if (intentos > 5) throw ex;
                                    }
                                    else throw ex;
                                }
                            }
                        }
                        if (!processpag) break;
                    }
                }
                string Msg = "REGISTROS OBTENIDOS: " + TransacNoConfirmadas.Count.ToString();
                Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                    Wpf256.CustomControls.TaskDialogIcon.Information);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgbProcessNoConf.End();
            }
        }
        #endregion

        #region btnStock
        private void btnStock_Click(object sender, RoutedEventArgs e)
        {
            int paginas = 1000;
            int maxrenglones = 100;
            string gln = "";
            string nombremedicamento = "";
            string presentacionmedicamento = "";
            long cantidadunidades = -1;
            string lote = "";
            string serie = "";
            int totalseries = 100000;
            pgbProcessStock.Begin(totalseries);
            List<GTIN> GTINS = new List<GTIN>();
            //TENGO QUE CARGAR ESTA COLECCION CON TODOS LOS GTIN DE ANMAT
            GTINS.Add(new GTIN { gtin = "07798098720032" });
            List<stock> Stocks = new List<stock>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                foreach (GTIN item in GTINS)
                {
                    bool processpag = true;
                    for (int z = 1; z <= paginas; z++)
                    {
                        int renglones = maxrenglones;
                        int intentos = 1;
                        bool process = true;
                        while (process)
                        {
                            try
                            {
                                int pagina = z;
                                getConsultaStockResponse response = client.GetConsultaStock(item.gtin,
                                    gln, nombremedicamento, cantidadunidades, presentacionmedicamento,
                                    lote, serie, pagina, renglones);
                                if (response.@return.errores != null)
                                {
                                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                                }
                                else
                                {
                                    if (response.@return.list != null)
                                    {
                                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                        Stocks Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Stocks>(XmlCollection);
                                        Stocks.AddRange(Catalogo.stocks);
                                        obj.StockRegistros = Stocks.Count.ToString();
                                        pgbProcessNoConf.Update(Stocks.Count);
                                    }
                                    else
                                    {
                                        processpag = false;
                                        break;
                                    }
                                }
                                process = false;
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("maximum"))
                                {
                                    renglones -= 10;
                                    if (renglones <= 0)
                                        break;
                                }
                                else
                                {
                                    if (ex.Message.Contains("timed out"))
                                    {
                                        intentos++;
                                        if (intentos > 5) throw ex;
                                    }
                                    else throw ex;
                                }
                            }
                        }
                        if (!processpag) break;
                    }
                }
                string Msg = "REGISTROS OBTENIDOS: " + Stocks.Count.ToString();
                Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                    Wpf256.CustomControls.TaskDialogIcon.Information);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
            finally
            {
                pgbProcessStock.End();
            }
        }
        #endregion
    }

    #region cmSnt
    public class cmSnt : Edl256.cmBaseINPC
    {
        #region 07
        private string _idtransaccion07 = "";
        private string _glninformador07 = "";
        private string _glnorigen07 = "";
        private string _glndestino07 = "7798168090003";
        private string _gtin07 = "";
        private string _idevento07 = "1";
        private string _fechaoperaciondesde07 = "";
        private string _fechaoperacionhasta07 = "";
        private string _fechatransacciondesde07 = "";
        private string _fechatransaccionhasta07 = "";
        private string _fechavencimientodesde07 = "";
        private string _fechavencimientohasta07 = "";
        private string _remito07 = "";
        private string _factura07 = "";
        private string _idestado07;
        private string _lote07 = "";
        private string _serie07 = "";
        private long _pagina07 = 1;
        private long _renglones07 = 70;
        public string idTransaccion07
        {
            get { return _idtransaccion07; }
            set { _idtransaccion07 = value; RaisePropertyChanged("idTransaccion07"); }
        }
        public string GLNInformador07
        {
            get { return _glninformador07; }
            set { _glninformador07 = value; RaisePropertyChanged("GLNInformador07"); }
        }
        public string GLNOrigen07
        {
            get { return _glnorigen07; }
            set { _glnorigen07 = value; RaisePropertyChanged("GLNOrigen07"); }
        }
        public string GLNDestino07
        {
            get { return _glndestino07; }
            set { _glndestino07 = value; RaisePropertyChanged("GLNDestino07"); }
        }
        public string GTIN07
        {
            get { return _gtin07; }
            set { _gtin07 = value; RaisePropertyChanged("GTIN07"); }
        }
        public string idEvento07
        {
            get { return _idevento07; }
            set { _idevento07 = value; RaisePropertyChanged("idEvento07"); }
        }
        public string FechaOperacionDesde07
        {
            get { return _fechaoperaciondesde07; }
            set { _fechaoperaciondesde07 = value; RaisePropertyChanged("FechaOperacionDesde07"); }
        }
        public string FechaOperacionHasta07
        {
            get { return _fechaoperacionhasta07; }
            set { _fechaoperacionhasta07 = value; RaisePropertyChanged("FechaOperacionHasta07"); }
        }
        public string FechaTransaccionDesde07
        {
            get { return _fechatransacciondesde07; }
            set { _fechatransacciondesde07 = value; RaisePropertyChanged("FechaTransaccionDesde07"); }
        }
        public string FechaTransaccionHasta07
        {
            get { return _fechatransaccionhasta07; }
            set { _fechatransaccionhasta07 = value; RaisePropertyChanged("FechaTransaccionHasta07"); }
        }
        public string FechaVencimientoDesde07
        {
            get { return _fechavencimientodesde07; }
            set { _fechavencimientodesde07 = value; RaisePropertyChanged("FechaVencimientoDesde07"); }
        }
        public string FechaVencimientoHasta07
        {
            get { return _fechavencimientohasta07; }
            set { _fechavencimientohasta07 = value; RaisePropertyChanged("FechaVencimientoHasta07"); }
        }
        public string Remito07
        {
            get { return _remito07; }
            set { _remito07 = value; RaisePropertyChanged("Remito07"); }
        }
        public string Factura07
        {
            get { return _factura07; }
            set { _factura07 = value; RaisePropertyChanged("Factura07"); }
        }
        public string idEstado07
        {
            get { return _idestado07; }
            set { _idestado07 = value; RaisePropertyChanged("idEstado07"); }
        }
        public string Lote07
        {
            get { return _lote07; }
            set { _lote07 = value; RaisePropertyChanged("Lote07"); }
        }
        public string Serie07
        {
            get { return _serie07; }
            set { _serie07 = value; RaisePropertyChanged("Serie07"); }
        }
        public long Pagina07
        {
            get { return _pagina07; }
            set { _pagina07 = value; RaisePropertyChanged("Pagina07"); }
        }
        public long Renglones07
        {
            get { return _renglones07; }
            set { _renglones07 = value; RaisePropertyChanged("Renglones07"); }
        }
        #endregion

        #region 08
        private string _gtin08 = "07798098720032";
        private string _gln08 = "";
        private string _nombremedicamento08 = "";
        private string _cantidadunidades08 = "";
        private string _presentacionmedicamento08 = "";
        private string _lote08 = "";
        private string _serie08 = "";
        private long _pagina08 = 1;
        private long _renglones08 = 100;
        public string GTIN08
        {
            get { return _gtin08; }
            set { _gtin08 = value; RaisePropertyChanged("GTIN08"); }
        }
        public string GLN08
        {
            get { return _gln08; }
            set { _gln08 = value; RaisePropertyChanged("GLN08"); }
        }
        public string NombreMedicamento08
        {
            get { return _nombremedicamento08; }
            set { _nombremedicamento08 = value; RaisePropertyChanged("NombreMedicamento08"); }
        }
        public string CantidadUnidades08
        {
            get { return _cantidadunidades08; }
            set { _cantidadunidades08 = value; RaisePropertyChanged("CantidadUnidades08"); }
        }
        public string PresentacionMedicamento08
        {
            get { return _presentacionmedicamento08; }
            set { _presentacionmedicamento08 = value; RaisePropertyChanged("PresentacionMedicamento08"); }
        }
        public string Lote08
        {
            get { return _lote08; }
            set { _lote08 = value; RaisePropertyChanged("Lote08"); }
        }
        public string Serie08
        {
            get { return _serie08; }
            set { _serie08 = value; RaisePropertyChanged("Serie08"); }
        }
        public long Pagina08
        {
            get { return _pagina08; }
            set { _pagina08 = value; RaisePropertyChanged("Pagina08"); }
        }
        public long Renglones08
        {
            get { return _renglones08; }
            set { _renglones08 = value; RaisePropertyChanged("Renglones08"); }
        }
        #endregion

        #region 10
        private string _idtransaccion10 = "";
        private string _glninformador10 = "";
        private string _glnorigen10 = "7798168090003";
        private string _glndestino10 = "";
        private string _gtin10 = "";
        private string _idevento10 = "1";
        private string _fechaoperaciondesde10 = "";
        private string _fechaoperacionhasta10 = "";
        private string _fechatransacciondesde10 = "";
        private string _fechatransaccionhasta10 = "";
        private string _fechavencimientodesde10 = "";
        private string _fechavencimientohasta10 = "";
        private string _remito10 = "";
        private string _factura10 = "";
        private long _pagina10 = 1;
        private long _renglones10 = 10;
        public string idTransaccion10
        {
            get { return _idtransaccion10; }
            set { _idtransaccion10 = value; RaisePropertyChanged("idTransaccion10"); }
        }
        public string GLNInformador10
        {
            get { return _glninformador10; }
            set { _glninformador10 = value; RaisePropertyChanged("GLNInformador10"); }
        }
        public string GLNOrigen10
        {
            get { return _glnorigen10; }
            set { _glnorigen10 = value; RaisePropertyChanged("GLNOrigen10"); }
        }
        public string GLNDestino10
        {
            get { return _glndestino10; }
            set { _glndestino10 = value; RaisePropertyChanged("GLNDestino10"); }
        }
        public string GTIN10
        {
            get { return _gtin10; }
            set { _gtin10 = value; RaisePropertyChanged("GTIN10"); }
        }
        public string idEvento10
        {
            get { return _idevento10; }
            set { _idevento10 = value; RaisePropertyChanged("idEvento10"); }
        }
        public string FechaOperacionDesde10
        {
            get { return _fechaoperaciondesde10; }
            set { _fechaoperaciondesde10 = value; RaisePropertyChanged("FechaOperacionDesde10"); }
        }
        public string FechaOperacionHasta10
        {
            get { return _fechaoperacionhasta10; }
            set { _fechaoperacionhasta10 = value; RaisePropertyChanged("FechaOperacionHasta10"); }
        }
        public string FechaTransaccionDesde10
        {
            get { return _fechatransacciondesde10; }
            set { _fechatransacciondesde10 = value; RaisePropertyChanged("FechaTransaccionDesde10"); }
        }
        public string FechaTransaccionHasta10
        {
            get { return _fechatransaccionhasta10; }
            set { _fechatransaccionhasta10 = value; RaisePropertyChanged("FechaTransaccionHasta10"); }
        }
        public string FechaVencimientoDesde10
        {
            get { return _fechavencimientodesde10; }
            set { _fechavencimientodesde10 = value; RaisePropertyChanged("FechaVencimientoDesde10"); }
        }
        public string FechaVencimientoHasta10
        {
            get { return _fechavencimientohasta10; }
            set { _fechavencimientohasta10 = value; RaisePropertyChanged("FechaVencimientoHasta10"); }
        }
        public string Remito10
        {
            get { return _remito10; }
            set { _remito10 = value; RaisePropertyChanged("Remito10"); }
        }
        public string Factura10
        {
            get { return _factura10; }
            set { _factura10 = value; RaisePropertyChanged("Factura10"); }
        }
        public long Pagina10
        {
            get { return _pagina10; }
            set { _pagina10 = value; RaisePropertyChanged("Pagina10"); }
        }
        public long Renglones10
        {
            get { return _renglones10; }
            set { _renglones10 = value; RaisePropertyChanged("Renglones10"); }
        }
        #endregion

        #region 11
        private string _idtransaccion11 = "";
        private string _glnorigen11 = "";
        private string _glndestino11 = "9992026300008";
        private string _gtin11 = "";
        private string _idevento11 = "";
        //private string _fechaoperaciondesde11 = "15/10/2020";
        //private string _fechaoperacionhasta11 = "15/10/2020";
        private string _fechaoperaciondesde11 = "";
        private string _fechaoperacionhasta11 = "";
        private string _fechatransacciondesde11 = "";
        private string _fechatransaccionhasta11 = "";
        private string _fechavencimientodesde11 = "";
        private string _fechavencimientohasta11 = "";
        private string _remito11 = "";
        private string _factura11 = "";
        private string _idestado11 = "";
        private long _pagina11 = 1;
        private long _idprograma11 = 10;
        public string idTransaccion11
        {
            get { return _idtransaccion11; }
            set { _idtransaccion11 = value; RaisePropertyChanged("idTransaccion11"); }
        }
        public string GLNOrigen11
        {
            get { return _glnorigen11; }
            set { _glnorigen11 = value; RaisePropertyChanged("GLNOrigen11"); }
        }
        public string GLNDestino11
        {
            get { return _glndestino11; }
            set { _glndestino11 = value; RaisePropertyChanged("GLNDestino11"); }
        }
        public string GTIN11
        {
            get { return _gtin11; }
            set { _gtin11 = value; RaisePropertyChanged("GTIN11"); }
        }
        public string idEvento11
        {
            get { return _idevento11; }
            set { _idevento11 = value; RaisePropertyChanged("idEvento11"); }
        }
        public string FechaOperacionDesde11
        {
            get { return _fechaoperaciondesde11; }
            set { _fechaoperaciondesde11 = value; RaisePropertyChanged("FechaOperacionDesde11"); }
        }
        public string FechaOperacionHasta11
        {
            get { return _fechaoperacionhasta11; }
            set { _fechaoperacionhasta11 = value; RaisePropertyChanged("FechaOperacionHasta11"); }
        }
        public string FechaTransaccionDesde11
        {
            get { return _fechatransacciondesde11; }
            set { _fechatransacciondesde11 = value; RaisePropertyChanged("FechaTransaccionDesde11"); }
        }
        public string FechaTransaccionHasta11
        {
            get { return _fechatransaccionhasta11; }
            set { _fechatransaccionhasta11 = value; RaisePropertyChanged("FechaTransaccionHasta11"); }
        }
        public string FechaVencimientoDesde11
        {
            get { return _fechavencimientodesde11; }
            set { _fechavencimientodesde11 = value; RaisePropertyChanged("FechaVencimientoDesde11"); }
        }
        public string FechaVencimientoHasta11
        {
            get { return _fechavencimientohasta11; }
            set { _fechavencimientohasta11 = value; RaisePropertyChanged("FechaVencimientoHasta11"); }
        }
        public string Remito11
        {
            get { return _remito11; }
            set { _remito11 = value; RaisePropertyChanged("Remito11"); }
        }
        public string Factura11
        {
            get { return _factura11; }
            set { _factura11 = value; RaisePropertyChanged("Factura11"); }
        }
        public string idEstado11
        {
            get { return _idestado11; }
            set { _idestado11 = value; RaisePropertyChanged("idEstado11"); }
        }
        public long Pagina11
        {
            get { return _pagina11; }
            set { _pagina11 = value; RaisePropertyChanged("Pagina11"); }
        }
        public long idPrograma11
        {
            get { return _idprograma11; }
            set { _idprograma11 = value; RaisePropertyChanged("idPrograma11"); }
        }
        #endregion

        #region 12
        private string _gln12 = "9992039300002";
        private string _cuit12 = "";
        private string _descripcion12 = "";
        private string _idprovincia12 = "20";
        private string _idtipoagente12 = "6";
        private long _pagina12 = 1;
        private long _renglones12 = 100;
        public string GLN12
        {
            get { return _gln12; }
            set { _gln12 = value; RaisePropertyChanged("GLN12"); }
        }
        public string CUIT12
        {
            get { return _cuit12; }
            set { _cuit12 = value; RaisePropertyChanged("CUIT12"); }
        }
        public string Descripcion12
        {
            get { return _descripcion12; }
            set { _descripcion12 = value; RaisePropertyChanged("Descripcion12"); }
        }
        public string idProvincia12
        {
            get { return _idprovincia12; }
            set { _idprovincia12 = value; RaisePropertyChanged("idProvincia12"); }
        }
        public string idTipoAgente12
        {
            get { return _idtipoagente12; }
            set { _idtipoagente12 = value; RaisePropertyChanged("idTipoAgente12"); }
        }
        public long Pagina12
        {
            get { return _pagina12; }
            set { _pagina12 = value; RaisePropertyChanged("Pagina12"); }
        }
        public long Renglones12
        {
            get { return _renglones12; }
            set { _renglones12 = value; RaisePropertyChanged("Renglones12"); }
        }
        #endregion

        #region 13
        private string _cuit13 = "";
        private string _gtin13 = "";
        private string _descripcion13 = "";
        private string _idmonodroga13 = "";
        private long _pagina13 = 1;
        private long _renglones13 = 100;
        public string CUIT13
        {
            get { return _cuit13; }
            set { _cuit13 = value; RaisePropertyChanged("CUIT13"); }
        }
        public string GTIN13
        {
            get { return _gtin13; }
            set { _gtin13 = value; RaisePropertyChanged("GTIN13"); }
        }
        public string Descripcion13
        {
            get { return _descripcion13; }
            set { _descripcion13 = value; RaisePropertyChanged("Descripcion13"); }
        }
        public string idMonodroga13
        {
            get { return _idmonodroga13; }
            set { _idmonodroga13 = value; RaisePropertyChanged("idMonodroga13"); }
        }
        public long Pagina13
        {
            get { return _pagina13; }
            set { _pagina13 = value; RaisePropertyChanged("Pagina13"); }
        }
        public long Renglones13
        {
            get { return _renglones13; }
            set { _renglones13 = value; RaisePropertyChanged("Renglones13"); }
        }
        #endregion


        private string _noconfregistros;
        public string NoConfRegistros
        {
            get { return _noconfregistros; }
            set { _noconfregistros = value; RaisePropertyChanged("NoConfRegistros"); }
        }

        private string _stockregistros;
        public string StockRegistros
        {
            get { return _stockregistros; }
            set { _stockregistros = value; RaisePropertyChanged("StockRegistros"); }
        }

        private string _alertadosregistros;
        public string AlertadosRegistros
        {
            get { return _alertadosregistros; }
            set { _alertadosregistros = value; RaisePropertyChanged("AlertadosRegistros"); }
        }

        private string _glnregistros;
        public string GLNRegistros
        {
            get { return _glnregistros; }
            set { _glnregistros = value; RaisePropertyChanged("GLNRegistros"); }
        }

        private string _gtinregistros;
        public string GTINRegistros
        {
            get { return _gtinregistros; }
            set { _gtinregistros = value; RaisePropertyChanged("GTINRegistros"); }
        }
    }
    #endregion

    #region Medicamento
    public class GTIN
    {
        public string gtin { get; set; }
    }

    [XmlRoot("ArrayOfMedicamentoPlain")]
    public class Medicamentos
    {
        [XmlElement("medicamentoPlain")]
        public medicamento[] medicamentos { get; set; }
    }

    [Serializable()]
    public class monodroga
    {
        [XmlElement("_c_monodroga")]
        public string _c_monodroga { get; set; }
        [XmlElement("_d_monodroga")]
        public string _d_monodroga { get; set; }
    }
    public class medicamento
    {
        [XmlElement("descripcion")]
        public string descripcion { get; set; }
        [XmlElement("disposicion_trazabilidad")]
        public string disposicion_trazabilidad { get; set; }
        [XmlElement("fecha_alta")]
        public string fecha_alta { get; set; }
        [XmlElement("fecha_ult_modificacion")]
        public string fecha_ult_modificacion { get; set; }
        [XmlElement("forma")]
        public string forma { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("gtin")]
        public string gtin { get; set; }

        [XmlArray("monodrogas")]
        [XmlArrayItem("monodroga", typeof(monodroga))]
        public monodroga[] monodrogas { get; set; }

        [XmlElement("presentacion")]
        public string presentacion { get; set; }
        [XmlElement("unidades")]
        public string unidades { get; set; }
    }
    #endregion

    #region Agente
    [XmlRoot("ArrayOfAgentePlain")]
    public class Agentes
    {
        [XmlElement("agentePlain")]
        public List<agente> agentes { get; set; }
    }
    public class agente
    {
        [XmlElement("codigo_postal")]
        public string codigo_postal { get; set; }
        [XmlElement("cuit")]
        public string cuit { get; set; }
        [XmlElement("direccion")]
        public string direccion { get; set; }
        [XmlElement("email")]
        public string email { get; set; }
        [XmlElement("entre_calle_1")]
        public string entre_calle_1 { get; set; }
        [XmlElement("entre_calle_2")]
        public string entre_calle_2 { get; set; }
        [XmlElement("fecha_alta")]
        public string fecha_alta { get; set; }
        [XmlElement("fecha_ult_modificacion")]
        public string fecha_ult_modificacion { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("id_localidad")]
        public string id_localidad { get; set; }
        [XmlElement("id_provincia")]
        public string id_provincia { get; set; }
        [XmlElement("id_tipo_agente")]
        public string id_tipo_agente { get; set; }
        [XmlElement("nombre_localidad")]
        public string nombre_localidad { get; set; }
        [XmlElement("nombre_provincia")]
        public string nombre_provincia { get; set; }
        [XmlElement("nombre_tipo_agente")]
        public string nombre_tipo_agente { get; set; }
        [XmlElement("numero")]
        public string numero { get; set; }
        [XmlElement("razon_social")]
        public string razon_social { get; set; }
        [XmlElement("telefono")]
        public string telefono { get; set; }
    }
    #endregion

    #region TransacNoConfirmadas
    [XmlRoot("ArrayOfTransaccionPlainWS")]
    public class TransacNoConfirmadas
    {
        [XmlElement("transaccionPlainWS")]
        public transacnoconfirmada[] transacnoconfirmadas { get; set; }
    }
    public class transacnoconfirmada
    {
        [XmlElement("_d_evento")]
        public string _d_evento { get; set; }
        [XmlElement("_f_evento")]
        public string _f_evento { get; set; }
        [XmlElement("_f_transaccion")]
        public string _f_transaccion { get; set; }
        [XmlElement("_gln_destino")]
        public string _gln_destino { get; set; }
        [XmlElement("_gln_origen")]
        public string _gln_origen { get; set; }
        [XmlElement("_gtin")]
        public string _gtin { get; set; }
        [XmlElement("_id_evento")]
        public string _id_evento { get; set; }
        [XmlElement("_id_transaccion")]
        public string _id_transaccion { get; set; }
        [XmlElement("_id_transaccion_global")]
        public string _id_transaccion_global { get; set; }
        [XmlElement("_lote")]
        public string _lote { get; set; }
        [XmlElement("_n_remito")]
        public string _n_remito { get; set; }
        [XmlElement("_nombre")]
        public string _nombre { get; set; }
        [XmlElement("_numero_serial")]
        public string _numero_serial { get; set; }
        [XmlElement("_razon_social_destino")]
        public string _razon_social_destino { get; set; }
        [XmlElement("_razon_social_origen")]
        public string _razon_social_origen { get; set; }
        [XmlElement("_vencimiento")]
        public string _vencimiento { get; set; }
    }
    #endregion

    #region Stock
    [XmlRoot("ArrayOfConsultaStockMedicamentoWS")]
    public class Stocks
    {
        [XmlElement("consultaStockMedicamentoWS")]
        public stock[] stocks { get; set; }
    }
    public class stock
    {
        [XmlElement("forma")]
        public string forma { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("gtin")]
        public string gtin { get; set; }
        [XmlElement("nombre")]
        public string nombre { get; set; }
        [XmlElement("p_unidades")]
        public string p_unidades { get; set; }
        [XmlElement("presentacion")]
        public string presentacion { get; set; }
        [XmlElement("serie")]
        public string serie { get; set; }
    }
    #endregion
}

