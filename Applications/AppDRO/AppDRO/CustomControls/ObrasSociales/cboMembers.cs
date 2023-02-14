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

namespace AppDRO
{
    public class ccCboMembers : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.ObrasSociales.brMembers oBrl = new BrlDRO.ObrasSociales.brMembers();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.ObrasSociales.enMember> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.ObrasSociales.enMember oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.MemberID,
                                Name = oEntity.Name.ToString(),
                                ValStr0 = oEntity.MembCode.ToString(),
                                Active = oEntity.Active,
                            }); ;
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
