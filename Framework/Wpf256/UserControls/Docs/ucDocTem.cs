using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Wpf256
{
    public class ucDocTem : UserControl
    {
        public Edl256.cmDocs oEntity;
        public Brl256.brDocDoc oBiz;

        public ucDocTem()
        {
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    Edl256.cmDocs objDoc = (Edl256.cmDocs)ucp.DataContext;
                    if (objDoc != null)
                    {
                        SetTemplate(objDoc, ucp);
                        cnPopup cnp = Wpf256.ControlsHelper.FindParentcnPopup(this);
                        if (cnp != null)
                        {
                            cnp.DataContext = DataContext;
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region Save
        public void Save()
        {
            try
            {
                if (oEntity.DocID == 0)
                {
                    string RetVal = "";
                    RetVal = oBiz.AddData(oEntity, Wpf256.bcApplication._UserLog);
                    oEntity.DocID = Edl256.Helper.ConvertToInt32(RetVal);
                }
                else
                {
                    oBiz.UpdData(oEntity, Wpf256.bcApplication._UserLog);
                }
                UpdTemplate(oEntity);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidEdit
        public string ValidEdit()
        {
            return ValidEditTemplate();
        }
        #endregion

        #region ValidSave
        public bool ValidSave()
        {
            string MsgError = "";
            string MsgEmpty = "";
            foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
            {
                string nombre = ctrl.Name;
                if (ctrl is Wpf256.CustomControls.ccLblBase)
                {
                    if (ctrl.valValidationError.Length != 0)
                    {
                        MsgError = MsgError + ctrl.Key + " " + ctrl.valValidationError + Environment.NewLine;
                        MsgEmpty = MsgEmpty + ctrl.Key.Replace(":", ", ");
                    }
                    if (ctrl.cntIsRequired)
                    {
                        if (Edl256.InpcHelper.ValidEmptyProperty(oEntity, ctrl.Name.ToString()))
                        {
                            MsgEmpty = MsgEmpty + ctrl.Key.Replace(":", ", ");
                        }
                    }
                }
            }
            if (MsgError.Length != 0)
                Wpf256.CustomControls.TaskDialog.Show("DEBEN COMPLETARSE LOS SIGUIENTES DATOS", MsgEmpty, MsgError, CustomControls.TaskDialogIcon.Warning, CustomControls.TaskDialogIcon.Error);
            else
            {
                if (MsgEmpty.Length != 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("DEBEN COMPLETARSE LOS SIGUIENTES DATOS", MsgEmpty);
                }
            }
            return string.IsNullOrEmpty(MsgEmpty + MsgError);
        }
        #endregion

        public virtual string ValidEditTemplate() { return ""; }
        public virtual void SetTemplate(Edl256.cmDocs objDoc, Wpf256.ucPopup ucp) { }
        public virtual void UpdTemplate(Edl256.cmDocs oEntity) { }
    }
}
