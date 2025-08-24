using Brl256;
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
    public class cnProc : cnBaseProc
    {
        #region RunProcess_DoWork
        public void Execute(int ProcID)
        {
            RunProcess.RunWorkerAsync(ProcID);
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            Result = "PROCESO EJECUTADO SATISFACTORIAMENTE";
            RetVal = "";
            try
            {
                RetVal = Process((int)e.Argument);
            }
            catch (Exception exCmd)
            {
                if (exCmd.Message == "A task was canceled.")
                {
                    Result = "PROCESO CANCELADO";
                }
                else
                {
                    try
                    {
                        Dispatcher.Invoke(() =>
                        {
                            pgbEnd();
                        });
                    }
                    catch { }
                    RetVal = exCmd.Message;
                    Result = "PROCESO EJECUTADO CON ERRORES";
                }
            }
        }
        #endregion

        #region RunProcess_RunWorkerCompleted
        public override void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                CustomControls.ccLblTextBlox lbl = (CustomControls.ccLblTextBlox)chw.FindName("LblProcess");
                if (lbl != null)
                {
                    lbl.Key = Result;
                    lbl.Value = RetVal;
                }
                DockPanel dkp = (DockPanel)chw.FindName("dkpResult");
                if (dkp != null) dkp.Visibility = Visibility.Visible;
            }
        }
        #endregion

        #region ProgressBar
        public void pgbBegin(double Value)
        {
            Dispatcher.Invoke(() =>
            {
                bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    pgb = (CustomControls.ccProgressBar)chw.FindName("pgbProcess");
                    if (pgb != null) pgb.Begin(Value);
                }
            });
        }

        public void pgbUpdate(double Value)
        {
            Dispatcher.Invoke(() =>
            {
                pgb.Update(Value);
            });
        }

        public void pgbEnd()
        {
            try
            {
                if (pgb != null)
                {
                    pgb.End();
                }
            }
            catch { }
        }
        #endregion
    }
}
