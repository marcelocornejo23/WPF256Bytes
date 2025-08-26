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
    public class ccCboPWorAgents : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public override void UpdList(int EntityID)
        {
            BrlDRO.brPAgents oBrl = new BrlDRO.brPAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlDRO.enAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.AgentName).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.AgentID,
                        Name = y.AgentName.ToString(),
                        Active = y.Active == false ? false : y.GlnActive,
                        ValStr0 = y.AgentName.ToString(),
                        ValStr1 = y.AgentGln.ToString(),
                        ValStr2 = y.AgentCityName.ToString(),
                        ValStr3 = y.AgentProvCode.ToString(),
                        ValStr4 = Edl256.Helper.FormatString(y.AgentAddress, Edl256.Helper.ConvertToInt32(cntParam)),
                        ValStr5 = y.AgentPostalCode.ToString(),
                        ValStr6 = y.AgentTypeName.ToString(),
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
            BrlDRO.brPAgents oBrl = new BrlDRO.brPAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enAgent oEntity in oEntities.OrderBy(x => x.AgentName))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.AgentID,
                                Name = oEntity.AgentName.ToString(),
                                Active = oEntity.Active == false ? false : (oEntity.ATypeID == 99 ? true : oEntity.GlnActive),
                                ValStr0 = oEntity.AgentName.ToString(),
                                ValStr1 = oEntity.AgentGln.ToString(),
                                ValStr2 = oEntity.AgentCityName.ToString(),
                                ValStr3 = oEntity.AgentProvCode.ToString(),
                                ValStr4 = Edl256.Helper.FormatString(oEntity.AgentAddress, Edl256.Helper.ConvertToInt32(cntParam)),
                                ValStr5 = oEntity.AgentPostalCode.ToString(),
                                ValStr6 = oEntity.AgentTypeName.ToString(),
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

    public class dgCboPAgents : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brPAgents oBrl = new BrlDRO.brPAgents();
            try
            {
                List<EdlDRO.enAgent> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.AgentName).ToList();
                foreach (EdlDRO.enAgent oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.AgentID,
                        Name = oEntity.AgentName.ToString(),
                        Active = oEntity.Active == false ? false : (oEntity.ATypeID == 99 ? true : oEntity.GlnActive),
                        ValStr0 = oEntity.AgentName.ToString(),
                        ValStr1 = oEntity.AgentGln.ToString(),
                        ValStr2 = oEntity.AgentCityName.ToString(),
                        ValStr3 = oEntity.AgentProvCode.ToString(),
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
            EdlDRO.dgAgentsSupp obj = (EdlDRO.dgAgentsSupp)dgParent.Items[dgParent.SelectedIndex];
            obj.AgentName = oEntity.Name;
            obj.Gln = oEntity.ValStr1;
            obj.City = oEntity.ValStr3 + ' ' + oEntity.ValStr2;
            obj.Active = (bool)oEntity.Active;
        }
        #endregion
    }

    public class ccCboPAgentSupp : Wpf256.CustomControls.ccLblComboMul
    {
        List<EdlDRO.enAgent> oEntities;
        public EdlDRO.enAgent oEntity = new EdlDRO.enAgent();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPAgentSupp));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity = new EdlDRO.enAgent();
            foreach (var item in oEntities.Where(x => x.AgentID == EntityID))
            {
                oEntity = item;
                break;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, int AgentID, bool UpdList, bool SelItem)
        {
            BrlDRO.brAgentsSupp oBrl = new BrlDRO.brAgentsSupp();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(EntityID, AgentID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enAgent oEntity in oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.AgentName))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.AgentID,
                            Name = oEntity.AgentName.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.AgentName.ToString(),
                            ValStr1 = oEntity.AgentGln.ToString(),
                            ValStr2 = oEntity.AgentCityName.ToString(),
                            ValStr3 = oEntity.AgentProvCode.ToString(),
                            ValStr4 = Edl256.Helper.FormatString(oEntity.AgentAddress, Edl256.Helper.ConvertToInt32(cntParam)),
                            ValStr5 = oEntity.AgentPostalCode.ToString(),
                            ValStr6 = oEntity.AgentTypeName.ToString()
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem || AgentID != 0)
                        {
                            if (AgentID != 0)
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
                                if (val._oItems.Where(x => (bool)x.Active).ToList().Count == 1)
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

    public class ccCboPAgents : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public override void UpdList(int EntityID)
        {
            BrlDRO.brPAgents oBrl = new BrlDRO.brPAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlDRO.enAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.AgentName).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.AgentID,
                        Name = y.AgentName.ToString(),
                        Active = y.Active == false ? false : y.GlnActive,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.AgentID, 5),
                        ValStr1 = y.AgentName.ToString(),
                        ValStr2 = y.AgentProvCode.ToString(),
                        ValStr3 = y.AgentCityName.ToString(),
                        ValStr4 = y.AgentGln.ToString(),
                        ValStr5 = Edl256.Helper.FormatString(y.AgentAddress, 50),
                        ValStr6 = y.AgentPostalCode.ToString(),
                        ValStr7 = y.AgentTypeName.ToString(),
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
            BrlDRO.brPAgents oBrl = new BrlDRO.brPAgents();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enAgent> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enAgent oEntity in oEntities.OrderBy(x => x.AgentName))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.AgentID,
                                Name = oEntity.AgentName.ToString(),
                                Active = oEntity.Active == false ? false : (oEntity.ATypeID == 99 ? true : oEntity.GlnActive),
                                ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.AgentID, 5),
                                ValStr1 = oEntity.AgentName.ToString(),
                                ValStr2 = oEntity.AgentProvCode.ToString(),
                                ValStr3 = oEntity.AgentCityName.ToString(),
                                ValStr4 = oEntity.AgentGln.ToString(),
                                ValStr5 = Edl256.Helper.FormatString(oEntity.AgentAddress, Edl256.Helper.ConvertToInt32(cntParam)),
                                ValStr6 = oEntity.AgentPostalCode.ToString(),
                                ValStr7 = oEntity.AgentTypeName.ToString(),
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
    public class ccCboRegPAgents : ccCboPAgents
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnRegs ucParent = Wpf256.ControlsHelper.FindParentcnRegs(this);
            if (ucParent != null)
            {
                EdlDRO.cmPAgent oEntity = new EdlDRO.cmPAgent();
                BrlDRO.brDocPAgents oBrl = new BrlDRO.brDocPAgents();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlDRO.cmPAgent)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlDRO.cmPAgent();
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
