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
using System.Windows.Media.Converters;
using Wpf256.CustomControls;

namespace AppDRO
{
    public class ccCboProducts : Wpf256.CustomControls.ccLblComboMul
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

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
                        int LaboratoryID = 0;
                        List<EdlDRO.enProduct> oEntities = oBrl.GetList(LaboratoryID,
                            val.SearchText, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enProduct oEntity in oEntities.OrderBy(x => x.Name).ThenBy(x => x.Detail))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.ProductID,
                                Name = oEntity.Description.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.ProductID.ToString(),
                                ValStr1 = oEntity.Name.ToString(),
                                ValStr2 = oEntity.Detail.ToString(),
                                ValStr3 = oEntity.HType.ToString(),
                                ValStr4 = oEntity.LaboratoryName.ToString(),
                                ValStr5 = oEntity.DrugName.ToString()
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

    public class dgCboProducts : Wpf256.CustomControls.dgComboMul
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
            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
            try
            {
                int LaboratoryID = 0;
                Edl256.cmDocs objDoc=(Edl256.cmDocs)ucParent._oEntContext;
                switch(objDoc.DocTyp)
                {
                    case "FC":
                        break;
                    default:
                        EdlDRO.cmDroDocs entDro = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                        LaboratoryID = entDro.LaboratoryID;
                        break;  
                }
                List<EdlDRO.enProduct> oEntities = oBrl.GetList(LaboratoryID, SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ThenBy(x => x.Detail).ToList();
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
                        ValStrh = oEntity.Detail,
                        ValInt3 = oEntity.HTypeID,
                        ValStr3 = oEntity.HType.ToString(),
                        ValStr4 = oEntity.CTempLet.ToString(),
                        ValStr5 = oEntity.SNTLet.ToString(),
                        ValStr6 = oEntity.PscLet.ToString(),
                        ValStr7 = oEntity.EstLet.ToString(),
                        ValInt4 = oEntity.LaboratoryID,
                        ValStr8 = oEntity.LaboratoryName.ToString(),
                        ValInt5 = oEntity.DrugID,
                        ValStr9 = oEntity.DrugName.ToString(),
                        ValInt6 = oEntity.CTempID,
                        ValStra = oEntity.CTempName.ToString(),
                        ValStrb = oEntity.CTempNote.ToString(),
                        ValStrc = oEntity.Gtin.ToString(),
                        ValStrd = oEntity.BarCode.ToString(),
                        ValStre = oEntity.Troquel.ToString(),
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled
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
                this.contador = this.contador + 1;
                if (this.contador > 1)
                {
                    int a = 1;
                }
                EdlDRO.dgProductDetail obj = (EdlDRO.dgProductDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.ProductName = oEntity.ValStr1;
                // mostraba el titulo presentacion y despues detail
                obj.Detail = oEntity.ValStrh;
                obj.HTypeID = oEntity.ValInt3;
                obj.LaboratoryID = oEntity.ValInt4;
                obj.LaboratoryName = oEntity.ValStr8;
                obj.DrugID = oEntity.ValInt5;
                obj.DrugName = oEntity.ValStr9;
                obj.CTempID = oEntity.ValInt6;
                obj.CTempName = oEntity.ValStra;
                obj.CTempNote = oEntity.ValStrb;
                obj.Gtin = oEntity.ValStrc;
                obj.BarCode = oEntity.ValStrd;
                obj.Troquel = oEntity.ValStre;
                obj.SNTInf = oEntity.ValLog0;
                obj.Serialized = oEntity.ValLog1;
                obj.Labelled = oEntity.ValLog2;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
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
                int LaboratoryID = 0;
                List<EdlDRO.enProduct> oEntities = oBrl.GetList(LaboratoryID,
                    SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ThenBy(x => x.Detail).ToList();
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
            obj.EntityName = oEntity.ValStr1.Trim() + " " + oEntity.ValStr2.Trim();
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

    public class ccCboProdClips : Wpf256.CustomControls.ccLblComboMul
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.Estadisticas.brRepSProducts oBrl = new BrlDRO.Estadisticas.brRepSProducts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        int LaboratoryID = 0;
                        List<EdlDRO.enProduct> oEntities = oBrl.GetProdClips(LaboratoryID,
                            val.SearchText, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enProduct oEntity in oEntities.OrderBy(x => x.Name).ThenBy(x => x.Detail))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.ProductID,
                                Name = oEntity.Description.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.ProductID.ToString(),
                                ValStr1 = oEntity.Name.ToString(),
                                ValStr2 = oEntity.LaboratoryName.ToString(),
                                ValStr3 = oEntity.DrugName.ToString()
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
}
