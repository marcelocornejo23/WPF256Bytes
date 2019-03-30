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
    public class ccCboCashs : Wpf256.CustomControls.ccLblComboMul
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
                        ValStr3 = y.CurrencyName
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

    public class ccCboDocCashs : ccCboCashs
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
    public class dgCboBankCheckT : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBankCheckT));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brBankCheckT oBrl = new BrlERP.brBankCheckT();
            try
            {
                List<EdlERP.enBankCheck> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.CityName).ToList();
                foreach (EdlERP.enBankCheck oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.BankID,
                        Name = oEntity.BankName.ToString(),
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                        ValStr1 = oEntity.BankName.ToString(),
                        ValStr2 = oEntity.PostalCode.ToString(),
                        ValStr3 = oEntity.ProvinceID.ToString(),
                        ValStr4 = oEntity.CityName.ToString(),
                        ValStr5 = oEntity.Currency.ToString(),
                        ValStr6 = oEntity.AccountID.ToString(),
                        ValStr7 = oEntity.AccountName.ToString(),
                        ValInt1 = oEntity.CityID,
                        ValInt2 = oEntity.CurrencyID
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
            EdlERP.Finanzas.dgChecTBook obj = (EdlERP.Finanzas.dgChecTBook)dgParent.Items[dgParent.SelectedIndex];
            obj.BankID = (int)oEntity.IdInt;
            obj.BankName = oEntity.ValStr1;
            obj.CityID = (int)oEntity.ValInt1;
            obj.ProvinceID = oEntity.ValStr3;
            obj.CityName = oEntity.ValStr4;
            obj.Currency = oEntity.ValStr5;
            obj.AccountID = oEntity.ValStr6;
            obj.AccountName = oEntity.ValStr7;
            obj.CurrencyID = oEntity.ValInt2;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
