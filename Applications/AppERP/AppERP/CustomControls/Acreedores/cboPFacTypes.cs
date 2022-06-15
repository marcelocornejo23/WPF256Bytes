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

namespace AppERP
{
    public class ccCboPFacTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.Acreedores.brFacTypes oBrl = new BrlERP.Acreedores.brFacTypes();
            try
            {
                List<EdlERP.Acreedores.enFacType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.Acreedores.enFacType oEntity in oEntities.OrderBy(x => x.Name))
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

    public class dgCboPFacTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.Acreedores.brFacTypesMod oBrl = new BrlERP.Acreedores.brFacTypesMod();
            try
            {
                List<EdlERP.Acreedores.enFacTypeMod> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlERP.Acreedores.enFacTypeMod oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.FacTypeID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValInt0 = oEntity.InvTypeID,
                        #region FacCommercials
                        ValInt1 = oEntity.FacComID,
                        ValLog0 = oEntity.FacComRO,
                        ValInt2 = oEntity.PayTypeID,
                        ValInt3 = oEntity.PayMethID,
                        ValInt4 = oEntity.DaysVal,
                        ValLog1 = oEntity.FDiscount,
                        ValInt5 = oEntity.DaysDue,
                        ValDec0 = oEntity.DiscDue,
                        ValInt6 = oEntity.DaysFin,
                        ValDec1 = oEntity.DiscFin,
                        ValDec2 = oEntity.Discount1,
                        ValDec3 = oEntity.Discount2,
                        ValDec4 = oEntity.DiscountG,
                        #endregion
                        #region FacAccounting
                        ValInt7 = oEntity.FacAccID,
                        ValLog2 = oEntity.FacAccRO,
                        ValInt8 = oEntity.GciaTypeID,
                        ValStr0 = oEntity.AccDeuID,
                        ValStr1 = oEntity.AccDeuName,
                        ValStr2 = oEntity.AccAcrID,
                        ValStr3 = oEntity.AccAcrName
                        #endregion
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

        #region ValueChanged
        public override void ValueChanged()
        {
            if (dgParent.SelectedIndex > -1)
            {
                EdlERP.Acreedores.dgFacTypesEnt obj = (EdlERP.Acreedores.dgFacTypesEnt)dgParent.Items[dgParent.SelectedIndex];
                obj.FacTypeName = oEntity.Name;
                obj.Active = (bool)oEntity.Active;
                obj.InvTypeID = oEntity.ValInt0;
                #region FacCommercials
                if (obj.FacComID != oEntity.ValInt1)
                {
                    obj.FacComID = oEntity.ValInt1;
                    obj.FacComRO = oEntity.ValLog0;
                    obj.PayTypeID = oEntity.ValInt2;
                    obj.PayMethID = oEntity.ValInt3;
                    obj.DaysVal = oEntity.ValInt4;
                    obj.FDiscount = oEntity.ValLog1;
                    obj.DaysDue = oEntity.ValInt5;
                    obj.DiscDue = oEntity.ValDec0;
                    obj.DaysFin = oEntity.ValInt6;
                    obj.DiscFin = oEntity.ValDec1;
                    obj.Discount1 = oEntity.ValDec2;
                    obj.Discount2 = oEntity.ValDec3;
                    obj.DiscountG = oEntity.ValDec4;
                }
                #endregion
                #region FacAccounting
                if (obj.FacAccID != oEntity.ValInt7)
                {
                    obj.FacAccID = oEntity.ValInt7;
                    obj.FacAccRO = oEntity.ValLog2;
                    obj.GciaTypeID = oEntity.ValInt8;
                    obj.AccDeuID = oEntity.ValStr0;
                    obj.AccDeuName = oEntity.ValStr1;
                    obj.AccAcrID = oEntity.ValStr2;
                    obj.AccAcrName = oEntity.ValStr3;
                }
                #endregion
            }
        }
        #endregion
    }

    public class ccCboPFacTypesEnt : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlERP.Acreedores.cmFacTypesEnt> oEntities;
        public EdlERP.Acreedores.cmFacTypesEnt oEntity = new EdlERP.Acreedores.cmFacTypesEnt();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPFacTypesEnt));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                string EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                if (EntityID == "")
                    oEntity = new EdlERP.Acreedores.cmFacTypesEnt();
                else
                    oEntity = oEntities.Where(x => x.FacTipoID == EntityID).First();
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList, bool SelItem)
        {
            BrlERP.Acreedores.brFacTypesEnt oBrl = new BrlERP.Acreedores.brFacTypesEnt();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                    val._oItems.Clear();
                    foreach (EdlERP.Acreedores.cmFacTypesEnt oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.FacTipoID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValLog1 = oEntity.IsDefault,
                        });
                    }
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem)
                        {
                            if (val._oItems.Where(x => (bool)x.Active).ToList().Count == 1)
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

    public class ccCboPFacTypesEntCommercials : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            BrlERP.Acreedores.brFacTypesEntCommercials oBrl = new BrlERP.Acreedores.brFacTypesEntCommercials();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlERP.enFacTypesEntCommercials> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdStr,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.PayTypeName,
                            ValStr1 = oEntity.DaysDue == 0 ? "" : oEntity.DaysDue.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.FDiscount ? "(S)" : "   ",
                            ValStr3 = oEntity.PayMethName,
                            ValStr4 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
                        });
                    }
                    val.FilterList();
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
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

    public class ccCboPFacTypesEntPayTypeDays : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            BrlERP.Acreedores.brFacTypesEntPayTypeDays oBrl = new BrlERP.Acreedores.brFacTypesEntPayTypeDays();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlERP.enFacTypesEntCommercials> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdStr,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.PayTypeName,
                            ValStr1 = oEntity.DaysDue == 0 ? "" : oEntity.DaysDue.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
                        });
                    }
                    val.FilterList();
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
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

    public class ccCboPFacTypesEntDaysDue : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            BrlERP.Acreedores.brFacTypesEntDaysDue oBrl = new BrlERP.Acreedores.brFacTypesEntDaysDue();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlERP.enFacTypesEntCommercials> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdInt.ToString(),
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
                        });
                    }
                    val.FilterList();
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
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

    public class ccCboPFacTypesEntAccounting : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            BrlERP.Acreedores.brFacTypesEntAccounting oBrl = new BrlERP.Acreedores.brFacTypesEntAccounting();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlERP.enFacTypesEntAccounting> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enFacTypesEntAccounting oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdStr,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.AccAcrID,
                            ValStr1 = oEntity.AccAcrName,
                            ValStr2 = oEntity.AccDeuID,
                            ValStr3 = oEntity.AccDeuName,
                            ValStr4 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
                        });
                    }
                    val.FilterList();
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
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
