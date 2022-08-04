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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;

namespace Wpf256
{
    public class cnRegs : cnChildForm
    {
        public CustomControls.ccProgressBar pgb;
        public System.ComponentModel.BackgroundWorker RunProcess = new System.ComponentModel.BackgroundWorker();
        public bool ShowPass = false;
        public string RetValHeader = "";
        public string RetVal = "";
        public string ErrMsg = "";
        public bool OkMsg = false;
        public bool ShowErr = false;
        public bool ShowErrPassword = false;
        public bool InitAfterProcess = true;
        public bool EnabledErrProcess = true;
        public Edl256.cmBaseINPC _oDefContext;
        public virtual void GetEntity(Edl256.cmBaseINPC oEntity) { }
        public cnRegs()
        {
            Loaded += OnLoaded;
            RunProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(RunProcess_DoWork);
            RunProcess.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(RunProcess_RunWorkerCompleted);
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FormAction = Forms.Action.Insert;
            DockPanel dpParent = Wpf256.ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                Wpf256.bcChildWindow ucParent = Wpf256.ControlsHelper.FindParent<Wpf256.bcChildWindow>(dpParent);
                if (ucParent != null)
                {
                    ucParent.DataContext = _oEntContext;
                }
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(dpParent))
                {
                    string ctrlname = ctrl.Name.ToLower();
                    string tooltip = "";
                    if (ctrl.cntIsRequired)
                    {
                        ctrl.SetLblForeground(Brushes.Red);
                        tooltip = "Este Campo es Obligatorio";
                    }
                    if (!String.IsNullOrEmpty(ctrl.cntTipNote))
                    {
                        if (tooltip.Length > 0)
                            tooltip = tooltip + Environment.NewLine;
                        tooltip = tooltip + ctrl.cntTipNote;
                    }
                    ctrl.ToolTip = string.IsNullOrEmpty(tooltip) ? null : tooltip; ctrl.ToolTip = tooltip;
                }
            }
        }
        #endregion

        #region Begin
        public void Begin()
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                ucRegs ucr = (ucRegs)chw;
                ucr.dkpContainer.IsEnabled = false;
                ucr.btnEnabled(true, true);
            }
        }
        #endregion

        #region Init
        public virtual void Init() { }
        public virtual void ReInit() { }
        #endregion

        #region Process
        public virtual string Process() { return ""; }
        #endregion

        #region RunProcess_DoWork
        public void Execute()
        {
            RunProcess.RunWorkerAsync();
        }
        public void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            ShowErr = false;
            ErrMsg = "";
            RetVal = "";
            try
            {
                RetVal = Process();
            }
            catch (Exception exCmd)
            {
                Dispatcher.Invoke(() =>
                {
                    if (exCmd.Message.Contains("The calling thread must be STA, because many UI components require this"))
                    {

                    }
                    else
                    {
                        CustomControls.TaskDialog.ShowException("PROCESO FINALIZADO CON ERRORES", exCmd);
                    }
                    ShowErr = true;
                    pgbEnd();
                });
                ErrMsg = exCmd.Message;
            }
        }
        #endregion

        #region RunProcess_RunWorkerCompleted
        public void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                ucRegs ucr = (ucRegs)chw;
                if (ErrMsg == "")
                {
                    pgbEnd();
                    if (!String.IsNullOrEmpty(RetValHeader))
                    {
                        if (ShowPass)
                            CustomControls.TaskDialog.ShowPassword(this, RetValHeader, RetVal);
                        else
                            CustomControls.TaskDialog.ShowWarning(RetValHeader, RetVal);
                    }
                    else
                    {
                        if (OkMsg)
                            CustomControls.TaskDialog.Show("PROCESO FINALIZADO SATISFACTORIAMENTE");
                    }
                    PrintDoc();
                    if (InitAfterProcess)
                    {
                        EndProcess();
                        ucr.Init();
                        Init();
                    }
                    else
                    {
                        ReInit();
                    }
                }
                else
                {
                    if (!ShowErr)
                    {
                        pgbEnd();
                        if (ShowErrPassword)
                        {
                            CustomControls.TaskDialog.ShowPassword(this, "PROCESO FINALIZADO CON ERRORES", ErrMsg);
                        }
                        else
                        {
                            CustomControls.TaskDialog.ShowWarning("PROCESO FINALIZADO CON ERRORES", ErrMsg);
                        }
                    }
                    ucr.btnEnabled(true, EnabledErrProcess, ErrMsg);
                }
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
            Dispatcher.Invoke(() =>
            {
                pgb.End();
            });
        }

        public double pgbGetWidth()
        {
            double RetVal = 0;
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                pgb = (CustomControls.ccProgressBar)chw.FindName("pgbProcess");
                if (pgb != null) RetVal = pgb.Width;
            }
            return RetVal;
        }
        public void pgbSetWidth(double Width)
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                pgb = (CustomControls.ccProgressBar)chw.FindName("pgbProcess");
                if (pgb != null) pgb.Width = Width;
            }
        }
        #endregion

        #region ValidBeginProcess
        public string ValidRequired()
        {
            string MsgEmpty = "";
            DockPanel dpParent = Wpf256.ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                foreach (Wpf256.CustomControls.ceDataGrid ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ceDataGrid>(dpParent))
                {
                    string ctrlname = ctrl.Name;
                    if (!ctrl.IsReadOnly & ctrl.cntIsRequired & ctrl.cntMsgRequired != "")
                    {
                        bool IsEmpty = true;
                        List<Edl256.dgRow> obj = ctrl.ItemsSource.Cast<Edl256.dgRow>().ToList();
                        for (int i = 0; i < obj.Count; i++)
                        {
                            if (obj[i].UniqueID.Replace("0", "").Replace("*", "") != "")
                            {
                                IsEmpty = false;
                                break;
                            }
                        }
                        if (IsEmpty)
                        {
                            MsgEmpty = MsgEmpty + ctrl.cntMsgRequired + ", ";
                        }
                    }
                }
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(dpParent))
                {
                    if (ctrl.cntIsRequired)
                    {
                        if (Edl256.InpcHelper.ValidEmptyProperty(_oEntContext, ctrl.Name.ToString()))
                        {
                            MsgEmpty = MsgEmpty + ctrl.Key.Replace(":", ", ");
                        }
                    }
                }
            }
            MsgEmpty = MsgEmpty == "" ? "" : MsgEmpty.Substring(0, MsgEmpty.Length - 2).ToUpper();
            return MsgEmpty;
        }
        public virtual string ValidBeginProcess() { return ""; }
        #endregion

        #region PrintDoc
        public virtual void PrintDoc() { }
        #endregion

        #region EndProcess
        public virtual void EndProcess() { }
        #endregion

        #region Cancel
        public virtual void Cancel() { }
        #endregion

        #region PrintReport
        public CrystalDecisions.CrystalReports.Engine.ReportClass oCR;
        public void PrintReport(ReportClass rc, DataTable dt, string PrnTrayName, int PrnCopies)
        {
            try
            {
                if (dt.Rows.Count != 0)
                {
                    Wpf256.ReportHelper.Build(rc, true, dt, "", "");
                    rc.PrintOptions.NoPrinter = false;
                    rc.PrintOptions.PrinterName = PrnTrayName;
                    rc.PrintToPrinter(PrnCopies, false, 0, 0);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException(exCmd);
            }
        }

        public void PrintReport(ReportClass rc, DataSet ds, string PrnTrayName, int PrnCopies)
        {
            try
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    Wpf256.ReportHelper.Build(rc, true, ds, "", "");
                    rc.PrintOptions.NoPrinter = false;
                    rc.PrintOptions.PrinterName = PrnTrayName;
                    rc.PrintToPrinter(PrnCopies, false, 0, 0);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException(exCmd);
            }
        }

        public void PrintReport(ReportClass rc, DataSet dsSource, string dsSort,
            bool GroupCopy, string PrnTrayName)
        {
            try
            {
                DataTable oDT = dsSource.Tables[0];
                if (oDT.Rows.Count != 0)
                {
                    DataSet dsDat = new DataSet();
                    DataSet dsCop = new DataSet();
                    dsCop.Tables.Add(oDT.Copy());
                    dsDat.Merge(dsCop);
                    for (int r = 0; r < dsSource.Tables[0].Rows.Count; r++)
                    {
                        int DocID = Convert.ToInt32(dsSource.Tables[0].Rows[r]["DocID"].ToString());
                        string copies = dsSource.Tables[0].Rows[r]["Copies"].ToString();
                        string Copies = Edl256.Helper.GetDocCopiesString(copies);
                        int MaxCopies = 7;
                        bool FirstRow = true;
                        for (int i = 1; i <= MaxCopies; i++)
                        {
                            if (Copies.Contains(i.ToString()))
                            {
                                for (int t = 0; t < dsDat.Tables[0].Rows.Count; t++)
                                {
                                    if (DocID == Convert.ToInt32(dsDat.Tables[0].Rows[t]["DocID"].ToString()))
                                    {
                                        if (FirstRow)
                                        {
                                            dsDat.Tables[0].Rows[t]["ComprobanteCopia"] = i;
                                            FirstRow = false;
                                        }
                                        else
                                        {
                                            dsDat.Tables[0].ImportRow(dsDat.Tables[0].Rows[t]);
                                            dsDat.Tables[0].Rows[dsDat.Tables[0].Rows.Count - 1]["ComprobanteCopia"] = i;
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    dsSort = GroupCopy ? "ComprobanteCopia ASC," + dsSort : dsSort + ",ComprobanteCopia ASC";
                    dsDat.Tables[0].DefaultView.Sort = dsSort;
                    DataSet dsRep = new DataSet();
                    dsRep.Tables.Add(dsDat.Tables[0].DefaultView.ToTable());
                    for (int i = 1; i < dsSource.Tables.Count; i++)
                    {
                        dsRep.Tables.Add(dsSource.Tables[i].Copy());
                    }
                    int PrnCopies = 1;
                    Wpf256.ReportHelper.Build(rc, true, dsRep, "", "");
                    rc.PrintOptions.NoPrinter = false;
                    rc.PrintOptions.PrinterName = PrnTrayName;
                    rc.PrintToPrinter(PrnCopies, false, 0, 0);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}