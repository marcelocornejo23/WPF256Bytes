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
    public class ccCboUsers : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brUsers oBrl = new BrlWPF.brUsers();
            try
            {
                List<EdlWPF.enUser> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                //oEntities.OrderByDescending(x => x.Active).OrderBy(x => x.UserName);
                var SortedList = oEntities.Where(x => x.Active).OrderBy(x => x.UserName);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    foreach (EdlWPF.enUser oEntity in SortedList)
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

    public class ccCboUsersLevel : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brUsers oBrl = new BrlWPF.brUsers();
            try
            {
                int UserLevelID = 0;
                ucParent = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                if (ucParent != null) UserLevelID = ucParent.UserLevelID;
                List<EdlWPF.enUser> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.Where(x => x.Active).OrderBy(x => x.UserName);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    int selindex = -1;
                    int index = -1;
                    foreach (EdlWPF.enUser oEntity in SortedList)
                    {
                        if (UserLevelID == 1 || oEntity.UserName.ToString() == Wpf256.bcApplication._UserLog)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.UserID,
                                Name = oEntity.UserName.ToString(),
                                Active = oEntity.Active,
                            });
                            index++;
                        }
                        if (oEntity.UserName.ToString() == Wpf256.bcApplication._UserLog)
                            selindex = index;
                    }
                    val.SelectedIndex = selindex;
                    val.IsEnabled = index > 0 ? true : false;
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

    public class dgCboUsers : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brUsers oBrl = new BrlWPF.brUsers();
            try
            {
                List<EdlWPF.enUser> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.UserName).ToList();
                foreach (EdlWPF.enUser oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.UserID,
                        Name = oEntity.UserName.ToString(),
                        Active = oEntity.Active,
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
    }
}
