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
    public class ccCboSFacTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.Deudores.brFacTypes oBrl = new BrlERP.Deudores.brFacTypes();
            try
            {
                List<EdlERP.Deudores.enFacType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.Deudores.enFacType oEntity in oEntities.OrderBy(x => x.Name))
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

    public class dgCboSFacTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.Deudores.brFacTypes oBrl = new BrlERP.Deudores.brFacTypes();
            try
            {
                List<EdlERP.Deudores.enFacType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.Deudores.enFacType oEntity in SortedList)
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

    public class ccCboSFacTypesEnt : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlERP.Deudores.cmFacTypesEnt> oEntities;
        public EdlERP.Deudores.cmFacTypesEnt oEntity = new EdlERP.Deudores.cmFacTypesEnt();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboSFacTypesEnt));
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
                    oEntity = new EdlERP.Deudores.cmFacTypesEnt();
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
            BrlERP.Deudores.brFacTypesEnt oBrl = new BrlERP.Deudores.brFacTypesEnt();
            try
            {
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                    val._oItems.Clear();
                    foreach (EdlERP.Deudores.cmFacTypesEnt oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.Name))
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

    public class ccCboSFacTypesEntCommercials : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntCommercials oBrl = new BrlERP.Deudores.brFacTypesEntCommercials();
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
                            ValStr1 = oEntity.DaysExp == 0 ? "" : oEntity.DaysExp.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.FDiscount ? "(S)" : "   ",
                            ValStr3 = oEntity.PayMethName,
                            ValStr4 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntPayTypeDays : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntPayTypeDays oBrl = new BrlERP.Deudores.brFacTypesEntPayTypeDays();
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
                            ValStr1 = oEntity.DaysExp == 0 ? "" : oEntity.DaysExp.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntPayTypes : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntPayTypes oBrl = new BrlERP.Deudores.brFacTypesEntPayTypes();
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
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntPayMeths : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntPayMeths oBrl = new BrlERP.Deudores.brFacTypesEntPayMeths();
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
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntDaysExp : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntDaysExp oBrl = new BrlERP.Deudores.brFacTypesEntDaysExp();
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
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntFDiscount : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntFDiscount oBrl = new BrlERP.Deudores.brFacTypesEntFDiscount();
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
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntAccounting : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntAccounting oBrl = new BrlERP.Deudores.brFacTypesEntAccounting();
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
                            ValStr4 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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

    public class ccCboSFacTypesEntCommissions : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntCommissions oBrl = new BrlERP.Deudores.brFacTypesEntCommissions();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlERP.enFacTypesEntCommissions> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enFacTypesEntCommissions oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(4, ' ')
                        });
                    }
                    val.FilterList();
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
