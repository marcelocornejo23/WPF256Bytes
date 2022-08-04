using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace AppDRO
{
    public class ccCboCarriersDest : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.enCarrierDest> oEntities;
        public EdlDRO.enCarrierDest oEntity = new EdlDRO.enCarrierDest();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarriersDest));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity = new EdlDRO.enCarrierDest();
            foreach (var item in oEntities.Where(x => x.CarrierID == EntityID))
            {
                oEntity = item;
                break;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int AgentID, int CityID, int CarrierID, bool NotDispatch, bool UpdList, bool SelItem)
        {
            BrlDRO.brCarriersDest oBrl = new BrlDRO.brCarriersDest();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(AgentID, CityID, CarrierID, NotDispatch, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enCarrierDest oEntity in oEntities.OrderByDescending(x => x.NotDispatch).ThenBy(x => x.OrdNum).ThenBy(x => x.CarrierName))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
                            Name = oEntity.CarrierName.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem || CarrierID != 0)
                        {
                            if (CarrierID != 0)
                            {
                                int index = val.FirstItem;
                                foreach (Edl256.edComboBox item in val._oItems)
                                {
                                    if (item.IdInt == CarrierID)
                                    {
                                        val.SelectedIndex = index;
                                        break;
                                    }
                                    index++;
                                }
                            }
                            else
                            {
                                if (val._oItems.Count > 0)
                                    val.SelectedIndex = CityID != 0 ? val.FirstItem : -1;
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
            UpdList(0, 0, 0, false, false, false);
        }
        #endregion
    }
}
