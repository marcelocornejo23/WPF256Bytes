using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace AppERP
{
    public class ccCboActive : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "ACTIVOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "INACTIVOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "TODOS", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboEnabled : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "HABILITADOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "DESHABILITADOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "TODOS", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboInclude : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "  SI", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "  NO", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
