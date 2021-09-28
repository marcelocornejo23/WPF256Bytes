using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows;
using System.Globalization;

namespace Wpf256
{
    #region DateConverter
    public class DateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (BaseHelper.ConvertToDD_MM_YY(value) == "")
            {
                return "";
            }
            return BaseHelper.ConvertToDD_MM_YY(value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return BaseHelper.ConvertToDD_MM_YY(value);
        }

        //public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        //{
        //    if (value != null && value is DateTime && (DateTime)value < new DateTime(2, 1, 1))
        //    {
        //        return string.Empty;
        //    }
        //    else
        //        return value;
        //}
        //public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        //{
        //    throw new NotImplementedException();
        //}
    }
    #endregion

    #region DateTimeConverter
    public class DateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (BaseHelper.ConvertToDD_MM_YY_HH_MM_SS(value) == "")
            {
                return "";
            }
            return BaseHelper.ConvertToDD_MM_YY_HH_MM_SS(value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return BaseHelper.ConvertToDD_MM_YY_HH_MM_SS(value);
        }
    }
    #endregion

    #region CaseConverter
    public class CaseConverter : IValueConverter
    {
        public CharacterCasing Case { get; set; }

        public CaseConverter()
        {
            Case = CharacterCasing.Upper;
        }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var str = value as string;
            if (str != null)
            {
                switch (Case)
                {
                    case CharacterCasing.Lower:
                        return str.ToLower();
                    case CharacterCasing.Normal:
                        return str;
                    case CharacterCasing.Upper:
                        return str.ToUpper();
                    default:
                        return str;
                }
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    #endregion

    #region BoolColorConverter
    public class BoolColorConverter : IValueConverter
    {
        public System.Windows.Media.Color TrueColor { get; set; }
        public System.Windows.Media.Color FalseColor { get; set; }
        public bool Invert { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var v = (bool)value;
            if (Invert) v = !v;
            if (v)
                return new System.Windows.Media.SolidColorBrush(TrueColor);
            else
                return new System.Windows.Media.SolidColorBrush(FalseColor);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    #endregion

    #region IntColorConverter
    public class IntColorConverter : IValueConverter
    {
        public System.Windows.Media.Color ZeroColor { get; set; }
        public System.Windows.Media.Color OneColor { get; set; }
        public System.Windows.Media.Color TwoColor { get; set; }
        public bool Invert { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch((int)value)
            {
                case 1:
                    return new System.Windows.Media.SolidColorBrush(OneColor);
                case 2:
                    return new System.Windows.Media.SolidColorBrush(TwoColor);
                default:
                    return new System.Windows.Media.SolidColorBrush(ZeroColor);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    #endregion


    #region ColorForegroundToBooleanConverter
    public class ColorForegroundToBooleanConverter : IValueConverter
    {
        #region IValueConverter Members
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (System.Windows.Media.SolidColorBrush)value == System.Windows.Media.Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.Black;
        }
        #endregion
    }
    #endregion

    #region ColorBackgroundToBooleanConverter
    public class ColorBackgroundToBooleanConverter : IValueConverter
    {
        #region IValueConverter Members
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (System.Windows.Media.SolidColorBrush)value == System.Windows.Media.Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.White;
        }
        #endregion
    }
    #endregion

    #region VisbilityToBooleanConverter
    public class VisbilityToBooleanConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (Visibility)value == Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }

        #endregion
    }
    #endregion
}
