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
    public class ccCboIncomes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "SOLO DESPACHOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "INGRESOS Y DESPACHOS", });
                val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "SOLO INGRESOS", });
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboCarriers : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarriers));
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
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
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

    public class ccCboDispatchDCarriers : Wpf256.CustomControls.ccLblComboMul
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboDispatchDCarriers));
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
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderByDescending(x => x.OwnCarrier).ThenByDescending(x => x.PreDispatch).
                        ThenBy(x => x.DirDispatch).ThenBy(x => x.NotDispatch).ThenBy(x => x.Name).Where(x => x.DCarrierZoneID == 0 & x.Active))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name.ToString(),
                            Flag = oEntity.Flag.ToString(),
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

    public class ccCboDispatchCarriers : Wpf256.CustomControls.ccLblComboMul
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboDispatchCarriers));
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
                oEntity.DCarrierZoneID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[Index].ValStr1.ToString());
                oEntity.DCarrierName = EntityID == 0 ? "" : val._oItems[Index].ValStr2.ToString();
                oEntity.Address = EntityID == 0 ? "" : val._oItems[Index].ValStr3.ToString();
                oEntity.PostalCode = EntityID == 0 ? "" : val._oItems[Index].ValStr4.ToString();
                oEntity.CityID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[Index].ValStr5.ToString());
                oEntity.CityName = EntityID == 0 ? "" : val._oItems[Index].ValStr6.ToString();
                oEntity.ProvCode = EntityID == 0 ? "" : val._oItems[Index].ValStr7.ToString();
                //oEntity.OwnCarrier = EntityID == 0 ? false : val._oItems[Index].ValStr8.ToString() == "X" ? true : false;
                //oEntity.DirDispatch = EntityID == 0 ? false : val._oItems[Index].ValStr9.ToString() == "X" ? true : false;
                oEntity.OwnCarrier = EntityID == 0 ? false : val._oItems[Index].ValLog0;
                oEntity.DirDispatch = EntityID == 0 ? false : val._oItems[Index].ValLog1;
                oEntity.PickupRequest = EntityID == 0 ? false : val._oItems[Index].ValLog2;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDispatch(cboParameter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderByDescending(x => x.OwnCarrier).ThenByDescending(x => x.PreDispatch).
                        ThenBy(x => x.DirDispatch).ThenBy(x => x.NotDispatch).ThenBy(x => x.Name))
                    {
                        if (!cboActiveOnly || (cboActiveOnly & oEntity.Active))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.CarrierID,
                                Name = oEntity.Name.ToString(),
                                ValStr0 = oEntity.Name.ToString(),
                                ValStr1 = oEntity.DCarrierZoneID.ToString(),
                                ValStr2 = oEntity.DCarrierName.ToString(),
                                ValStr3 = oEntity.Address,
                                ValStr4 = oEntity.PostalCode,
                                ValStr5 = oEntity.CityID.ToString(),
                                ValStr6 = oEntity.CityName,
                                ValStr7 = oEntity.ProvCode,
                                //ValStr8 = oEntity.OwnCarrier ? "X" : "",
                                //ValStr9 = oEntity.DirDispatch ? "X" : "",
                                ValLog0 = oEntity.OwnCarrier,
                                ValLog1 = oEntity.DirDispatch,
                                ValLog2 = oEntity.PickupRequest,
                                Flag = oEntity.Flag.ToString(),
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

    public class dgCboCarriersDes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDes(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.Where(x => x.Active).OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.enCarrier oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.CarrierID,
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

    public class ccCboCarriersDes : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarriersDes));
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
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDes(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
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

    public class ccCboCarriersIng : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarriersIng));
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
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersIng(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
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
}
