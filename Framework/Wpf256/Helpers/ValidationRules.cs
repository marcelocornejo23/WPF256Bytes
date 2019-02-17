using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Wpf256
{
    #region StringRange
    public class StringRangeValidationRule : ValidationRule
    {
        private int _minimumLength = -1;
        private int _maximumLength = -1;
        private string _errorMessage;

        public int MinimumLength
        {
            get { return _minimumLength; }
            set { _minimumLength = value; }
        }

        public int MaximumLength
        {
            get { return _maximumLength; }
            set { _maximumLength = value; }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value; }
        }

        public override ValidationResult Validate(object value,
            CultureInfo cultureInfo)
        {
            ValidationResult result = new ValidationResult(true, null);
            string inputString = (value ?? string.Empty).ToString();
            if (inputString == null)
            {
                inputString = string.Empty;
            }

            if (inputString.Length < this.MinimumLength ||
                   (this.MaximumLength > 0 &&
                    inputString.Length > this.MaximumLength))
            {
                result = new ValidationResult(false, this.ErrorMessage);
            }
            return result;
        }
    }
            //<TextBox Width="200" Margin="5">
            //    <TextBox.Text>
            //        <Binding Path="Address" UpdateSourceTrigger="PropertyChanged">
            //            <Binding.ValidationRules>
            //                <my:StringRangeValidationRule MinimumLength="1" MaximumLength="3" 
            //                            ErrorMessage="Address is required and must be less than 30 letters." />
            //            </Binding.ValidationRules>
            //        </Binding>
            //    </TextBox.Text>
            //</TextBox>
    #endregion

    #region EmailValidationRule
    public class EmailValidationRule : ValidationRule
    {
        private string Message = "Este Formato es Incorrecto, Ingrese una Direccion de Correo Valida";
        Regex Regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", RegexOptions.IgnoreCase);

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (Regex.IsMatch((string)value))
                return ValidationResult.ValidResult;
            else
                return new ValidationResult(false, Message);
        }
    }
    #endregion
}
