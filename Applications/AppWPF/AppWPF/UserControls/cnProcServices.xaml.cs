using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppWPF
{
    public partial class cnProcServices : Wpf256.cnProc
    {
        public cnProcServices()
        {
            string[] Process = { "EJECUCION DE SERVICIOS" };
            _oProcess = Process;
            InitializeComponent();
        }

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                BrlWPF.brParameters oBiz = new BrlWPF.brParameters();
                Edl256.enParameters oEnt = oBiz.GetParameters("");
                if (String.IsNullOrEmpty(oEnt.SRVFileName))
                {
                    RetVal = "NO SE ENCUENTRA NINGUN SERVICIO HABILITADO";
                }
                else
                {
                    ProcessStartInfo oDos = new ProcessStartInfo();
                    oDos.UseShellExecute = true;
                    oDos.FileName = oEnt.SRVFileName;
                    oDos.WorkingDirectory = oEnt.SRVFilePath;
                    System.Diagnostics.Process.Start(oDos);
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion
    }
}

