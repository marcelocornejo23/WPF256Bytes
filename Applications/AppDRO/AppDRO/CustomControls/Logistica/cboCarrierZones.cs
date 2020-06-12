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
    public class ccCboCarrierZones : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.enCarrierZone> oEntities;

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarrierZones));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                oEntities = oBrl.GetCarrierZones(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enCarrierZone oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierZoneID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (val._oItems.Count == 1)
                            val.SelectedIndex = EntityID != 0 ? val.FirstItem : -1;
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

        #region SetIndex
        public void SetIndex(int EntityID)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            if (val != null)
            {
                val.UpdList();
                int index = -1;
                int counter = -1;
                foreach (Edl256.edComboBox item in val.Items)
                {
                    counter++;
                    if (item.IdInt == EntityID & !String.IsNullOrEmpty(item.Name))
                    {
                        index = counter;
                        break;
                    }
                }
                val.SelectedIndex = index;
            }
        }
        #endregion
    }

    public class ccCboZoneSearchType : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, IdStr = "01", Name = "COBERTURA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, IdStr = "02", Name = "PROVINCIAS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, IdStr = "03", Name = "LOCALIDADES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, IdStr = "04", Name = "AGENTES" });
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
