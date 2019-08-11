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
    public class ccCboBankCtaCte : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brBankAccounts oBrl = new BrlERP.brBankAccounts();
            try
            {
                List<EdlERP.enBankAccount> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enBankAccount oEntity in oEntities.Where(x => x.BTypeID == 1).OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.BankID,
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

    public class ccCboBankCtaRep : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brBankAccounts oBrl = new BrlERP.brBankAccounts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enBankAccount> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.BankID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.BankID, 3),
                            ValStr1 = y.Name,
                            ValStr2 = y.Currency,
                            ValStr3 = y.BTypeName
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
    public class ccCboBankAccounts : Wpf256.CustomControls.ccLblComboMul
    {
        #region UpdList
        public void UpdList(int EntityID)
        {
            BrlERP.brBankAccounts oBrl = new BrlERP.brBankAccounts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SearchText = EntityID.ToString();
                    val.SearchByID = true;
                    val._oItems.Clear();
                    List<EdlERP.enBankAccount> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                    val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                    {
                        IdInt = y.BankID,
                        Name = y.Name.ToString(),
                        Active = y.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(y.BankID, 3),
                        ValStr1 = y.Name,
                        ValStr2 = y.BTypeName,
                        ValStr3 = y.CurrencyName,
                        ValInt1 = y.CurrencyID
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
            BrlERP.brBankAccounts oBrl = new BrlERP.brBankAccounts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enBankAccount> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.BankID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.BankID, 3),
                            ValStr1 = y.Name,
                            ValStr2 = y.BTypeName,
                            ValStr3 = y.CurrencyName,
                            ValInt1 = y.CurrencyID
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

    public class ccCboDocBankAccounts : ccCboBankAccounts
    {
        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                EdlERP.cmBankAccount oEntity = new EdlERP.cmBankAccount();
                BrlERP.brDocBankAccounts oBrl = new BrlERP.brDocBankAccounts();
                try
                {
                    Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                    string value = val.SelectedValue == null || val.SelectedIndex == -1 ? "" : val.SelectedValue.ToString();
                    value = value == "0" || value == "Edl256.edComboBox" ? "" : value.Trim();
                    if (value != "")
                        oEntity = (EdlERP.cmBankAccount)oBrl.GetData(value, Wpf256.bcApplication._UserLog);
                    else
                        oEntity = new EdlERP.cmBankAccount();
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
    public class dgCboBankCheckP : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBankCheckP));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brBankCheckP oBrl = new BrlERP.brBankCheckP();
            try
            {
                List<EdlERP.cmBankCheck> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.CityName).ToList();
                foreach (EdlERP.cmBankCheck oEntity in SortedList)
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
                        ValInt1 = oEntity.CityID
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
            EdlERP.Finanzas.dgChecPBook obj = (EdlERP.Finanzas.dgChecPBook)dgParent.Items[dgParent.SelectedIndex];
            obj.BankID = (int)oEntity.IdInt;
            obj.BankName = oEntity.ValStr1;
            obj.CityID = (int)oEntity.ValInt1;
            obj.ProvinceID = oEntity.ValStr3;
            obj.CityName = oEntity.ValStr4;
            obj.Currency = oEntity.ValStr5;
            obj.AccountID = oEntity.ValStr6;
            obj.AccountName = oEntity.ValStr7;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboBankTransP : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBankTransP));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brBankTransP oBrl = new BrlERP.brBankTransP();
            try
            {
                List<EdlERP.cmBankCheck> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.CityName).ToList();
                foreach (EdlERP.cmBankCheck oEntity in SortedList)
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
                        ValInt1 = oEntity.CityID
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
            EdlERP.Finanzas.dgTranPBook obj = (EdlERP.Finanzas.dgTranPBook)dgParent.Items[dgParent.SelectedIndex];
            obj.BankID = (int)oEntity.IdInt;
            obj.BankName = oEntity.ValStr1;
            obj.Currency = oEntity.ValStr5;
            obj.AccountID = oEntity.ValStr6;
            obj.AccountName = oEntity.ValStr7;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboBankTransT : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBankTransT));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brBankTransT oBrl = new BrlERP.brBankTransT();
            try
            {
                cboMaxItemsCollection = 1000;
                List<EdlERP.enBankTrans> oEntities = oBrl.GetList(SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Amount).ToList();
                foreach (EdlERP.enBankTrans oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TBankID,
                        Name = oEntity.BankName.ToString(),
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                        ValStr1 = oEntity.BankName.ToString(),
                        ValStr2 = oEntity.TTypeName.ToString(),
                        ValStr3 = oEntity.BankDate.ToString("dd/MM/yy"),
                        ValStr4 = oEntity.Amount.ToString("#,###,###,###.00;;#"),
                        ValStr5 = oEntity.Note.ToString(),
                        ValStr6 = oEntity.Received.ToString(),
                        ValStr7 = oEntity.Currency.ToString(),
                        ValStr8 = oEntity.AccountID.ToString(),
                        ValStr9 = oEntity.AccountName.ToString(),
                        ValInt0 = oEntity.BankID,
                        ValInt1 = oEntity.TTypeID,
                        ValDec1 = oEntity.Amount,
                        ValDte1 = oEntity.BankDate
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
            if (dgParent.SelectedIndex >= 0)
            {
                EdlERP.Finanzas.dgTranTBook obj = (EdlERP.Finanzas.dgTranTBook)dgParent.Items[dgParent.SelectedIndex];
                obj.TBankID = (int)oEntity.IdInt;
                obj.BankID = oEntity.ValInt0;
                obj.BankName = oEntity.ValStr1;
                obj.TTypeID = oEntity.ValInt1;
                obj.TTypeName = oEntity.ValStr2;
                obj.Note = oEntity.ValStr5;
                obj.Received = oEntity.ValStr6;
                obj.Currency = oEntity.ValStr7;
                obj.AccountID = oEntity.ValStr8;
                obj.AccountName = oEntity.ValStr9;
                obj.BankDate = oEntity.ValDte1;
                obj.Amount = oEntity.ValDec1;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
        }
        #endregion
    }
}
