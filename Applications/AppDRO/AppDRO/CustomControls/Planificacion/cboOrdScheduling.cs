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
    public class ccCboOrdScheduling : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enOrdScheduling oEntity = new EdlDRO.enOrdScheduling();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboOrdScheduling));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity.ScheduleID = EntityID;
            int Index = val.SelectedIndex - val.FirstItem;
            if (Index > -1)
            {
                oEntity.Name = EntityID == 0 ? "" : val._oItems[Index].Name.ToString();
                oEntity.DMon = EntityID == 0 ? false : val._oItems[Index].ValLog0;
                oEntity.DTue = EntityID == 0 ? false : val._oItems[Index].ValLog1;
                oEntity.DWed = EntityID == 0 ? false : val._oItems[Index].ValLog2;
                oEntity.DThu = EntityID == 0 ? false : val._oItems[Index].ValLog3;
                oEntity.DFri = EntityID == 0 ? false : val._oItems[Index].ValLog4;
                oEntity.DSat = EntityID == 0 ? false : val._oItems[Index].ValLog5;
                oEntity.CDay = EntityID == 0 ? false : val._oItems[Index].ValLog6;
                oEntity.CFri = EntityID == 0 ? false : val._oItems[Index].ValLog7;
                oEntity.CSat = EntityID == 0 ? false : val._oItems[Index].ValLog8;
                oEntity.HourIni = EntityID == 0 ? "" : val._oItems[Index].ValStr0.ToString();
                oEntity.HourEnd = EntityID == 0 ? "" : val._oItems[Index].ValStr1.ToString();
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brOrdScheduling oBrl = new BrlDRO.brOrdScheduling();
            try
            {
                List<EdlDRO.enOrdScheduling> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enOrdScheduling oEntity in oEntities.OrderBy(x => x.ScheduleID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ScheduleID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValLog0 = oEntity.DMon,
                            ValLog1 = oEntity.DThu,
                            ValLog2 = oEntity.DWed,
                            ValLog3 = oEntity.DThu,
                            ValLog4 = oEntity.DFri,
                            ValLog5 = oEntity.DSat,
                            ValLog6 = oEntity.CDay,
                            ValLog7 = oEntity.CFri,
                            ValLog8 = oEntity.CSat,
                            ValStr0 = oEntity.HourIni,
                            ValStr1 = oEntity.HourEnd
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
