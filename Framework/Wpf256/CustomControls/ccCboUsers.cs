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

namespace Wpf256.CustomControls
{
    public class ccCboUsersLevel : ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            Brl256.brUsers oBrl = new Brl256.brUsers();
            try
            {
                int UserLevelID = 0;
                ucParent = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                if (ucParent != null) UserLevelID = ucParent.UserLevelID;
                List<Edl256.edUser> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.Where(x => x.Active).OrderBy(x => x.UserName);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    foreach (Edl256.edUser oEntity in SortedList)
                    {
                        if (UserLevelID == 1 || oEntity.UserName.ToString() == Wpf256.bcApplication._UserLog)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.UserID,
                                Name = oEntity.UserName.ToString(),
                                Active = oEntity.Active,
                            });
                        }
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
