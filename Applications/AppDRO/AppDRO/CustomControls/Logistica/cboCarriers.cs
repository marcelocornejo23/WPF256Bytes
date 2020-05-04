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
    public class ccCboCarriers : Wpf256.CustomControls.ccLblComboBox
    {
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
    public class ccCboDCarriers : Wpf256.CustomControls.ccLblComboBox
    {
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
                        if (oEntity.DCarrierID == 0 & oEntity.Active)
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
            oEntity.Name = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].Name.ToString();
            oEntity.DCarrierID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr1.ToString());
            oEntity.DCarrierName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr2.ToString();
            oEntity.Address = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr3.ToString();
            oEntity.PostalCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr4.ToString();
            oEntity.CityID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr5.ToString());
            oEntity.CityName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr6.ToString();
            oEntity.ProvCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr7.ToString();
            oEntity.OwnCarrier = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr8.ToString() == "X" ? true : false;
            oEntity.DirDispatch = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr9.ToString() == "X" ? true : false;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDispatch();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderByDescending(x => x.OwnCarrier).ThenByDescending(x => x.PreDispatch).
                        ThenBy(x => x.DirDispatch).ThenBy(x => x.NotDispatch).ThenBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name.ToString(),
                            ValStr1 = oEntity.DCarrierID.ToString(),
                            ValStr2 = oEntity.DCarrierName.ToString(),
                            ValStr3 = oEntity.Address,
                            ValStr4 = oEntity.PostalCode,
                            ValStr5 = oEntity.CityID.ToString(),
                            ValStr6 = oEntity.CityName,
                            ValStr7 = oEntity.ProvCode,
                            ValStr8 = oEntity.OwnCarrier ? "X" : "",
                            ValStr9 = oEntity.DirDispatch ? "X" : "",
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
    }


    public class ccCboDispatchCarriers9 : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboDispatchCarriers9));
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
            oEntity.Name = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].Name.ToString();
            oEntity.DCarrierID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr0.ToString());
            oEntity.DCarrierName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr1.ToString();
            oEntity.Address = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr2.ToString();
            oEntity.PostalCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr3.ToString();
            oEntity.CityID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr4.ToString());
            oEntity.CityName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr5.ToString();
            oEntity.ProvCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr6.ToString();
            oEntity.OwnCarrier = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr7.ToString() == "X" ? true : false;
            oEntity.DirDispatch = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr8.ToString() == "X" ? true : false;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDispatch();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.CarrierID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.DCarrierID.ToString(),
                            ValStr1 = oEntity.DCarrierName.ToString(),
                            ValStr2 = oEntity.Address,
                            ValStr3 = oEntity.PostalCode,
                            ValStr4 = oEntity.CityID.ToString(),
                            ValStr5 = oEntity.CityName,
                            ValStr6 = oEntity.ProvCode,
                            ValStr7 = oEntity.OwnCarrier ? "X" : "",
                            ValStr8 = oEntity.DirDispatch ? "X" : "",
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
    }
    public class ccCboDispatchCarriers0 : Wpf256.CustomControls.ccLblComboMul
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboDispatchCarriers0));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity.OwnCarrier = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr1.ToString() == "X" ? true : false;
            oEntity.DirDispatch = EntityID == 0 ? false : val._oItems[val.SelectedIndex - 1].ValStr2.ToString() == "X" ? true : false;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDispatch();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderByDescending(x => x.OwnCarrier).ThenByDescending(x => x.PreDispatch).
                        ThenBy(x => x.DirDispatch).ThenBy(x => x.NotDispatch).ThenBy(x => x.Name))
                    {
                        if (oEntity.DCarrierID == 0 & oEntity.Active)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.CarrierID,
                                Name = oEntity.Name.ToString(),
                                ValStr0 = oEntity.Name.ToString(),
                                ValStr1 = oEntity.OwnCarrier ? "X" : "",
                                ValStr2 = oEntity.DirDispatch ? "X" : "",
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
    }
    public class ccCboPreDispatchCarriers : Wpf256.CustomControls.ccLblComboBox
    {
        public EdlDRO.enCarrier oEntity = new EdlDRO.enCarrier();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPreDispatchCarriers));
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
            oEntity.Name = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].Name.ToString();
            oEntity.DCarrierID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr0.ToString());
            oEntity.DCarrierName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr1.ToString();
            oEntity.Address = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr2.ToString();
            oEntity.PostalCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr3.ToString();
            oEntity.CityID = EntityID == 0 ? 0 : Convert.ToInt32(val._oItems[val.SelectedIndex].ValStr4.ToString());
            oEntity.CityName = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr5.ToString();
            oEntity.ProvCode = EntityID == 0 ? "" : val._oItems[val.SelectedIndex].ValStr6.ToString();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetCarriersDispatch();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enCarrier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        if (oEntity.DCarrierID != 0 & oEntity.Active)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.CarrierID,
                                Name = oEntity.Name.ToString(),
                                ValStr0 = oEntity.DCarrierID.ToString(),
                                ValStr1 = oEntity.DCarrierName.ToString(),
                                ValStr2 = oEntity.Address,
                                ValStr3 = oEntity.PostalCode,
                                ValStr4 = oEntity.CityID.ToString(),
                                ValStr5 = oEntity.CityName,
                                ValStr6 = oEntity.ProvCode,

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
    }

    public class dgCboCarriers : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                List<EdlDRO.enCarrier> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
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

    public class ccCboCarriersCity : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.enCarrierDestination> oEntities;
        public EdlDRO.enCarrierDestination oEntity = new EdlDRO.enCarrierDestination();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboCarriersCity));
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
                oEntity = new EdlDRO.enCarrierDestination();
            else
                oEntity = oEntities.Where(x => x.CarrierID == EntityID).Single();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                oEntities = oBrl.GetCarriersCity(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enCarrierDestination oEntity in oEntities.OrderBy(x => x.OrdNum))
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
    }
}
