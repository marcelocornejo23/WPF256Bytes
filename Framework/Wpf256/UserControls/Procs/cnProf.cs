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
    public class cnProf : cnBaseProc
    {
        public List<Edl256.edProcFile> oFiles = new List<Edl256.edProcFile>();
        public List<Edl256.edProcess> oProcRun = new List<Edl256.edProcess>();
        public string FolderUnZip = "";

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
                if (oFiles.Count > 0)
                {
                    MoveFiles();
                    if (!String.IsNullOrWhiteSpace(FolderUnZip))
                        FilesHelper.FolderClear(FolderUnZip);
                }
                Dispatcher.Invoke(() =>
                {
                    if (oProcRun.Count == 1)
                        pgbEnd();
                    else
                    {
                        if (pgp != null)
                            pgp.End();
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
            try
            {
                if (pgp != null) pgp.End();
                if (pgb != null) pgb.End();
            }
            catch { }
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
        #endregion

        #region DtgUpdate
        public void dtgBegin(Edl256.edProcess oProc)
        {
            oProcRun.Add(oProc);
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                CustomControls.bcDataGrid dtg = (CustomControls.bcDataGrid)chw.FindName("dtgProcRun");
                if (dtg != null)
                {
                    dtg.ItemsSource = "";
                    dtg.ItemsSource = oProcRun;
                }
            }
        }
        public void dtgUpdate(Edl256.edProcess oProc)
        {
            Dispatcher.Invoke(() =>
            {
                oProcRun.Add(oProc);
                bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    CustomControls.bcDataGrid dtg = (CustomControls.bcDataGrid)chw.FindName("dtgProcRun");
                    if (dtg != null)
                    {
                        dtg.ItemsSource = "";
                        dtg.ItemsSource = oProcRun;
                    }
                }
            });
        }

        public void dtgUpdate(int Index)
        {
            Dispatcher.Invoke(() =>
            {
                bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    CustomControls.bcDataGrid dtg = (CustomControls.bcDataGrid)chw.FindName("dtgProcRun");
                    if (dtg != null)
                    {
                        dtg.ItemsSource = "";
                        dtg.ItemsSource = oProcRun;
                        dtg.SelectedIndex = Index;
                        dtg.ScrollIntoView(dtg.SelectedItem);
                    }
                }
                pgbUpdate(Index + 1);
            });
        }
        #endregion

        #region MoveFiles
        private void MoveFiles()
        {
            try
            {
                oFiles.ForEach(x => x.Success = true);
                // marca como exitoso al archivo si el mismo o todos sus archivos
                // descomprimidos fueron procesados satisfactoriamente
                for (int i = 0; i < oProcRun.Count; i++)
                {
                    for (int j = 0; j < oFiles.Count; j++)
                    {
                        if (oProcRun[i].SourceFile == oFiles[j].FileName)
                        {
                            if (oFiles[j].Success != false)
                                oFiles[j].Success = String.IsNullOrWhiteSpace(oProcRun[i].ErrorMsg) ? true : false;
                            break;
                        }
                    }
                }
                bool AttachFile = false;
                Dispatcher.Invoke(() =>
                {
                    // solo se adjuntan los archivos procesados exitosamente
                    bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        if (chw._oFileTypes.Count > 0)
                        {
                            AttachFile = true;
                            ucProf prf = (ucProf)chw;
                            for (int j = 0; j < oFiles.Count; j++)
                            {
                                if ((Boolean)oFiles[j].Success)
                                    prf._oFiles.Add(new Edl256.dgFile
                                    {
                                        FilePath = oFiles[j].FullPath,
                                        FileName = oFiles[j].FileName,
                                        DeleteAfterSave = true
                                    });
                            }
                            prf.UpdFilesAttachments(0);
                        }
                    }
                });
                // SI LOS ARCHIVOS SE GUARDAN EN LA BASE DE DATOS, NO SE MOVERAN
                // PORQUE SERAN ELIMINADOS LUEGOS DE ADJUSNTARSE
                if (!AttachFile)
                {
                    string errmsg = "";
                    int errfiles = 0;
                    // solo se mueven los archivos procesados exitosamente
                    for (int j = 0; j < oFiles.Count; j++)
                    {
                        try
                        {
                            if ((Boolean)oFiles[j].Success)
                                FilesHelper.MoveFile(oFiles[j].FullPath, oFiles[j].TargetFolder);
                        }
                        catch (Exception ex)
                        {
                            errmsg = errmsg + Environment.NewLine + ex.Message;
                            errfiles++;
                        }
                    }
                    if (errfiles > 0)
                    {
                        errmsg = errfiles == 1 ? "SE PRODUJO UN ERRORR AL INTENTAR MOVER UN ARCHIVO" :
                            ("SE PRODUJERON ERRORES AL INTENTAR MOVER " + errfiles.ToString().Trim() +
                            " ARCHIVOS") + errmsg;
                        throw new Exception(errmsg);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
