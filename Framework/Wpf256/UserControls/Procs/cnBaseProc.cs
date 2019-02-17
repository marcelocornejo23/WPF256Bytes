using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public class cnBaseProc : cnChildForm
    {
        public string[] _oProcess;

        public CustomControls.ccProgressBar pgb;
        public CustomControls.ccProgressBar pgp;
        public System.ComponentModel.BackgroundWorker RunProcess = new System.ComponentModel.BackgroundWorker();
        public string RetVal = "";
        public string Result = "";

        public cnBaseProc()
        {
            _oEntContext = new Edl256.cmProc();
            Loaded += OnLoaded;
            RunProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(RunProcess_DoWork);
            RunProcess.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(RunProcess_RunWorkerCompleted);
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DockPanel dpParent = ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                bcChildWindow ucParent = ControlsHelper.FindParent<bcChildWindow>(dpParent);
                if (ucParent != null)
                {
                    ucParent.DataContext = _oEntContext;
                    DockPanel dkp = (DockPanel)ucParent.FindName("dkpProcess");
                    if (dkp != null)
                    {
                        CustomControls.ccLblComboLis ctr = (CustomControls.ccLblComboLis)dkp.FindName("ProcID");
                        if (ctr != null)
                        {
                            ctr.StrLoaded(_oProcess);
                        }
                    }
                }
            }
        }
        #endregion

        #region RunProcess_DoWork
        public virtual void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e) { }
        #endregion

        #region RunProcess_RunWorkerCompleted
        public virtual void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e) {}
        #endregion

        #region Process
        public virtual string Process(int ProcID) { return ""; }
        #endregion

        #region ValidBeginProcess
        public virtual string ValidBeginProcess(int ProcID) { return ""; }
        #endregion

        #region GetProcFolder
        public string GetProcFolder()
        {
            string RetVal = "";
            string Title = "";
            try
            {
                DockPanel dpParent = ControlsHelper.FindParent<DockPanel>(this);
                if (dpParent != null)
                {
                    bcChildWindow ucParent = ControlsHelper.FindParent<bcChildWindow>(dpParent);
                    if (ucParent != null)
                    {
                        Title = "\\" + ucParent.Title.ToString().Replace(" ", "_");
                        Brl256.brProcess oBiz = new Brl256.brProcess();
                        RetVal = oBiz.GetProcFolder(ucParent.Title.ToString());
                    }
                }
                if (RetVal == "")
                    RetVal = "C:\\ARCHIVOS" + Title;
            }
            catch (Exception) { }
            return RetVal;
        }
        #endregion
    }
}