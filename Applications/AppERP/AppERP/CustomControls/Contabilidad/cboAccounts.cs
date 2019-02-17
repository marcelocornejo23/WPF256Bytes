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
                List<EdlERP.enAccount> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enAccount oEntity in oEntities.OrderBy(x => x.AccountID))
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

    #region dgCboAccounts
    public class dgCboAccounts : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.brAccounts oBrl = new BrlERP.brAccounts();
            try
            {
                List<EdlERP.enAccount> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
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
    }
    #endregion
}
