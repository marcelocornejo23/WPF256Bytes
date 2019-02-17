using System;
using System.Collections.Generic;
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

namespace AppDRO
{
    public partial class cnProcUpdGral : Wpf256.cnProc
    {
        public cnProcUpdGral()
        {
            string[] Process = { "PROCESO DE AJUSTES GENERALES", "PROCESO CON ERROR" , "PROCESO SIN RESPUESTA"};
            _oProcess = Process;
            InitializeComponent();
        }

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                int beklemeSuresi = 100;//1000 = 1sec
                int pgbMax = ProcID == 1 ? 100 : 10; ;
                pgbBegin(pgbMax);
                for (int i = 0; i < pgbMax; i++)
                {
                    Thread.Sleep(beklemeSuresi);
                    pgbUpdate(i + 1);
                    if (ProcID==2)
                    {
                        int a = 0;
                        int b = 10;
                        double c = b / a;
                    }
                }
                switch(ProcID)
                {
                    case 1:
                        RetVal = "Y LA LETRA DICE ASIII: " + Environment.NewLine + Environment.NewLine +
                            "EL VINO Y LA DROGA ME VUELAN LA MENTE YO VENGO A ALENTARTE CON TODA ESTA GENTE GANES O PIERDAS NO ME INTERESA TE SIGO RELOCO SIEMPRE DE LA CABEZA VAMOS A MATAR A TODOS LOS MILICOS A TODOS LOS VAMOS A MATAR A LOS PUTOS DE ARROYITO";
                        break;
                    case 2:
                        RetVal = "PROCESO NUMERO (" + ProcID.ToString() + ") EJECUTADO OK";
                        break;
                    case 3:
                        RetVal = "";
                        break;
                    case 4:
                        RetVal = "infProgress";
                        break;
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

