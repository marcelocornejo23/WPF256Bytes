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
    public class ccCboColdTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "NATURAL", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "FRIO", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "MIXTO", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
