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
            BrlERP.Acreedores.brFacTypes oBrl = new BrlERP.Acreedores.brFacTypes();
            try
            {
                List<EdlERP.Acreedores.enFacType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.Acreedores.enFacType oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.FacTypeID,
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
                    oEntity = oEntities.Where(x => x.FacTipoID == EntityID).Single();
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
                            if (val._oItems.Count == 1)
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
            BrlERP.Acreedores.brFacTypesEntCommercials oBrl = new BrlERP.Acreedores.brFacTypesEntCommercials();
            try
            {
                List<EdlERP.enFacTypesEntCommercials> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            //IdStr = oEntity.FilterID,
                            //Name = oEntity.Name.ToString(),
                            //ValStr0 = oEntity.PayTypeName,
                            //ValStr1 = oEntity.DaysExp.ToString().Trim().PadLeft(4, ' ')+" DIAS",
                            //ValStr2 = oEntity.PayMethName,
                            //ValStr3 = oEntity.ItemsA.ToString().Trim().PadLeft(4, ' '),
                            //ValStr4 = oEntity.ItemsI.ToString().Trim().PadLeft(4, ' '),
                            //ValStr5 = oEntity.ItemsT.ToString().Trim().PadLeft(4, ' ')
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
