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
    public class ccCboIngs : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdStr = "IC";
                    oEntity1.Name = " INGRESO";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdStr = "IN";
                    oEntity2.Name = " INVENTARIO";
                    val._oItems.Add(oEntity2);
                    val.SelectedValuePath = "IdStr";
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
