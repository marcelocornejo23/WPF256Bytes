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

namespace AppERP
{
    public class ccCboPaymentMethods : Wpf256.CustomControls.ccLblComboBox
    {
        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlERP.brPaymentMethods oBrl = new BrlERP.brPaymentMethods();
            try
            {
                List<EdlERP.enPaymentMethod> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enPaymentMethod oEntity in oEntities.OrderBy(x => x.PayMethID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.PayMethID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (EntityID != 0)
                        {
                            val.SelectedIndex = -1;
                            for (int i = 0; i < oEntities.Count; i++)
                            {
                                if (oEntities[i].PayMethID == EntityID)
                                {
                                    val.SelectedIndex = i;
                                }
                            }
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

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0, false);
        }
        #endregion
    }
}
