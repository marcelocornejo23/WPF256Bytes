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
    public class ccCboEvents : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brEvents oBrl = new BrlDRO.brEvents();
            try
            {
                List<EdlDRO.enEvent> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enEvent oEntity in oEntities.OrderBy(x => x.EventID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.EventID,
                            Name = oEntity.EventTypeName.ToString(),
                            ValStr0 = oEntity.EventID.ToString(),
                            ValStr1 = oEntity.EventTypeName.ToString(),
                            ValStr2 = oEntity.ATypeSName.ToString(),
                            ValStr3 = oEntity.ATypeTName.ToString(),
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

    public class ccCboEventsDoc : Wpf256.CustomControls.ccLblComboMul
    {
        public int EventTypeID = 0;
        List<EdlDRO.enEvent> oEntities;
        public EdlDRO.enEvent oEntity = new EdlDRO.enEvent();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboEventsDoc));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity = new EdlDRO.enEvent();
            foreach (var item in oEntities.Where(x => x.EventID == EntityID))
            {
                oEntity = item;
                break;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EventTypeID, int ATypeID, bool UpdList)
        {
            BrlDRO.brEventsDoc oBrl = new BrlDRO.brEventsDoc();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(EventTypeID,ATypeID);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enEvent oEntity in oEntities.OrderBy(x => x.EventID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.EventID,
                            Name = oEntity.EventTypeName.ToString(),
                            ValStr0 = oEntity.EventID.ToString(),
                            ValStr1 = oEntity.EventTypeName.ToString(),
                            ValStr2 = oEntity.ATypeSName.ToString(),
                            ValStr3 = oEntity.ATypeTName.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (val._oItems.Count == 1)
                            val.SelectedIndex = ATypeID != 0 ? val.FirstItem : -1;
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
            UpdList(EventTypeID, 0, false);
        }
        #endregion
    }
}
