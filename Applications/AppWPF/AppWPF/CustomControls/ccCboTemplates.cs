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
    public class dgCboTemplates : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brTemplates oBrl = new BrlWPF.brTemplates();
            try
            {
                List<EdlWPF.enTemplate> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.TemplateID).ToList();
                foreach (EdlWPF.enTemplate oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TemplateID,
                        Name = oEntity.Name.ToString(),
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
