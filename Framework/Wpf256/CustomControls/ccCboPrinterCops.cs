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
        public int Index = -1;

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(cboParameter);
        }
        #endregion

        #region UpdList
        public void UpdList(string cboParameter)
        {
            int Copies = BaseHelper.ConvertToInt32(cboParameter);
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    val._oItems.Add(new Edl256.edComboBox() { Name = "ORIGINAL" });
                    Index = Copies == 0 ? -1 : 0;
                    if (Copies >= 2)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "DUPLICADO" });
                    if (Copies >= 3)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "TRIPLICADO" });
                    if (Copies >= 4)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "CUADRUPLICADO" });
                    if (Copies >= 2)
                    {
                        val._oItems.Add(new Edl256.edComboBox() { Name = Copies.ToString() + " COPIAS" });
                        Index = val._oItems.Count - 1;
                    }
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
