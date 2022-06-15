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
        public EdlDRO.enCarrierZone oEntity = new EdlDRO.enCarrierZone();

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
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity.CarrierID = EntityID;
            int Index = val.SelectedIndex - val.FirstItem;
            if (Index > -1)
            {
                oEntity.Name = EntityID == 0 ? "" : val._oItems[Index].Name.ToString();
                oEntity.DeliveryHour = EntityID == 0 ? 0 : val._oItems[Index].ValInt0;
                oEntity.DMon = EntityID == 0 ? false : val._oItems[Index].ValLog0;
                oEntity.DTue = EntityID == 0 ? false : val._oItems[Index].ValLog1;
                oEntity.DWed = EntityID == 0 ? false : val._oItems[Index].ValLog2;
                oEntity.DThu = EntityID == 0 ? false : val._oItems[Index].ValLog3;
                oEntity.DFri = EntityID == 0 ? false : val._oItems[Index].ValLog4;
                oEntity.DSat = EntityID == 0 ? false : val._oItems[Index].ValLog5;
                oEntity.CDay = EntityID == 0 ? false : val._oItems[Index].ValLog6;
                oEntity.CFri = EntityID == 0 ? false : val._oItems[Index].ValLog7;
                oEntity.CSat = EntityID == 0 ? false : val._oItems[Index].ValLog8;
                oEntity.DeliveryPayment = EntityID == 0 ? false : val._oItems[Index].ValStr0.ToString() == "X" ? true : false;
                oEntity.LargeVolumes = EntityID == 0 ? false : val._oItems[Index].ValStr1.ToString() == "X" ? true : false;
                oEntity.HighValue = EntityID == 0 ? false : val._oItems[Index].ValStr2.ToString() == "X" ? true : false;
                oEntity.Fragile = EntityID == 0 ? false : val._oItems[Index].ValStr3.ToString() == "X" ? true : false;
                oEntity.DevOrders = EntityID == 0 ? false : val._oItems[Index].ValStr4.ToString() == "X" ? true : false;
                oEntity.Documents = EntityID == 0 ? false : val._oItems[Index].ValStr5.ToString() == "X" ? true : false;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrierZone> oEntities = oBrl.GetCarrierZones(EntityID, Wpf256.bcApplication._UserLog);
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
                            ValInt0 = oEntity.DeliveryHour,
                            ValLog0 = oEntity.DMon,
                            ValLog1 = oEntity.DThu,
                            ValLog2 = oEntity.DWed,
                            ValLog3 = oEntity.DThu,
                            ValLog4 = oEntity.DFri,
                            ValLog5 = oEntity.DSat,
                            ValLog6 = oEntity.CDay,
                            ValLog7 = oEntity.CFri,
                            ValLog8 = oEntity.CSat,
                            ValStr0 = oEntity.DeliveryPayment ? "X" : "",
                            ValStr1 = oEntity.LargeVolumes ? "X" : "",
                            ValStr2 = oEntity.HighValue ? "X" : "",
                            ValStr3 = oEntity.Fragile ? "X" : "",
                            ValStr4 = oEntity.DevOrders ? "X" : "",
                            ValStr5 = oEntity.Documents ? "X" : ""
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (val._oItems.Where(x => (bool)x.Active).ToList().Count == 1)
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

    public class ccCboDCarrierZones : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarrierZones oBrl = new BrlDRO.brCarrierZones();
            try
            {
                List<EdlDRO.enCarrierZones> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrierZones oEntity in oEntities.OrderBy(x => x.CarrierName).ThenBy(x=>x.CarrierZoneName))
                    {
                        if (oEntity.DCarrierZoneID == 0 & oEntity.Active)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.CarrierZoneID,
                                Name = oEntity.CarrierName.ToString(),
                                Active = oEntity.Active,
                                ValStr0=oEntity.CarrierName,
                                ValStr1=oEntity.CarrierZoneName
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
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, IdStr = "01", Name = "LOCALIDADES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, IdStr = "02", Name = "AGENTES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, IdStr = "03", Name = "PROVINCIAS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, IdStr = "04", Name = "COBERTURA" });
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
