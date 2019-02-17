using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf256.CustomControls
{
    #region ccCboColors
    public class ccCboColors : ComboBox
    {
        public ccCboColors()
        {
            List<Edl256.edComboBox> oEntities = new List<Edl256.edComboBox>();
            Type colors = typeof(System.Drawing.Color);
            PropertyInfo[] colorInfo = colors.GetProperties(BindingFlags.Public |
                BindingFlags.Static);
            foreach (PropertyInfo oEntity in colorInfo)
            {
                Items.Add(new Edl256.edComboBox()
                {
                    Name = oEntity.Name.ToString(),
                });
            }
            SelectedValuePath = "Name";
            DisplayMemberPath = "Name";
        }
    }
    #endregion
}
