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
    public class ccCboProducts : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enProduct> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enProduct oEntity in oEntities.OrderBy(x => x.Name).ThenBy(x => x.Detail))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.ProductID,
                                Name = oEntity.Description.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.ProductID.ToString(),
                                ValStr1 = oEntity.Description.ToString(),
                                ValStr2 = oEntity.LaboratoryName.ToString(),
                                ValStr3 = oEntity.DrugName.ToString(),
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

    public class dgCboProducts : Wpf256.CustomControls.dgComboVar
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProducts));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? false : true;
                BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
                try
                {
                    List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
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
                #endregion
            }
            else
            {
                #region Products
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? true : false;
                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                try
                {
                    List<EdlDRO.cmProduct> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                    foreach (EdlDRO.cmProduct oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValInt0 = oEntity.Units,
                            ValStr0 = oEntity.DrugName.ToString(),
                            ValStr2 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                            ValStr3 = oEntity.Name.ToString(),
                            ValStr4 = oEntity.Detail.ToString(),
                            ValStr5 = oEntity.SaleType,
                            ValStr6 = oEntity.LaboratoryName.ToString(),
                            ValInt6 = oEntity.LaboratoryID,
                            ValInt1 = oEntity.DrugID,
                            ValStr1 = oEntity.DrugName.ToString(),
                            ValInt7 = oEntity.DosageID,
                            ValStr7 = oEntity.DosageName,
                            ValInt8 = oEntity.MUnitID,
                            ValStr8 = oEntity.MUnitName,
                            ValInt9 = oEntity.CTempID,
                            ValStr9 = oEntity.CTempName,
                            ValInta = oEntity.CTypeID,
                            ValStra = oEntity.CTypeName,
                            ValIntb = oEntity.STypeID,
                            ValStrb = oEntity.STypeName,
                            ValIntc = oEntity.UTypeID,
                            ValStrc = oEntity.UTypeName,
                            ValStrd = oEntity.Gtin,
                            ValStre = oEntity.BarCode,
                            ValStrf = oEntity.Troquel,
                            ValStrg = oEntity.Certificate,
                            ValStrh = oEntity.CTempNote,
                            ValStri = oEntity.Power,
                            ValStrj = oEntity.DosageUnit,
                            ValLog0 = (bool)oEntity.SNTInf,
                            ValLog1 = (bool)oEntity.Serialized,
                            ValLog2 = (bool)oEntity.Labelled,
                            ValLog3 = (bool)oEntity.TempLack,
                            ValLog4 = (bool)oEntity.Fragile,
                            ValInt5 = oEntity.PDrugID,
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

                #endregion
            }
        }
        #endregion

        #region GetPostSearch
        public override void GetPostSearch()
        {
            BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
            try
            {
                int XCustomerID = 0;
                int XFacTypeID = 0;
                int XDesID = 0;
                EdlDRO.cmDroDocs ent = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.cmProduct> oEntities = oBrl.GetProdsDrg(XCustomerID, XFacTypeID, XDesID,
                    obj.DrugID, obj.Power, obj.MUnitID, obj.DosageID, obj.LaboratoryID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                _oItems.Clear();
                foreach (EdlDRO.cmProduct oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValInt0 = oEntity.Units,
                        ValStr1 = oEntity.DrugName.ToString(),
                        ValStr2 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        ValStr3 = oEntity.Name.ToString(),
                        ValStr4 = oEntity.Detail.ToString(),
                        ValStr5 = oEntity.SaleType,
                        ValStr6 = oEntity.LaboratoryName.ToString(),
                        ValInt6 = oEntity.LaboratoryID,
                        ValInt1 = oEntity.DrugID,
                        ValInt7 = oEntity.DosageID,
                        ValStr7 = oEntity.DosageName,
                        ValInt8 = oEntity.MUnitID,
                        ValStr8 = oEntity.MUnitName,
                        ValInt9 = oEntity.CTempID,
                        ValStr9 = oEntity.CTempName,
                        ValInta = oEntity.CTypeID,
                        ValStra = oEntity.CTypeName,
                        ValIntb = oEntity.STypeID,
                        ValStrb = oEntity.STypeName,
                        ValIntc = oEntity.UTypeID,
                        ValStrc = oEntity.UTypeName,
                        ValStrd = oEntity.Gtin,
                        ValStre = oEntity.BarCode,
                        ValStrf = oEntity.Troquel,
                        ValStrg = oEntity.Certificate,
                        ValStrh = oEntity.CTempNote,
                        ValStri = oEntity.Power,
                        ValStrj = oEntity.DosageUnit,
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled,
                        ValLog3 = (bool)oEntity.TempLack,
                        ValLog4 = (bool)oEntity.Fragile,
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
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                obj.DrugID = (int)oEntity.IdInt;
                obj.DrugName = oEntity.ValStr1;
                #endregion
            }
            else
            {
                #region Products
                obj.ProductID = (int)oEntity.IdInt;
                obj.ProductName = oEntity.ValStr3;
                obj.Detail = oEntity.ValStr4;
                obj.Units = oEntity.ValInt0;
                obj.UTypeID = oEntity.ValIntc;
                obj.UTypeName = oEntity.ValStrc;
                //obj.SaleType = oEntity.ValStr5;
                obj.LaboratoryID = oEntity.ValInt6;
                obj.LaboratoryName = oEntity.ValStr6;
                obj.DrugID = oEntity.ValInt1;
                obj.DrugName = oEntity.ValStr1;
                obj.DosageID = oEntity.ValInt7;
                obj.DosageName = oEntity.ValStr7;
                obj.MUnitID = oEntity.ValInt8;
                obj.MUnitName = oEntity.ValStr8;
                obj.CTempID = oEntity.ValInt9;
                obj.CTempName = oEntity.ValStr9;
                obj.CTempNote = oEntity.ValStrh;
                obj.CTypeID = oEntity.ValInta;
                obj.CTypeName = oEntity.ValStra;
                obj.STypeID = oEntity.ValIntb;
                obj.STypeName = oEntity.ValStrb;
                obj.Gtin = oEntity.ValStrd;
                obj.BarCode = oEntity.ValStre;
                obj.Troquel = oEntity.ValStrf;
                obj.Certificate = oEntity.ValStrg;
                obj.Power = oEntity.ValStri;
                obj.DosageUnit = oEntity.ValStrj;
                obj.SNTInf = oEntity.ValLog0;
                obj.Serialized = oEntity.ValLog1;
                obj.Labelled = oEntity.ValLog2;
                obj.TempLack = oEntity.ValLog3;
                obj.Fragile = oEntity.ValLog4;
                obj.PDrugID = oEntity.ValInt5;

                obj.BasePrice = (Decimal)512.80;
                obj.Disc1 = (Decimal)20.30;
                obj.Disc2 = (Decimal)10.00;
                #endregion
                if (AlternativeSearch)
                    DisplayMemberPath = "ValStr1";
            }
            if (!(AlternativeSearch & cboPostSearch))
            {
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
                AlternativeSearch = false;
                SetDropDownList();
            }
        }
        #endregion
    }

    public class dgCboProdGroup : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
            try
            {
                List<EdlDRO.enProduct> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.enProduct oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = oEntity.ProductID.ToString(),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.ProductID.ToString(),
                        ValStr1 = oEntity.Name.ToString(),
                        ValStr2 = oEntity.Detail.ToString(),
                        ValInt3 = oEntity.LaboratoryID,
                        ValStr3 = oEntity.LaboratoryName.ToString(),
                        ValInt4 = oEntity.DrugID,
                        ValStr4 = oEntity.DrugName.ToString(),
                        ValLog0 = oEntity.SNTInf,
                        ValLog1 = oEntity.Serialized,
                        ValLog2 = oEntity.Labelled,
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
            EdlERP.dgEntityGroup obj = (EdlERP.dgEntityGroup)dgParent.Items[dgParent.SelectedIndex];
            obj.EntityName = oEntity.ValStr1.Trim()+" "+ oEntity.ValStr2.Trim();
        }
        #endregion
    }

    public class ccCboRegProducts : ccCboProducts
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnRegs ucParent = Wpf256.ControlsHelper.FindParentcnRegs(this);
            if (ucParent != null)
            {
                EdlDRO.cmProduct oEntity = new EdlDRO.cmProduct();
                BrlDRO.brDocProducts oBrl = new BrlDRO.brDocProducts();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlDRO.cmProduct)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlDRO.cmProduct();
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
}
