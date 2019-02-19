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
                List<EdlERP.enBankAccount> oEntities = oBrl.GetList();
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

    public class ccCboBankAccounts : Wpf256.CustomControls.ccLblComboMul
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
                    if (val.SearchText != null)
                    {
                        List<EdlERP.enBankAccount> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, 0, Wpf256.bcApplication._UserLog);
                        val._oItems.AddRange(oEntities.OrderBy(x => x.Name).Select(y => new Edl256.edComboBox
                        {
                            IdInt = y.BankID,
                            Name = y.Name.ToString(),
                            Active = y.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(y.BankID, 3),
                            ValStr1 = y.Name,
                            ValStr2 = y.BTypeName,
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

    public class dgCboBankAccounts : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.brBankAccounts oBrl = new BrlERP.brBankAccounts();
            try
            {
                int BEntityID = 1; // SOLO BUSCA BANCOS CON CUENTAS CORRIENTE
                List<EdlERP.enBankAccount> oEntities = oBrl.GetList(SearchText, SearchByID, BEntityID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enBankAccount oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.BankID,
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.BankID, 3),
                        ValStr1 = oEntity.Name.ToString(),
                        ValStr2 = oEntity.CityName.ToString(),
                        ValStr3 = oEntity.ProvinceID.ToString(),
                        ValStr4 = oEntity.CurrencyID.ToString(),
                        ValStr5 = oEntity.AccountID.ToString(),
                        ValStr6 = oEntity.AccPDebID.ToString(),
                        ValStr7 = oEntity.AccPCreID.ToString(),
                        ValStr8 = oEntity.AccPTraID.ToString(),
                        ValInt1 = oEntity.Hsa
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
