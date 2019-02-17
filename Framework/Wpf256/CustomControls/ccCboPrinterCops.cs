using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf256.CustomControls
{
    #region ccCboPrinterCops
    public class ccCboPrinterCops : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    val._oItems.Add(new Edl256.edComboBox() { Name = "ORIGINAL" });
                    val._oItems.Add(new Edl256.edComboBox() { Name = "DUPLICADO" });
                    val._oItems.Add(new Edl256.edComboBox() { Name = "TRIPLICADO" });
                    val._oItems.Add(new Edl256.edComboBox() { Name = "CUADRUPLICADO" });
                    val._oItems.Add(new Edl256.edComboBox() { Name = "TODAS LAS COPIAS" });
                    val.SelectedValuePath = "Name";
                    val.DisplayMemberPath = "Name";
                    val.UpdList();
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
    #endregion
}
