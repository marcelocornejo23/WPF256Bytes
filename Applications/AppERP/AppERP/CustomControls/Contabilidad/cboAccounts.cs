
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
    public class ccCboAccounts : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brAccounts oBrl = new BrlERP.brAccounts();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlERP.enAccount> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlERP.enAccount oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdStr = oEntity.AccountID.ToString(),
                                Name = oEntity.Name.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.AccountID.ToString(),
                                ValStr1 = oEntity.Name.ToString(),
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

    public class ccCboAccRep : ccCboAccounts
    {
        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboAccRep));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboAccounts : Wpf256.CustomControls.dgComboMul
    {
        #region SetValueDisplayPath
        public override void SetValueDisplayPath()
        {
            SelectedValuePath = "IdStr";
            DisplayMemberPath = "Name";
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brAccounts oBrl = new BrlERP.brAccounts();
            try
            {
                List<EdlERP.enAccount> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlERP.enAccount oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.AccountID.ToString(),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.AccountID.ToString(),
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
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            try
            {
                EdlERP.Finanzas.dgExpenses obj = (EdlERP.Finanzas.dgExpenses)dgParent.Items[dgParent.SelectedIndex];
                obj.AccountID = oEntity.ValStr0;
                obj.AccountName = oEntity.ValStr1;
            }
            catch { }
        }
        #endregion
    }

    public class dgCboAccountsEntry : Wpf256.CustomControls.dgComboMul
    {
        #region SetValueDisplayPath
        public override void SetValueDisplayPath()
        {
            SelectedValuePath = "IdStr";
            DisplayMemberPath = "Name";
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlERP.brAccounts oBrl = new BrlERP.brAccounts();
            try
            {
                List<EdlERP.enAccount> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                foreach (EdlERP.enAccount oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.AccountID.ToString(),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.AccountID.ToString(),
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
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            try
            {
                EdlERP.dgEntriesDetail obj = (EdlERP.dgEntriesDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.AccountID = oEntity.ValStr0;
                obj.AccountName = oEntity.ValStr1;
            }
            catch { }
        }
        #endregion
    }
}
