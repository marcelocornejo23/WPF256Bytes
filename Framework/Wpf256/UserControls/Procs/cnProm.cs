using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
    public class cnProm : cnBaseProc
    {
        public List<Edl256.edProcess> oProcRun = new List<Edl256.edProcess>();
        public string FolderUnZip = "";
        public Edl256.cmBaseINPC _oDefContext;
        public ucProm ucParent;
        public cnProm()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ucParent = (ucProm)Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (ucParent != null)
                {
                    ucParent.DataContext = _oEntContext;
                }
                Init();
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region Init
        public virtual void Init()
        {
            if (_oEntContext != null)
            {
                if (_oDefContext != null)
                    Edl256.InpcHelper.CopyObject(_oDefContext, _oEntContext);
                else
                    Edl256.InpcHelper.ResetProperties(_oEntContext);
            }
            ucParent.btnEnabled(ucParent.btnInitEnabled);
        }
        #endregion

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
                if (RetVal.Length == 0)
                {
                    int ProcOK = 0;
                    int ProcErr = 0;
                    for (int i = 0; i < oProcRun.Count; i++)
                    {
                        if (!String.IsNullOrWhiteSpace(oProcRun[i].ErrorMsg))
                            ProcErr += 1;
                        else ProcOK += 1;
                    }
                    if (ProcErr > 0)
                    {
                        if (ProcOK > 0)
                            RetVal = (ProcOK == 1 ? "1 PROCESO SE EJECUTO CORRECTAMENTE" : ProcOK.ToString() + " PROCESOS SE EJECUTARON CORRECTAMENTE") + Environment.NewLine;
                        RetVal = RetVal + (ProcErr == 1 ? ProcOK == 0 ? oProcRun[0].ErrorMsg :
                            "1 PROCESO SE EJECUTO CON ERRORES" : ProcErr.ToString() + " PROCESOS SE EJECUTARON CON ERRORES");
                        Result = ProcOK == 0 & ProcErr == 1 ? "EL PROCESO SE EJECUTO CON ERRORES" : "ALGUNOS PROCESOS SE EJECUTARON  CON ERRORES";
                    }
                }
                Dispatcher.Invoke(() =>
                {
                    if (oProcRun.Count <= 1)
                        pgbEnd();
                    else
                    {
                        if (pgp != null) pgp.End();
                    }
                });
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
                CustomControls.ccLblTextBlox lbl = (CustomControls.ccLblTextBlox)chw.FindName("LblProcRun");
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
            if (pgp != null) pgp.End();
            if (pgb != null) pgb.End();
        }
        #endregion

        #region ProgressPar
        public void pgpBegin(double Value)
        {
            Dispatcher.Invoke(() =>
            {
                bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    pgp = (CustomControls.ccProgressBar)chw.FindName("pgbProcPar");
                    if (pgp != null) pgp.Begin(Value);
                }
            });
        }

        public void pgpUpdate(double Value)
        {
            Dispatcher.Invoke(() =>
            {
                pgp.Update(Value);
            });
        }
        public void pgpEnd()
        {
            if (pgp != null) pgp.End();
        }
        #endregion
    }
}
