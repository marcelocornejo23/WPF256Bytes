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
                List<EdlERP.enBank> oEntities = oBrl.GetList();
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
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID,3),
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
    public class dgCboBanks : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.brBanks oBrl = new BrlERP.brBanks();
            try
            {
                List<EdlERP.enBank> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enBank oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.BankID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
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
}
