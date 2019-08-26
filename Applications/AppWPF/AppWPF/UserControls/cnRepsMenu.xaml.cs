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
    public partial class cnRepsMenu : Wpf256.cnReps
    {
        public cnRepsMenu()
        {
            EdlWPF.rfMenu def = new EdlWPF.rfMenu();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlWPF.rfMenu();
            ReportTypes.Add(new Edl256.edReportType { Name = "MENU DEL SISTEMA", VerticalOrientation = false });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlWPF.rfMenu obj = (EdlWPF.rfMenu)_oEntContext;
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                List<EdlWPF.cmMenu> oCol = oBiz.RepData(obj.PadID,Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum);
                Reports.dsRepUtilidades.dtMenuDataTable dt = new Reports.dsRepUtilidades.dtMenuDataTable();
                foreach (EdlWPF.cmMenu oEnt in SortedList)
                {
                    dt.AdddtMenuRow(oEnt.PadMenu,
                        oEnt.SubMenu,
                        oEnt.Header,
                        oEnt.AssemblyName,
                        oEnt.ParentControl,
                        oEnt.UserControl,
                        oEnt.Icon,
                        oEnt.Parameter,
                        oEnt.AccessFilterName);
                }
                FormRep.BuildReport(new Reports.rpMenu(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}