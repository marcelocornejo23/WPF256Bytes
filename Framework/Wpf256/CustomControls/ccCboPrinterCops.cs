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
        public void UpdList(string MaxCopies, string DefCopies = null, string DifCopies = null, string PosCopies = null)
        {
            int maxCopies = BaseHelper.ConvertToInt32(MaxCopies);
            int defCopies = BaseHelper.ConvertToInt32(DefCopies);
            int difCopies = BaseHelper.ConvertToInt32(DifCopies);
            int posCopies = BaseHelper.ConvertToInt32(PosCopies);
            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    val._oItems.Add(new Edl256.edComboBox() { Name = "ORIGINAL" });
                    Index = maxCopies == 0 ? -1 : 0;
                    if (maxCopies >= 2)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "DUPLICADO" });
                    if (maxCopies >= 3)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "TRIPLICADO" });
                    if (maxCopies >= 4)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "CUADRUPLICADO" });
                    if (maxCopies >= 5)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "QUITUPLICADO" });
                    if (maxCopies >= 6)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "SEXTUPLICADO" });
                    if (maxCopies >= 7)
                        val._oItems.Add(new Edl256.edComboBox() { Name = "SETUPLICADO" });
                    if (maxCopies >= 2)
                    {
                        string copias = maxCopies.ToString();
                        if (difCopies > 0 || posCopies > 0)
                        {
                            copias = "";
                            for (int i = 1; i <= maxCopies; i++)
                            {
                                if (i != difCopies & i != posCopies)
                                {
                                    copias += i.ToString();
                                }
                            }
                        }
                        val._oItems.Add(new Edl256.edComboBox() { Name = "COPIAS (" + copias + ")" });
                        Index = defCopies == 0 ? val._oItems.Count - 1 : (defCopies > 0 ? defCopies - 1 : defCopies);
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

