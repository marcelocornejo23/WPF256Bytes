using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AppDRO
{
    public class ccCboErrorTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            RunProcess.RunWorkerAsync();
        }
        #endregion

        public System.ComponentModel.BackgroundWorker RunProcess = new System.ComponentModel.BackgroundWorker();
        public ccCboErrorTypes()
        {
            RunProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(RunProcess_DoWork);
            RunProcess.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(RunProcess_RunWorkerCompleted);
        }

        #region RunProcess_RunWorkerCompleted
        private void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e) { }
        #endregion

        #region RunProcess_DoWork
        private void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            BrlDRO.brErrorTypes oBrl = new BrlDRO.brErrorTypes();
            try
            {
                List<EdlDRO.enErrorType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enErrorType oEntity in oEntities.OrderBy(x => x.ErrorID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ErrorID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion
    }
}
