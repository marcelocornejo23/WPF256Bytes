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
    public class ccCboSWorAgents : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public void UpdList(int EntityID)
        {
            BrlDRO.brSAgents oBrl = new BrlDRO.brSAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlDRO.enSAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.AgentID,
                        Name = y.Name.ToString(),
                        Active = y.Active == false ? false : y.GlnActive,
                        ValStr0 = y.Name.ToString(),
                        ValStr1 = y.Gln.ToString(),
                        ValStr2 = y.CityName.ToString(),
                        ValStr3 = y.ProvCode.ToString(),
                        ValStr4 = y.ATypeName.ToString(),
                        ValStr5 = y.Address.ToString(),
                        ValStr6 = y.PostalCode.ToString(),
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
            BrlDRO.brSAgents oBrl = new BrlDRO.brSAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enSAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enSAgent oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.AgentID,
                                Name = oEntity.Name.ToString(),
                                Active = oEntity.Active == false ? false : oEntity.GlnActive,
                                ValStr0 = oEntity.Name.ToString(),
                                ValStr1 = oEntity.Gln.ToString(),
                                ValStr2 = oEntity.CityName.ToString(),
                                ValStr3 = oEntity.ProvCode.ToString(),
                                ValStr4 = oEntity.ATypeName.ToString(),
                                ValStr5 = oEntity.Address.ToString(),
                                ValStr6 = oEntity.PostalCode.ToString(),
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

    public class ccCboSAgents : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public void UpdList(int EntityID)
        {
            BrlDRO.brSAgents oBrl = new BrlDRO.brSAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlDRO.enSAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.AgentID,
                        Name = y.Name.ToString(),
                        Active = y.Active == false ? false : y.GlnActive,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.AgentID, 5),
                        ValStr1 = y.Name.ToString(),
                        ValStr2 = y.ProvCode.ToString(),
                        ValStr3 = y.CityName.ToString(),
                        ValStr4 = y.Gln.ToString(),
                        ValStr5 = y.ATypeName.ToString(),
                        ValStr6 = y.Address.ToString(),
                        ValStr7 = y.PostalCode.ToString(),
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
            BrlDRO.brSAgents oBrl = new BrlDRO.brSAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enSAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enSAgent oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.AgentID,
                                Name = oEntity.Name.ToString(),
                                Active = oEntity.Active == false ? false : oEntity.GlnActive,
                                ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.AgentID, 5),
                                ValStr1 = oEntity.Name.ToString(),
                                ValStr2 = oEntity.ProvCode.ToString(),
                                ValStr3 = oEntity.CityName.ToString(),
                                ValStr4 = oEntity.Gln.ToString(),
                                ValStr5 = oEntity.ATypeName.ToString(),
                                ValStr6 = oEntity.Address.ToString(),
                                ValStr7 = oEntity.PostalCode.ToString(),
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
    public class dgCboSAgents : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brSAgents oBrl = new BrlDRO.brSAgents();
            try
            {
                List<EdlDRO.enSAgent> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.enSAgent oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.AgentID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active == false ? false : oEntity.GlnActive,
                        ValStr0 = oEntity.Name.ToString(),
                        ValStr1 = oEntity.Gln.ToString(),
                        ValStr2 = oEntity.CityName.ToString(),
                        ValStr3 = oEntity.ProvCode.ToString(),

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
            EdlDRO.dgAgentsCust obj = (EdlDRO.dgAgentsCust)dgParent.Items[dgParent.SelectedIndex];
            obj.AgentName = oEntity.Name;
            obj.Gln = oEntity.ValStr1;
            obj.City = oEntity.ValStr3 + ' ' + oEntity.ValStr2;
            obj.Active = (bool)oEntity.Active;
        }
        #endregion
    }

    public class ccCboSAgentCust : Wpf256.CustomControls.ccLblComboMul
    {
        List<EdlDRO.enSAgent> oEntities;
        public EdlDRO.enSAgent oEntity = new EdlDRO.enSAgent();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboSAgentCust));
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
                oEntity = new EdlDRO.enSAgent();
            else
                oEntity = oEntities.Where(x => x.AgentID == EntityID).Single();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, int AgentID, bool UpdList, bool SelItem)
        {
            BrlDRO.brAgentsCust oBrl = new BrlDRO.brAgentsCust();
            try
            {
                oEntities = oBrl.GetList(EntityID, AgentID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enSAgent oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.AgentID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.Name.ToString(),
                            ValStr1 = oEntity.Gln.ToString(),
                            ValStr2 = oEntity.CityName.ToString(),
                            ValStr3 = oEntity.ProvCode.ToString(),
                            ValStr4 = oEntity.ATypeName.ToString(),
                            ValStr5 = oEntity.Address.ToString()
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem || AgentID != 0)
                        {
                            if(AgentID!=0)
                            {
                                int index = val.FirstItem;
                                foreach (Edl256.edComboBox item in val._oItems)
                                {
                                    if (item.IdInt == AgentID)
                                    {
                                        val.SelectedIndex = index;
                                        break;
                                    }
                                    index++;
                                }
                            }
                            else
                            {
                                if (val._oItems.Count == 1)
                                    val.SelectedIndex = EntityID != 0 ? val.FirstItem : -1;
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
            UpdList(0, 0, false, false);
        }
        #endregion
    }

    public class ccCboRegSAgents : ccCboSAgents
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnRegs ucParent = Wpf256.ControlsHelper.FindParentcnRegs(this);
            if (ucParent != null)
            {
                EdlDRO.cmSAgent oEntity = new EdlDRO.cmSAgent();
                BrlDRO.brDocSAgents oBrl = new BrlDRO.brDocSAgents();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlDRO.cmSAgent)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlDRO.cmSAgent();
                    Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
                    if (pop != null)
                    {
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(pop))
                        {
                            Edl256.cmRegs obj = (Edl256.cmRegs)ucParent._oEntContext;
                            obj.Entity = oEntity;
                            pp._oEntContext = obj.Entity;
                        }
                    }
                    try
                    {
                        ucParent.GetEntity(oEntity);
                    }
                    catch { }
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
}
