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
    public class ccCboCustomers : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public override void UpdList(int EntityID)
        {
            BrlDRO.brDocCustomers oBrl = new BrlDRO.brDocCustomers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlDRO.cdCustomer> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.CustomerID,
                        Name = y.Name.ToString(),
                        Active = y.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.CustomerID, 5),
                        ValStr1 = y.Name,
                        ValStr2 = y.ProvCode,
                        ValStr3 = y.CityName,
                        ValStr4 = y.Phone,
                    }).ToList());
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    val.UpdList();
                    val.SelectedIndex = EntityID != 0 ? val.FirstItem : -1;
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
            BrlDRO.brDocCustomers oBrl = new BrlDRO.brDocCustomers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.cdCustomer> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.CustomerID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.CustomerID, 5),
                            ValStr1 = y.Name,
                            ValStr2 = y.ProvCode,
                            ValStr3 = y.CityName,
                            ValStr4 = y.Phone
                        }).ToList());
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
    public class ccCboDocCustomers : ccCboCustomers
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                EdlDRO.cdCustomer oEntity = new EdlDRO.cdCustomer();
                BrlDRO.brDocCustomers oBrl = new BrlDRO.brDocCustomers();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlDRO.cdCustomer)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlDRO.cdCustomer();
                    Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
                    if (pop != null)
                    {
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(pop))
                        {
                            Edl256.cmDocs obj = (Edl256.cmDocs)ucParent._oEntContext;
                            obj.Entity = oEntity;
                            pp._oEntContext = obj.Entity;
                        }
                    }
                    ucParent.GetEntity(oEntity);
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
        }
        #endregion
    }

    public class ccCboPurCustomers : Wpf256.CustomControls.ccLblComboMul
    {
        List<EdlERP.enCustomer> oEntities;
        public EdlERP.enCustomer oEntity = new EdlERP.enCustomer();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPurCustomers));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            BrlDRO.brPurCustomers oBrl = new BrlDRO.brPurCustomers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
                if (oEntities == null)
                    oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);

                oEntity = new EdlERP.enCustomer();
                foreach (var item in oEntities.Where(x => x.CustomerID == EntityID))
                {
                    oEntity = item;
                    break;
                }
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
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

        #region UpdList
        public void UpdList(int EntityID, bool UpdList, bool SelItem)
        {
            BrlDRO.brPurCustomers oBrl = new BrlDRO.brPurCustomers();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enCustomer oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.CustomerID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.CustomerID, 5),
                            ValStr1 = y.Name,
                            ValStr2 = y.ProvCode,
                            ValStr3 = y.CityName,
                            ValStr4 = y.Phone
                        }).ToList());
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
