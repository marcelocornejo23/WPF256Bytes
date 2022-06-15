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
            BrlERP.Deudores.brFacTypesMod oBrl = new BrlERP.Deudores.brFacTypesMod();
            try
            {
                List<EdlERP.Deudores.enFacTypeMod> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlERP.Deudores.enFacTypeMod oEntity in SortedList)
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
                        ValInt8 = oEntity.ConceptoID,
                        ValStr0 = oEntity.AccDeuID,
                        ValStr1 = oEntity.AccDeuName,
                        ValStr2 = oEntity.AccAcrID,
                        ValStr3 = oEntity.AccAcrName,
                        #endregion
                        #region FacDocuments
                        ValInt9 = oEntity.FacDocID,
                        ValLog3 = oEntity.FacDocRO,
                        ValInta = oEntity.DocTypeID,
                        ValIntb = oEntity.InvCopies,
                        ValIntc = oEntity.InvCopDif,
                        ValStr6 = oEntity.NoteDoc,
                        #endregion
                        #region FacCommissions
                        ValStr4 = oEntity.FacDocID.ToString(),
                        ValLog4 = oEntity.FacDocRO,
                        ValStr5 = oEntity.SPersonID.ToString(),
                        ValDec5 = oEntity.PerSale,
                        ValDec6 = oEntity.PerPaid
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
                EdlERP.Deudores.dgFacTypesEnt obj = (EdlERP.Deudores.dgFacTypesEnt)dgParent.Items[dgParent.SelectedIndex];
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
                    obj.ConceptoID = oEntity.ValInt8;
                    obj.AccDeuID = oEntity.ValStr0;
                    obj.AccDeuName = oEntity.ValStr1;
                    obj.AccAcrID = oEntity.ValStr2;
                    obj.AccAcrName = oEntity.ValStr3;
                }
                #endregion
                #region FacDocuments
                if (obj.FacDocID != oEntity.ValInt9)
                {
                    obj.FacDocID = oEntity.ValInt9;
                    obj.FacDocRO = oEntity.ValLog3;
                    obj.DocTypeID = oEntity.ValInta;
                    obj.InvCopies = oEntity.ValIntb;
                    obj.InvCopDif = oEntity.ValIntc;
                    obj.NoteDoc = oEntity.ValStr6;
                }
                #endregion
                #region FacCommissions
                if (obj.FacSalID != Convert.ToInt32(oEntity.ValStr4))
                {
                    obj.FacSalID = Convert.ToInt32(oEntity.ValStr4);
                    obj.FacSalRO = oEntity.ValLog4;
                    obj.SPersonID = Convert.ToInt32(oEntity.ValStr5);
                    obj.PerSale = oEntity.ValDec5;
                    obj.PerPaid = oEntity.ValDec6;
                }
                #endregion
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
            BrlERP.Deudores.brFacTypesEnt oBrl = new BrlERP.Deudores.brFacTypesEnt();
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

    public class ccCboSFacTypesEntDaysDue : Wpf256.CustomControls.ccLblComboMul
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
            BrlERP.Deudores.brFacTypesEntDaysDue oBrl = new BrlERP.Deudores.brFacTypesEntDaysDue();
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
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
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
