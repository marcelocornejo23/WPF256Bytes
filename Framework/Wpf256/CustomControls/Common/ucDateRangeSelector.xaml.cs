using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public partial class ucDateRangeSelector : UserControl
    {
        public bcDatePicker dtp;
        public Edl256.cmDateRange objCal;
        public Edl256.cmDateRange objDat;
        public ucDateRangeSelector()
        {
            DataContext = new Edl256.cmDateRange();
            InitializeComponent();
            objDat = (Edl256.cmDateRange)DataContext;
        }

        #region IniCalendar_SelectedDateChanged
        private void IniCalendar_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IniCalendar.SelectedDate.HasValue)
            {
                objDat.DateIni = IniCalendar.SelectedDate.Value;
                objCal.DateIni=objDat.DateIni;
                dtp.SelectedDate=objDat.DateIni;
            }
        }
        #endregion

        #region EndCalendar_SelectedDateChanged
        private void EndCalendar_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EndCalendar.SelectedDate.HasValue)
            {
                objDat.DateEnd = EndCalendar.SelectedDate.Value;
                //if (objDat.DateEnd < objDat.DateIni)
                //{
                //    CustomControls.TaskDialog.ShowWarning("EL VALOR FINAL, DEBE SER MAYOR AL VALOR INICIAL");
                //    objDat.DateEnd = objDat.DateIni;
                //}
                objCal.DateEnd = objDat.DateEnd;
            }
        }
        #endregion

        #region DateIni_ValueChanged
        private void DateIni_ValueChanged(object sender, RoutedEventArgs e)
        {
            IniCalendar.SelectedDate = objDat.DateIni;
            IniCalendar.DisplayDate = objDat.DateIni;
        }
        #endregion

        #region DateEnd_ValueChanged
        private void DateEnd_ValueChanged(object sender, RoutedEventArgs e)
        {
            EndCalendar.SelectedDate = objDat.DateEnd;
            EndCalendar.DisplayDate = objDat.DateEnd;
        }
        #endregion

        #region DateEnd_LostFocus
        private void DateEnd_LostFocus(object sender, RoutedEventArgs e)
        {
            //if (objDat.DateEnd < objDat.DateIni)
            //{
            //    CustomControls.TaskDialog.ShowWarning("EL VALOR FINAL, DEBE SER MAYOR AL VALOR INICIAL");
            //    objDat.DateEnd = objDat.DateIni;
            //}
            //EndCalendar.SelectedDate = objDat.DateEnd;
            //EndCalendar.DisplayDate = objDat.DateEnd;
        }
        #endregion
    }
}
