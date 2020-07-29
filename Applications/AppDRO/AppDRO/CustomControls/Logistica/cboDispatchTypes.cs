using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace AppDRO
{
    public class ccCboDispatchTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "DESPACHO INDIRECTO", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "REPARTO PROPIO", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "DESPACHO DIRECTO", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, Name = "RETIRA EN DROGUERIA", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
