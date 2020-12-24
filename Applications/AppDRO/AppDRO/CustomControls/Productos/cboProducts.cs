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
                        int StockID = 0;
                        int LaboratoryID = 0;
                        int DrugID = 0;
                        List<EdlDRO.enProduct> oEntities = oBrl.GetList(StockID, LaboratoryID, DrugID,
                            val.SearchText, Wpf256.bcApplication._UserLog);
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
                BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
                try
                {
                    EdlDRO.cmDroDocs ent = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                    int StockID = ent.StockID == 0 ? 1 : ent.StockID;
                    int LaboratoryID = ent.LaboratoryID;
                    int DrugID = 0;
                    List<EdlDRO.enProduct> oEntities = oBrl.GetList(StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                    foreach (EdlDRO.enProduct oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = oEntity.ProductID.ToString(),
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                            ValStr1 = oEntity.Name.ToString(),
                            ValStr2 = oEntity.Detail.ToString(),
                            ValInt3 = oEntity.HTypeID,
                            ValStr3 = oEntity.HType.ToString(),
                            ValInt4 = oEntity.LaboratoryID,
                            ValStr4 = oEntity.LaboratoryName.ToString(),
                            ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"),6),
                            ValInt5 = oEntity.QtySRes,
                            ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"),6),
                            ValInt6 = oEntity.QtySSeg,
                            ValStr7 = oEntity.Note,
                            ValStr8 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"),6),
                            ValInt8 = oEntity.QtyDisp,
                            ValInt9 = oEntity.DrugID,
                            ValStr9 = oEntity.DrugName.ToString(),
                            ValInta = oEntity.CTypeID,
                            ValStra = oEntity.CTypeName.ToString(),
                            ValIntb = oEntity.STypeID,
                            ValStrb = oEntity.STypeName.ToString(),
                            ValIntc = oEntity.HTypeID,
                            ValStrc = oEntity.HTypeName.ToString(),
                            ValInt0 = oEntity.CTempID,
                            ValStrd = oEntity.CTempName.ToString(),
                            ValStre = oEntity.CTempNote.ToString(),
                            ValStrf = oEntity.BarCode.ToString(),
                            ValStrg = oEntity.Troquel.ToString(),
                            ValStrh = oEntity.Gtin.ToString(),
                            ValStri = oEntity.Power.ToString(),
                            ValLog0 = oEntity.SNTInf,
                            ValLog1 = oEntity.Serialized,
                            ValLog2 = oEntity.Labelled,
                            ValIntd = oEntity.Units,
                            ValInte = oEntity.MUnitID,
                            ValIntf = oEntity.DosageID,
                            Flag = oEntity.Flag.ToString()
                        }); ; ;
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
            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
            try
            {
                EdlDRO.cmDroDocs ent = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                int StockID = ent.StockID == 0 ? 1 : ent.StockID;
                int LaboratoryID = ent.LaboratoryID;
                SearchText = "";
                EdlDRO.dgProductDetail obj = (EdlDRO.dgProductDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
                if (KeyPostSearch == Key.Multiply)
                    oEntities = oBrl.GetList(StockID, LaboratoryID, obj.DrugID, SearchText, Wpf256.bcApplication._UserLog);

                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                _oItems.Clear();
                foreach (EdlDRO.enProduct oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = oEntity.ProductID.ToString(),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        ValStr1 = oEntity.Name.ToString(),
                        ValStr2 = oEntity.Detail.ToString(),
                        ValInt3 = oEntity.HTypeID,
                        ValStr3 = oEntity.HType.ToString(),
                        ValInt4 = oEntity.LaboratoryID,
                        ValStr4 = oEntity.LaboratoryName.ToString(),
                        ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"), 6),
                        ValInt5 = oEntity.QtySRes,
                        ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"), 6),
                        ValInt6 = oEntity.QtySSeg,
                        ValStr7 = oEntity.Note,
                        ValStr8 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"), 6),
                        ValInt8 = oEntity.QtyDisp,
                        ValInt9 = oEntity.DrugID,
                        ValStr9 = oEntity.DrugName.ToString(),
                        ValInta = oEntity.CTypeID,
                        ValStra = oEntity.CTypeName.ToString(),
                        ValIntb = oEntity.STypeID,
                        ValStrb = oEntity.STypeName.ToString(),
                        ValIntc = oEntity.HTypeID,
                        ValStrc = oEntity.HTypeName.ToString(),
                        ValInt0 = oEntity.CTempID,
                        ValStrd = oEntity.CTempName.ToString(),
                        ValStre = oEntity.CTempNote.ToString(),
                        ValStrf = oEntity.BarCode.ToString(),
                        ValStrg = oEntity.Troquel.ToString(),
                        ValStrh = oEntity.Gtin.ToString(),
                        ValLog0 = oEntity.SNTInf,
                        ValLog1 = oEntity.Serialized,
                        ValLog2 = oEntity.Labelled,
                        ValIntd = oEntity.Units,
                        Flag = oEntity.Flag.ToString()
                    }); ; ;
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
            EdlDRO.dgProductDetail obj = (EdlDRO.dgProductDetail)dgParent.Items[dgParent.SelectedIndex];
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
                obj.ProductName = oEntity.ValStr1;
                obj.Detail = oEntity.ValStr2;
                obj.HTypeID = oEntity.ValInt3;
                obj.Note = oEntity.ValStr3;
                obj.LaboratoryID = oEntity.ValInt4;
                obj.LaboratoryName = oEntity.ValStr4;
                obj.DrugID = oEntity.ValInt9;
                obj.DrugName = oEntity.ValStr9;
                obj.CTypeID = oEntity.ValInta;
                obj.CTypeName = oEntity.ValStra;
                obj.STypeID = oEntity.ValIntb;
                obj.STypeName = oEntity.ValStrb;
                obj.CTempID = oEntity.ValInt0;
                obj.CTempName = oEntity.ValStrd;
                obj.CTempNote = oEntity.ValStre;
                obj.BarCode = oEntity.ValStrf;
                obj.Troquel = oEntity.ValStrg;
                obj.Gtin = oEntity.ValStrh;
                obj.SNTInf = oEntity.ValLog0;
                obj.Serialized = oEntity.ValLog1;
                obj.Labelled = oEntity.ValLog2;
                obj.QtyDisp = oEntity.ValInt9;
                obj.Units = oEntity.ValIntd;
                obj.Power = oEntity.ValStri;
                obj.MUnitID = oEntity.ValInte;
                obj.DosageID = oEntity.ValIntf;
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
                int StockID = 0;
                int LaboratoryID = 0;
                int DrugID = 0;
                List<EdlDRO.enProduct> oEntities = oBrl.GetList(StockID, LaboratoryID, DrugID, 
                    SearchText, Wpf256.bcApplication._UserLog);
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
