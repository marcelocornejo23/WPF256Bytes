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
    public class ccCboCash : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public void UpdList(int EntityID)
        {
            BrlERP.brCash oBrl = new BrlERP.brCash();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlERP.enCash> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.CashID,
                        Name = y.Name.ToString(),
                        Active = y.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.CashID, 3),
                        ValStr1 = y.Name,
                        ValStr2 = y.CurrencyName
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
            BrlERP.brCash oBrl = new BrlERP.brCash();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enCash> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.CashID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.CashID, 3),
                            ValStr1 = y.Name,
                            ValStr2 = y.CurrencyName
                        }).ToList());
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

    public class ccCboDocCash : ccCboCash
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                EdlERP.cmCash oEntity = new EdlERP.cmCash();
                BrlERP.brDocCash oBrl = new BrlERP.brDocCash();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlERP.cmCash)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlERP.cmCash();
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

    public class ccCboCashRep : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brCash oBrl = new BrlERP.brCash();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enCash> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.CashID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.CashID, 3),
                            ValStr1 = y.Name,
                            ValStr2 = y.Currency,
                            ValStr3 = y.CurrencyName
                        }).ToList());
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
