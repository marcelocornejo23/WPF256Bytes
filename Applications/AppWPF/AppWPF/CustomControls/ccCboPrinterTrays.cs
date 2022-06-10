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

namespace AppWPF
{
    #region dgCboPrinterTray
    public class dgCboPrinterTrays : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            string PrintFormName = "";
            dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
            Edl256.FullObservableCollection<EdlWPF.dgPrinterForms> oCollection = (Edl256.FullObservableCollection<EdlWPF.dgPrinterForms>)dgParent.ItemsSource;
            if(oCollection!=null)
            {
                if (oCollection.Count != 0)
                    PrintFormName = oCollection[dgParent.SelectedIndex].PrintFormName;
            }

            Brl256.brPrinterTrays oBrl = new Brl256.brPrinterTrays();
            try
            {
                List<Edl256.edPrinterTray> oEntities = oBrl.GetList(PrintFormName,"",0,"");
                var SortedList = oEntities.OrderByDescending(x => x.IsDefault).ThenBy(x => x.Location).ToList();
                foreach (Edl256.edPrinterTray oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PrintTrayID,
                        Name = oEntity.PrinterName.ToString(),
                        ValStr0 = oEntity.PrinterName.ToString(),
                        ValStr1 = oEntity.Location.ToString(),
                    });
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

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlWPF.dgPrinterForms obj = (EdlWPF.dgPrinterForms)dgParent.Items[dgParent.SelectedIndex];
            obj.PrintTrayID = Wpf256.BaseHelper.ConvertToInt32(oEntity.IdInt.ToString());
            obj.PrinterName = oEntity.ValStr0;
            obj.Location = oEntity.ValStr1;
        }
        #endregion
    }
    #endregion
}
