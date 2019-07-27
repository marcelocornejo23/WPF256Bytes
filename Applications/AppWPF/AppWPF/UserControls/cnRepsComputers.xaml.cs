using System;
using System.Collections.Generic;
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
using System.Data;
using System.Data.SqlClient;

namespace AppWPF
{
    public partial class cnRepsComputers : Wpf256.cnReps
    {
        public cnRepsComputers()
        {
            Edl256.cmReps def = new Edl256.cmReps();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new Edl256.cmReps();
            ReportTypes.Add(new Edl256.edReportType { Name= "COMPUTADORAS", VerticalOrientation = false });
            //ReportTypes.Add(new Edl256.edReportType { Name = "COMPUTADORAS INACTIVAS", VerticalOrientation = false, UserLevelID = 1 });
            ReportFilter = "ACTIVAS,INACTIVAS,TODAS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
                BrlWPF.brComputers oBiz = new BrlWPF.brComputers();
                List<EdlWPF.enComputer> oCol = oBiz.RepData(obj.Filter, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Location).ThenBy(x=>x.Name).ToList();
                Reports.dsRepUtilidades.dtComputersDataTable dt = new Reports.dsRepUtilidades.dtComputersDataTable();
                foreach (EdlWPF.enComputer oEnt in SortedList)
                {
                    dt.AdddtComputersRow(Wpf256.BaseHelper.StrZero(oEnt.ComputerID, 3),
                        oEnt.Name, oEnt.Description ,oEnt.Location,oEnt.IPAddress,oEnt.Users,
                        Wpf256.BaseHelper.BoolToString(oEnt.Active),
                        Wpf256.BaseHelper.BoolToString(oEnt.Maintenance));
                }
                oCF.Clear();
                //oCF.Add(new Edl256.dtColumnFormat { Caption = "Importe", MaxLength = 12, Format="N", DecimalPrecision = 3 ,Note="Importe Facturado"});
                //oCF.Add(new Edl256.dtColumnFormat { Caption = "Entero", MaxLength = 6, Format="Z" });
                //oCF.Add(new Edl256.dtColumnFormat { Caption = "Fecha", MaxLength=8, Format = "D" });
                //oCF.Add(new Edl256.dtColumnFormat { Caption = "FechayHora", MaxLength=17, Format = "T" });
                FormRep.BuildReport(new Reports.rpComputers(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}