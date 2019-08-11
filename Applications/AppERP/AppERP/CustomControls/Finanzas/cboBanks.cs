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
    public class ccCboBanks : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brBanks oBrl = new BrlERP.brBanks();
            try
            {
                List<EdlERP.enBank> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enBank oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.BankID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                            ValStr1 = oEntity.Name.ToString(),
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
                List<EdlERP.cmBankCheck> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.CityName).ToList();
                foreach (EdlERP.cmBankCheck oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.BankCityID,
                        Name = oEntity.BankName.ToString(),
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                        ValStr1 = oEntity.BankName.ToString(),
                        ValStr2 = oEntity.PostalCode.ToString(),
                        ValStr3 = oEntity.ProvinceID.ToString(),
                        ValStr4 = oEntity.CityName.ToString(),
                        ValStr5 = oEntity.Currency.ToString(),
                        ValStr6 = oEntity.AccountID.ToString(),
                        ValStr7 = oEntity.AccountName.ToString(),
                        ValInt1 = oEntity.BankID,
                        ValInt2 = oEntity.CityID,
                        ValInt3 = oEntity.CurrencyID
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
            obj.BankID = (int)oEntity.ValInt1;
            obj.BankName = oEntity.ValStr1;
            obj.CityID = (int)oEntity.ValInt2;
            obj.ProvinceID = oEntity.ValStr3;
            obj.CityName = oEntity.ValStr4;
            obj.Currency = oEntity.ValStr5;
            obj.AccountID = oEntity.ValStr6;
            obj.AccountName = oEntity.ValStr7;
            obj.CurrencyID = oEntity.ValInt3 == 0 ? 1 : oEntity.ValInt3;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboBankCheckD : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBankCheckD));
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
                List<EdlERP.cmBankCheck> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.CityName).ToList();
                foreach (EdlERP.cmBankCheck oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.BankCityID,
                        Name = oEntity.BankName.ToString(),
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                        ValStr1 = oEntity.BankName.ToString(),
                        ValStr2 = oEntity.PostalCode.ToString(),
                        ValStr3 = oEntity.ProvinceID.ToString(),
                        ValStr4 = oEntity.CityName.ToString(),
                        ValStr5 = oEntity.Currency.ToString(),
                        ValStr6 = oEntity.AccountID.ToString(),
                        ValStr7 = oEntity.AccountName.ToString(),
                        ValInt1 = oEntity.BankID,
                        ValInt2 = oEntity.CityID,
                        ValInt3 = oEntity.CurrencyID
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
            EdlERP.Deudores.dgInvDesCheck obj = (EdlERP.Deudores.dgInvDesCheck)dgParent.Items[dgParent.SelectedIndex];
            obj.BankID = (int)oEntity.ValInt1;
            obj.BankName = oEntity.ValStr1;
            obj.CityID = (int)oEntity.ValInt2;
            obj.ProvinceID = oEntity.ValStr3;
            obj.CityName = oEntity.ValStr4;
            obj.CurrencyID = oEntity.ValInt3 == 0 ? 1 : oEntity.ValInt3;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
