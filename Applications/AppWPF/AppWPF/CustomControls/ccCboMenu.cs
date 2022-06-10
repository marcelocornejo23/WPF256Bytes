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
    public class ccCboMenu : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0);
        }
        #endregion

        #region UpdList
        public new void UpdList(int PadID)
        {
            BrlWPF.brMenu oBrl = new BrlWPF.brMenu();
            try
            {
                List<EdlWPF.enMenu> oEntities = oBrl.GetList(PadID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlWPF.enMenu oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.MenuID,
                            Name = oEntity.Name.ToString().ToUpper(),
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
