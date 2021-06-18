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
using Wpf256.CustomControls;

namespace AppDRO
{
    public class ccCboProcLabels : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdInt = 1;
                    oEntity1.Name = " IMPRESION";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdInt = 2;
                    oEntity2.Name = " REIMPRESION";
                    val._oItems.Add(oEntity2);
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
