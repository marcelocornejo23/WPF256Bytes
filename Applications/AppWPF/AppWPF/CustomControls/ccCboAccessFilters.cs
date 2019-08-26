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

namespace AppWPF
{
    public class dgCboAccessFilters : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brAccessFilters oBrl = new BrlWPF.brAccessFilters();
            try
            {
                List<EdlWPF.enAccessFilter> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlWPF.enAccessFilter oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.AccessFilterID,
                        Name = oEntity.Name.ToString().ToUpper(),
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
