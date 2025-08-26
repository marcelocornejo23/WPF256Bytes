using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;
using System.Collections;
using System.Windows.Controls.Primitives;
using System.Collections.Specialized;
using System.Windows.Input;
using System.Globalization;
using Wpf256;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Windows.Markup;

namespace Wpf256.CustomControls
{
    #region bcValidationRule
    [ContentProperty("CheckerIsFormEditingValue")]
    /// CheckerIsFormEditingValue es un proxy que se usa para pasar una Dependency Property 
    /// y poder recibir el parametro que nos indica que el formulario esta en edicion 
    /// (insert o update)
    /// CheckOnlyIsFormEditing por defecto esta en true, por lo tanto solo se aplicara
    /// la validacion si el formulario esta en edicion, si por en cambio esta false
    /// se podra validar aunque se este en modo consulta
    public class bcValidationRule : ValidationRule
    {
        public CheckerIsFormEditingValue CheckerIsFormEditingValue { get; set; }

        private bool _checkonlyisformediting = true;

        public bool CheckOnlyIsFormEditing
        {
            get { return _checkonlyisformediting; }
            set { _checkonlyisformediting = value; }
        }

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value; }
        }

        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            ValidationResult result = new ValidationResult(true, null);
            bool IsFormEditing = true;
            if (CheckerIsFormEditingValue != null)
                IsFormEditing = CheckerIsFormEditingValue.Value;

            if (IsFormEditing || !CheckOnlyIsFormEditing)
            {
                if (ValidError(value))
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("DATOS INVALIDOS", ErrorMessage);
                    result = new ValidationResult(false, this.ErrorMessage);
                }
            }
            return result;
        }

        public virtual Boolean ValidError(object value) { return true; }
    }
    #endregion

    #region StringIsNullOrEmptyValidationRule
    public class StringIsNullOrEmptyValidationRule : bcValidationRule
    {
        public override Boolean ValidError(object value)
        {
            Boolean result = false;
            if (value == null || ((string)value).Trim() == "")
                result = true;
            return result;
        }
    }
    #endregion

    #region NumericIsNullOrZeroValidationRule
    public class NumericIsNullOrZeroValidationRule : bcValidationRule
    {
        public override Boolean ValidError(object value)
        {
            Boolean result = false;
            if (value == null || ((BaseHelper.ConvertToDecimal(value)) == 0))
                result = true;
            return result;
        }
    }
    #endregion

    #region dgRowValidationRule
    public class dgRowValidationRule : ValidationRule
    {
        public dgRowValidationRule()
        {
            ValidationStep = ValidationStep.UpdatedValue;
        }
        public virtual string ValidError(object value) { return ""; }
        public override ValidationResult Validate(object value,
            System.Globalization.CultureInfo cultureInfo)
        {
            string ErrorMsg = ValidError(value);
            if (!String.IsNullOrWhiteSpace(ErrorMsg))
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("ERROR EDITANDO LA GRILLA", ErrorMsg);
                return new ValidationResult(false, ErrorMsg);
            }
            else
                return ValidationResult.ValidResult;
        }
    }
    #endregion

    #region dgIDataErrorRowValidationRule
    public class dgIDataErrorRowValidationRule : ValidationRule
    {
        public dgIDataErrorRowValidationRule()
        {
            ValidationStep = ValidationStep.UpdatedValue;
        }
        public override ValidationResult Validate(object value,
            System.Globalization.CultureInfo cultureInfo)
        {
            BindingGroup group = (BindingGroup)value;
            StringBuilder error = null;
            foreach (var item in group.Items)
            {
                IDataErrorInfo info = item as IDataErrorInfo;
                if (info != null)
                {
                    if (!string.IsNullOrEmpty(info.Error))
                    {
                        if (error == null)
                            error = new StringBuilder();
                        error.Append((error.Length != 0 ? Environment.NewLine : "") + info.Error);
                    }
                }
            }
            if (error != null)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("ERROR EDITANDO LA GRILLA",
                    error.ToString(), "Error Detectado en la Validacion de la Fila");
                return new ValidationResult(false, error.ToString());
            }
            else
            {
                return ValidationResult.ValidResult;
            }
        }
    }
    #endregion

    #region dgUniqueRowValidationRule
    public class dgUniqueRowValidationRule : ValidationRule
    {
        public dgUniqueRowValidationRule(string ErrorMsg = null)
        {
            ValidationStep = ValidationStep.CommittedValue;
            ErrMsg = "ESTA FILA CONTIENE VALORES DUPLICADOS";
            if (!string.IsNullOrEmpty(ErrorMsg) && ErrorMsg != "EXISTEN RENGLONES QUE CONTIENE VALORES DUPLICADOS")
                ErrMsg += Environment.NewLine + ErrorMsg;
        }

        public List<Edl256.dgRow> Collection;
        private string ErrMsg;
        public override ValidationResult Validate(object value,
                    System.Globalization.CultureInfo cultureInfo)
        {
            if (value != null & Collection!=null)
            {
                Collection.Update(x => x.RowEmpty = x.UniqueID.Replace("0", "").Replace("*", "").Trim().Length != 0 ? false: true);
                Edl256.dgRow curValue = new Edl256.dgRow();
                BindingGroup group = (BindingGroup)value;
                foreach (var item in group.Items)
                {
                    IDataErrorInfo info = item as IDataErrorInfo;
                    curValue = (Edl256.dgRow)info;
                    break;
                }
                if (curValue.UniqueID != "")
                {
                    foreach (Edl256.dgRow obj in Collection)
                    {
                        if (curValue.GetHashCode() != obj.GetHashCode() && obj.UniqueID == curValue.UniqueID)
                        {
                            curValue.RowInvalid = true;
                            return new ValidationResult(false, ErrMsg);
                        }
                    }
                }
            }
            return new ValidationResult(true, null);
        }
    }
    #endregion

    #region dgDataRowValidationRule
    public class dgDataRowValidationRule : ValidationRule
    {
        public dgDataRowValidationRule(string ErrorMsg = null)
        {
            ValidationStep = ValidationStep.RawProposedValue;
            ErrMsg = "EXISTEN DATOS INVALIDOS" +
                (string.IsNullOrEmpty(ErrorMsg) ? "" : Environment.NewLine + ErrorMsg);
        }

        public List<Edl256.dgRow> Collection;
        private string ErrMsg;
        public override ValidationResult Validate(object value,
                    System.Globalization.CultureInfo cultureInfo)
        {
            if (value != null)
            {
                Edl256.dgRow curValue = new Edl256.dgRow();
                BindingGroup group = (BindingGroup)value;
                foreach (var item in group.Items)
                {
                    IDataErrorInfo info = item as IDataErrorInfo;
                    curValue = (Edl256.dgRow)info;
                    break;
                }
                if (!curValue.IsValid)
                {
                    return new ValidationResult(false, ErrMsg);
                }
                else
                {
                    return ValidationResult.ValidResult;
                }
            }
            return new ValidationResult(true, null);
        }
    }
    #endregion

    #region EmptyDoubleConverter
    public class EmptyDoubleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || (double)value == default(double))
                return "";

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (String.IsNullOrEmpty(value as string))
                return default(double);

            return double.Parse(value.ToString());
        }
    }
    #endregion

    #region EmptyIntConverter
    public class EmptyIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || (int)value == default(int))
                return "";

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (String.IsNullOrEmpty(value as string))
                return default(int);

            return int.Parse(value.ToString());
        }
    }
    #endregion

    #region EmptyDecimalConverter
    public class EmptyDecimalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || (decimal)value == default(decimal))
                return "";

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (String.IsNullOrEmpty(value as string))
                return default(decimal);

            return decimal.Parse(value.ToString());
        }
    }
    #endregion

    #region CaseUpperConverter
    public class CaseUpperConverter : IValueConverter
    {
        public CharacterCasing Case { get; set; }

        public CaseUpperConverter()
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
            return value.ToString().ToUpper();
        }
    }
    #endregion

    #region CaseLowerConverter
    public class CaseLowerConverter : IValueConverter
    {
        public CharacterCasing Case { get; set; }

        public CaseLowerConverter()
        {
            Case = CharacterCasing.Lower;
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
            return value.ToString().ToLower();
        }
    }
    #endregion

    #region StringDateConverter
    public class StringDateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string toto = BaseHelper.ConvertToDD_MM_YY(value);
            if (BaseHelper.ConvertToDD_MM_YY(value) == "")
            {
                return "";
            }
            return BaseHelper.ConvertToDD_MM_YYYY(value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return BaseHelper.ConvertToDD_MM_YYYY(value);
        }
    }
    #endregion

    #region DataGridRowNumberConverter
    public class DataGridRowNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            DataGridRow row = value as DataGridRow;
            if (row == null)
                throw new InvalidOperationException("This Converter Class Can Only Be Used With DataGridRow Elements.");

            return row.GetIndex() + 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
    #endregion

    #region CheckerIsFormEditingValue
    public class CheckerIsFormEditingValue : DependencyObject
    {
        //Yusuf Tarık Günaydın
        public bool Value
        {
            get { return (bool)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value),
            typeof(bool),
            typeof(CheckerIsFormEditingValue),
            new PropertyMetadata(default(bool), OnValueChanged));

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            CheckerIsFormEditingValue checkerisformeditingValue = (CheckerIsFormEditingValue)d;
            BindingExpressionBase bindingExpressionBase = BindingOperations.GetBindingExpressionBase(checkerisformeditingValue, BindingToTriggerProperty);
            bindingExpressionBase?.UpdateSource();
        }

        public object BindingToTrigger
        {
            get { return GetValue(BindingToTriggerProperty); }
            set { SetValue(BindingToTriggerProperty, value); }
        }
        public static readonly DependencyProperty BindingToTriggerProperty = DependencyProperty.Register(
            nameof(BindingToTrigger),
            typeof(object),
            typeof(CheckerIsFormEditingValue),
            new FrameworkPropertyMetadata(default(object), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
    }
    #endregion

    #region BindingProxy
    public class BindingProxy : Freezable
    {
        protected override Freezable CreateInstanceCore()
        {
            return new BindingProxy();
        }

        public object Data
        {
            get { return GetValue(DataProperty); }
            set { SetValue(DataProperty, value); }
        }
        public static readonly DependencyProperty DataProperty = DependencyProperty.Register(nameof(Data), typeof(object), typeof(BindingProxy), new UIPropertyMetadata(null));
    }
    #endregion

    #region BoolToVisibilityConverter
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b)
                return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility v)
                return v == Visibility.Visible;
            return false;
        }
    }
    #endregion
}
