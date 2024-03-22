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
    public class ccCboReplCostUpdTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboReplCostUpdTypes));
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

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brReplCostUpdTypes oBrl = new BrlDRO.brReplCostUpdTypes();
            try
            {
                List<EdlDRO.enReplCostUpdType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enReplCostUpdType oEntity in oEntities.OrderBy(x => x.ReplCostUpdID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ReplCostUpdID,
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
    public class dgCboReplCostUpdTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brReplCostUpdTypes oBrl = new BrlDRO.brReplCostUpdTypes();
            try
            {
                List<EdlDRO.enReplCostUpdType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.enReplCostUpdType oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ReplCostUpdID,
                        Name = oEntity.Name.ToString(),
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
