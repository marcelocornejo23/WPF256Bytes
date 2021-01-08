using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Wpf256
{
    public class ucDocDet : UserControl
    {
        public Edl256.cmBaseINPC oEntity;
        public Brl256.brDocEnt oBiz;

        #region Save
        public void Save()
        {
            try
            {
                oBiz.UpdData(oEntity, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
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
    }
}
