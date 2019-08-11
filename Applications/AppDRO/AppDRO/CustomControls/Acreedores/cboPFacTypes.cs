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

namespace AppDRO
{
    public class ccCboPFacTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.Acreedores.brFacTypes oBrl = new BrlDRO.Acreedores.brFacTypes();
            try
            {
                List<EdlDRO.Acreedores.enFacType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.Acreedores.enFacType oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.FacTypeID,
                            Name = oEntity.Name.ToString(),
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

    public class ccCboPFacTypeSupp : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.Acreedores.enFacTypeSupp> oEntities;
        public EdlDRO.Acreedores.enFacTypeSupp oEntity = new EdlDRO.Acreedores.enFacTypeSupp();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPFacTypeSupp));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            if (EntityID == 0)
                oEntity = new EdlDRO.Acreedores.enFacTypeSupp();
            else
                oEntity = oEntities.Where(x => x.FacTypeID == EntityID).Single();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList, bool SelItem)
        {
            BrlDRO.Acreedores.brFacTypeSupp oBrl = new BrlDRO.Acreedores.brFacTypeSupp();
            try
            {
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.Acreedores.enFacTypeSupp oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.FacTypeID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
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
                            if (val._oItems.Count == 1)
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
