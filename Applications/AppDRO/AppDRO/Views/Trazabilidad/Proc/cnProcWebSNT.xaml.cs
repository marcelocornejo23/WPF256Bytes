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
        private Edl256.cmProcess obj;
        public cnProcWebSNT()
        {
            DataContext = new Edl256.cmProcess();
            string[] Process = { "WEBSERVICE TRAZABILIDAD" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (Edl256.cmProcess)DataContext;
            obj.ProcTypes.Clear();
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 0,
                ProcTypeName = "CATALOGO AGENTES GLN"
            });
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 1,
                ProcTypeName = "CATALOGO MEDICAMENTOS GTIN"
            });
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 2,
                ProcTypeName = "ACTUALIZACION DE STOCK"
            });
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 3,
                ProcTypeName = "ENVIOS PROPIOS ALERTADOS"
            });
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 4,
                ProcTypeName = "TRANSACCIONES NO CONFIRMADAS"
            });
            obj.ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 5,
                ProcTypeName = "TRANSACCIONES INFORMADAS"
            });
            dtgProcTypes.ItemsSource = obj.ProcTypes;
            dtgProcess.ItemsSource = obj.Process;
        }
        #endregion

        #region Init
        public override void Init()
        {
            base.Init();
            if (obj != null)
            {
                obj.ProcTypes.Update(x => x.Process = false);
                obj.Process.Clear();
            }
            dtgProcTypes.IsEnabled = true;
        }
        #endregion

        #region MouseDoubleClick
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            obj.SetCollection();
            ucParent.btnEnabled(obj.Process.Count > 0 ? true : false);
        }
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
                    obj.ProcTypes.Update(x => x.Process = !x.Process);
                }
            }
            obj.SetCollection();
            ucParent.btnEnabled(obj.Process.Count > 0 ? true : false);
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                oProcRun.Clear();
                pgbBegin(obj.Process.Count()+1);
                int Index = 1;
                pgbUpdate(Index);
                foreach (Edl256.dgProcess item in obj.Process)
                {
                    RunProcess(item.ProcTypeID);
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
        private void RunProcess(int ProcTypeID)
        {
            string[] Result = new string[2];
            Result = SntDRO.brWebService.UpdData(ProcTypeID, Wpf256.bcApplication._UserLog);
            obj.Process.Where(x => x.ProcTypeID == ProcTypeID).Update(x => x.Registros = Edl256.Helper.ConvertToInt32(Result[0]));
            obj.Process.Where(x => x.ProcTypeID == ProcTypeID).Update(x => x.ErrorMsg = Result[1]);
        }
        #endregion
    }
}


