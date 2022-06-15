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
    public class dgCboSFacTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.Deudores.brFacTypesMod oBrl = new BrlDRO.Deudores.brFacTypesMod();
            try
            {
                List<EdlDRO.Deudores.enFacTypeMod> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlDRO.Deudores.enFacTypeMod oEntity in SortedList)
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
                        ValStrg = oEntity.NoteDoc,
                        #endregion
                        #region FacCommissions
                        ValStr4 = oEntity.FacSalID.ToString(),
                        ValLog4 = oEntity.FacSalRO,
                        ValStr5 = oEntity.SPersonID.ToString(),
                        ValDec5 = oEntity.PerSale,
                        ValDec6 = oEntity.PerPaid,
                        #endregion
                        #region Drogueria
                        ValStr6 = oEntity.StockID.ToString(),
                        ValStr7 = oEntity.TemplateID.ToString(),
                        ValStr8 = oEntity.DecPrice.ToString(),
                        ValLog5 = oEntity.PriceUnit,
                        ValStr9 = oEntity.CustInvID.ToString(),
                        ValStra = oEntity.CustPayID.ToString(),
                        ValStrb = oEntity.FixPrice.ToString(),
                        ValStrc = oEntity.PurTypeID.ToString(),
                        #endregion
                        #region DroCommercials
                        ValStrd = oEntity.PListID.ToString(),
                        ValDec7 = oEntity.Discount3,
                        ValDec8 = oEntity.Discount4,
                        #endregion
                        #region DroDocuments
                        ValStre = oEntity.RemCopies.ToString(),
                        ValStrf = oEntity.RemCopDif.ToString(),
                        ValLog6 = oEntity.FinPrice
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
                EdlDRO.Deudores.dgFacTypesEnt obj = (EdlDRO.Deudores.dgFacTypesEnt)dgParent.Items[dgParent.SelectedIndex];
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
                    #region DroCommericials
                    obj.PListID = Convert.ToInt32(oEntity.ValStrd);
                    obj.Discount3 = oEntity.ValDec7;
                    obj.Discount4 = oEntity.ValDec8;
                    #endregion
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
                    obj.NoteDoc = oEntity.ValStrg;
                    #region DroDocuments
                    obj.RemCopies = Convert.ToInt32(oEntity.ValStre);
                    obj.RemCopDif = Convert.ToInt32(oEntity.ValStrf);
                    obj.FinPrice = oEntity.ValLog6;
                    #endregion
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
                #region Drogueria
                obj.StockID = Convert.ToInt32(oEntity.ValStr6);
                obj.TemplateID = Convert.ToInt32(oEntity.ValStr7);
                obj.DecPrice = Convert.ToInt32(oEntity.ValStr8);
                obj.PriceUnit = oEntity.ValLog5;
                obj.CustInvID = Convert.ToInt32(oEntity.ValStr9);
                obj.CustPayID = Convert.ToInt32(oEntity.ValStra);
                obj.FixPrice = Convert.ToInt32(oEntity.ValStrb);
                obj.PurTypeID = Convert.ToInt32(oEntity.ValStrc);
                #endregion
            }
        }
        #endregion
    }
    public class ccCboSFacTypesEnt : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.Deudores.cmFacTypesEnt> oEntities;
        public EdlDRO.Deudores.cmFacTypesEnt oEntity = new EdlDRO.Deudores.cmFacTypesEnt();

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
                    oEntity = new EdlDRO.Deudores.cmFacTypesEnt();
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
            BrlDRO.Deudores.brFacTypesEnt oBrl = new BrlDRO.Deudores.brFacTypesEnt();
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
                    foreach (EdlDRO.Deudores.cmFacTypesEnt oEntity in oEntities.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Active).ThenBy(x => x.OrdNum).ThenBy(x => x.Name))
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
            BrlDRO.Deudores.brFacTypesEntCommercials oBrl = new BrlDRO.Deudores.brFacTypesEntCommercials();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlDRO.Deudores.enFacTypesEntCommercials> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.Deudores.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdStr,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.PayTypeName,
                            ValStr1 = oEntity.DaysDue == 0 ? "" : oEntity.DaysDue.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.FDiscount ? "(S)" : "   ",
                            ValStr3 = Wpf256.BaseHelper.StrZero(oEntity.PListID, 2, true),
                            ValStr4 = oEntity.PayMethName,
                            ValStr5 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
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
            BrlDRO.Deudores.brFacTypesEntPayTypeDays oBrl = new BrlDRO.Deudores.brFacTypesEntPayTypeDays();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<EdlDRO.Deudores.enFacTypesEntCommercials> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.Deudores.enFacTypesEntCommercials oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.IdStr,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.PayTypeName,
                            ValStr1 = oEntity.DaysDue == 0 ? "" : oEntity.DaysDue.ToString().Trim().PadLeft(4, ' ') + " DIAS",
                            ValStr2 = oEntity.FDiscount ? "(S)" : "   ",
                            ValStr3 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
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
