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

namespace AppWPF
{
    public partial class cnRepsPrinters : Wpf256.cnReps
    {
        public cnRepsPrinters()
        {
            EdlWPF.rfUser def = new EdlWPF.rfUser();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlWPF.rfUser();
            ReportTypes.Add(new Edl256.edReportType { Name = "IMPRESORAS", VerticalOrientation = false });
            ReportFilter = "ACTIVAS,INACTIVAS,TODAS";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
                BrlWPF.brPrinters oBiz = new BrlWPF.brPrinters();
                List<EdlWPF.enPrinter> oCol = oBiz.RepData(obj.Filter, Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.Location).ThenBy(x => x.Name).ToList();
                Reports.dsRepUtilidades.dtPrintersDataTable dt = new Reports.dsRepUtilidades.dtPrintersDataTable();
                foreach (EdlWPF.enPrinter oEnt in SortedList)
                {
                    dt.AdddtPrintersRow(Wpf256.BaseHelper.StrZero(oEnt.PrinterID, 3),
                        oEnt.Name, oEnt.Description, oEnt.Location,oEnt.IPAddress,
                        Wpf256.BaseHelper.BoolToString(oEnt.Active),
                        Wpf256.BaseHelper.BoolToString(oEnt.Maintenance));
                }
                oCF.Clear();
                FormRep.BuildReport(new Reports.rpPrinters(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}