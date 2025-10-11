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
using System.Windows.Input;

namespace AppDRO
{
    public class ccCboDrugs : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.AlfaBeta.enDrug oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.DrugID,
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

    public class dgCboDrugGroups : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
            try
            {
                List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlDRO.AlfaBeta.enDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.DrugID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active == oEntity.Active,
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

    public class dgCboDrugs : Wpf256.CustomControls.dgComboBox
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboDrugs));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
            try
            {
                List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlDRO.AlfaBeta.enDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.DrugID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active == oEntity.Active,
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
            EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.DrugName = oEntity.Name;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class ccCboDrugClips : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.AlfaBeta.brDrugClips oBrl = new BrlDRO.AlfaBeta.brDrugClips();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.AlfaBeta.enDrug oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.DrugID,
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

    public class dgCboDrugsCost : Wpf256.CustomControls.dgComboVar
    {
        EdlDRO.Compras.cmRegDrugsCost objReg;
        private EdlDRO.Compras.dgDrugsCostPliego obj;

        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboDrugsCost));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? false : true;
            BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
            try
            {
                objReg = (EdlDRO.Compras.cmRegDrugsCost)ucParent._oEntContext;
                List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlDRO.AlfaBeta.enDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.DrugID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active == oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.DrugID, 5),
                        ValStr1 = oEntity.Name.ToString(),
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
            obj = (EdlDRO.Compras.dgDrugsCostPliego)dgParent.Items[dgParent.SelectedIndex];
            obj.DrugID = (int)oEntity.IdInt;
            obj.DrugName = oEntity.ValStr1;
            if (!(AlternativeSearch & cboPostSearch))
            {
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
                SetDropDownList();
            }
        }
        #endregion
    }

    public class dgCboDrugsPower : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboDrugsPower));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brProductDrugs oBrl = new BrlDRO.AlfaBeta.brProductDrugs();
            try
            {
                EdlDRO.Compras.dgDrugsCostPliego obj = (EdlDRO.Compras.dgDrugsCostPliego)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.AlfaBeta.cmProductDrug> oEntities = oBrl.GetList(obj.DrugID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PowerName).ThenBy(x => x.DosageName).ToList();
                foreach (EdlDRO.AlfaBeta.cmProductDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PDrugID,
                        Name = oEntity.PowerName.ToString(),
                        ValStr0 = oEntity.PowerName,
                        ValInt1 = oEntity.DosageID,
                        ValStr1 = oEntity.DosageName,
                        ValStr2 = oEntity.AMethName,
                        ValInt3 = oEntity.MUnitID,
                        ValStr3 = oEntity.MUnitName,
                        ValStr4 = oEntity.Power,
                        ValStr5 = oEntity.DosageComp,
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
            try
            {
                EdlDRO.Compras.dgDrugsCostPliego obj = (EdlDRO.Compras.dgDrugsCostPliego)dgParent.Items[dgParent.SelectedIndex];
                obj.Power = oEntity.ValStr4;
                obj.DosageID = oEntity.ValInt1;
                obj.DosageName = oEntity.ValStr1;
                obj.MUnitID = oEntity.ValInt3;
                obj.MUnitName = oEntity.ValStr3;
                obj.DosageComp = oEntity.ValStr5;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
            catch { }
        }
        #endregion
    }
}
