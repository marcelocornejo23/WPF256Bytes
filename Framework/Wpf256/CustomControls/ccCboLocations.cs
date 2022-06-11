using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Wpf256.CustomControls
{
    public class ccCboLocations : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            Brl256.brLocations oBrl = new Brl256.brLocations();
            try
            {
                List<Edl256.edLocation> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    foreach (Edl256.edLocation oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.LocationID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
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
}
