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
using Wpf256.CustomControls;

namespace AppERP
{
    public class ccCboPSubAccounts : Wpf256.CustomControls.ccLblComboMul
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        List<EdlERP.Acreedores.cmSubAccount> oEntities;

        #region UpdList
        public void UpdList(int EntityID, bool UpdList, bool SelItem)
        {
            BrlERP.Acreedores.brSubAccounts oBrl = new BrlERP.Acreedores.brSubAccounts();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.Acreedores.cmSubAccount oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenBy(x => x.OrdNum).ThenBy(x => x.SuppPayName))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.SuppPayID,
                            Name = oEntity.SuppPayName.ToString(),
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.SuppPayID, 5),
                            ValStr1 = oEntity.SuppPayName,
                            ValStr2 = oEntity.ProvCode,
                            ValStr3 = oEntity.CityName,
                            ValLog1 = oEntity.IsDefault
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem)
                        {
                            if (val._oItems.Where(x => (bool)x.Active).ToList().Count == 1)
                                val.SelectedIndex = EntityID != 0 ? val.FirstItem : -1;
                            else
                            {
                                if (val._oItems.Count > 1)
                                {
                                    if (val._oItems[0].ValLog1)
                                        val.SelectedIndex = val.FirstItem;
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
            UpdList(0, false, false);
        }
        #endregion
    }
}
