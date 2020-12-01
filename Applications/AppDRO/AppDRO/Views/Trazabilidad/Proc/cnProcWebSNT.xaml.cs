using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnProcWebSNT : Wpf256.cnProm
    {
        public cnProcWebSNT()
        {
            EdlDRO.cmWebSNT def = new EdlDRO.cmWebSNT();
            Wpf256.InpcHelper.ResetProperties(def);
            _oEntContext = new EdlDRO.cmWebSNT();
            string[] Process = { "WEBSERVICE TRAZABILIDAD" };
            _oProcess = Process;
            InitializeComponent();
            EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
            dtgProcTypes.ItemsSource = obj.ProcTypes;
            dtgProcess.ItemsSource = obj.Process;
        }

        #region Init
        public override void Init()
        {
            base.Init();
            dtgProcTypes.IsEnabled = true;
        }
        #endregion

        #region MouseDoubleClick
        private void dtgProcTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.Content.ToString() == "PRO")
                {
                    EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
                    obj.ProcTypes.Update(x => x.Process = !x.Process);
                }
            }
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
                oProcRun.Clear();
                pgbBegin(obj.Process.Count());
                int Index = 0;
                foreach (Edl256.dgProcess item in obj.Process)
                {
                    RunProcess(obj, item);
                    string flag = String.IsNullOrEmpty(item.ErrorMsg) ? "green" : "red";
                    obj.Process.Where(x => x.ProcTypeID == item.ProcTypeID).Update(x => x.Flag = flag);
                    Index++;
                    Dispatcher.Invoke(() =>
                    {
                        dtgProcess.Items.Refresh();
                        dtgProcess.SelectedIndex = Index;
                        if (dtgProcess.SelectedItem != null)
                        {
                            dtgProcess.ScrollIntoView(dtgProcess.SelectedItem);
                        }
                        pgbUpdate(Index);
                    });
                    oProcRun.Add(new Edl256.edProcess { ErrorMsg = item.ErrorMsg });
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    dtgProcess.Items.Refresh();
                });
            }
            return RetVal;
        }
        #endregion

        #region RunProcess
        private void RunProcess(EdlDRO.cmWebSNT obj, Edl256.dgProcess item)
        {
            switch(item.ProcTypeID)
            {
                case 0:
                    break;
            }
        }
        #endregion

        #region RunGLN
        private void RunGLN(EdlDRO.cmWebSNT obj, int ProcTypeID)
        {
            int provincias = 24;
            int tiposagentes = 10;
            int paginas = 1000;
            int maxrenglones = 90;
            int totalagentes = 30000;
            string gln = "";
            string cuit = "";
            string description = "";
            pgpBegin(totalagentes);
            List<SntDRO.agente> Agentes = new List<SntDRO.agente>();
            try
            {
                //WslSNT.Service client = new WslSNT.Service(
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                //for (int x = 1; x <= provincias; x++)
                //{
                //    for (int y = 1; y <= tiposagentes; y++)
                //    {
                //        int renglones = maxrenglones;
                //        bool processpag = true;
                //        for (int z = 1; z <= paginas; z++)
                //        {
                //            int intentos = 1;
                //            bool process = true;
                //            while (process)
                //            {
                //                try
                //                {
                //                    int idprovincia = x;
                //                    int idtipoagente = y;
                //                    int pagina = z;
                //                    getCatalogoElectronicoByGLNResponse response = client.GetCatalogoElectronicoByGLN(gln, cuit,
                //                        description, idprovincia, idtipoagente, pagina, renglones);
                //                    if (response.@return.errores != null)
                //                    {
                //                        Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                //                            response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                //                    }
                //                    else
                //                    {
                //                        if (response.@return.list != null)
                //                        {
                //                            string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                //                            Agentes Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Agentes>(XmlCollection);
                //                            Agentes.AddRange(Catalogo.agentes);
                //                            obj.Process.Where(q => q.ProcTypeID == ProcTypeID).Update(q => q.Registros = Agentes.Count);
                //                            pgpUpdate(Agentes.Count);
                //                        }
                //                        else
                //                        {
                //                            processpag = false;
                //                            break;
                //                        }
                //                    }
                //                    process = false;
                //                }
                //                catch (Exception ex)
                //                {
                //                    if (ex.Message.Contains("maximum"))
                //                    {
                //                        renglones -= 10;
                //                        if (renglones <= 0)
                //                            break;
                //                    }
                //                    else
                //                    {
                //                        if (ex.Message.Contains("timed out"))
                //                        {
                //                            intentos++;
                //                            if (intentos > 5) throw ex;
                //                        }
                //                        else throw ex;
                //                    }
                //                }
                //            }
                //            if (!processpag) break;
                //        }
                //    }
                //}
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
                pgpEnd();
            }
        }
        #endregion

    }
}


