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
    public class ccCboSuppliers : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public override void UpdList(int EntityID)
        {
            BrlERP.brSuppliers oBrl = new BrlERP.brSuppliers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlERP.enSupplier> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.SupplierID,
                        Name = y.Name.ToString(),
                        Active = y.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.SupplierID, 5),
                        ValStr1 = y.Name,
                        ValStr2 = y.ProvCode,
                        ValStr3 = y.CityName,
                        ValStr4 = y.Phone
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
            BrlERP.brSuppliers oBrl = new BrlERP.brSuppliers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enSupplier> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlERP.enSupplier oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.SupplierID,
                                Name = oEntity.Name.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.SupplierID, 5),
                                ValStr1 = oEntity.Name,
                                ValStr2 = oEntity.ProvCode,
                                ValStr3 = oEntity.CityName,
                                ValStr4 = oEntity.Phone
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

    public class dgCboSuppliers : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.brSuppliers oBrl = new BrlERP.brSuppliers();
            try
            {
                List<EdlERP.enSupplier> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlERP.enSupplier oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.SupplierID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.SupplierID, 5),
                        ValStr1 = oEntity.Name,
                        ValStr2 = oEntity.ProvCode,
                        ValStr3 = oEntity.CityName,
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
    public class ccCboDocSuppliers : ccCboSuppliers
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                EdlERP.cmSupplier oEntity = new EdlERP.cmSupplier();
                BrlERP.brDocSuppliers oBrl = new BrlERP.brDocSuppliers();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlERP.cmSupplier)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlERP.cmSupplier();
                    Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
                    if (pop != null)
                    {
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(pop))
                        {
                            Edl256.cmDocs obj = (Edl256.cmDocs)ucParent._oEntContext;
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

    public class ccCboRegSuppliers : ccCboSuppliers
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnRegs ucParent = Wpf256.ControlsHelper.FindParentcnRegs(this);
            if (ucParent != null)
            {
                EdlERP.cmSupplier oEntity = new EdlERP.cmSupplier();
                BrlERP.brDocSuppliers oBrl = new BrlERP.brDocSuppliers();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlERP.cmSupplier)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlERP.cmSupplier();
                    Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
                    if (pop != null)
                    {
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(pop))
                        {
                            Edl256.cmDocs obj = (Edl256.cmDocs)ucParent._oEntContext;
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

    public class ccCboRedSuppliers : ccCboSuppliers
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnRegs ucParent = Wpf256.ControlsHelper.FindParentcnRegs(this);
            if (ucParent != null)
            {
                EdlERP.cmSupplier oEntity = new EdlERP.cmSupplier();
                BrlERP.brDocSuppliers oBrl = new BrlERP.brDocSuppliers();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlERP.cmSupplier)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlERP.cmSupplier();
                    Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
                    if (pop != null)
                    {
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(pop))
                        {
                            Edl256.cmDocs obj = (Edl256.cmDocs)ucParent._oEntContext;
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
    public class ccCboSuppPay : Wpf256.CustomControls.ccLblComboBox
    {
        #region UpdList
        public void UpdList(int EntityID, bool UpdList, bool SelItem)
        {
            BrlERP.brSuppliers oBrl = new BrlERP.brSuppliers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    List<EdlERP.enSupplier> oEntities = oBrl.GetList(EntityID.ToString(), val.SearchByID, Wpf256.bcApplication._UserLog);
                    foreach (EdlERP.enSupplier oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.SupplierID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    if (UpdList)
                    {
                        val.UpdList();
                        if (SelItem)
                        {
                            if (val._oItems.Where(x => (bool)x.Active).ToList().Count == 1)
                                val.SelectedIndex = EntityID != 0 ? val.FirstItem : -1;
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
}
