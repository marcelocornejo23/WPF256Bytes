using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel;

namespace WebROS
{
    public class UserValidator : UserNamePasswordValidator
    {
        public override void Validate(string userName, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Usuario y contraseña no pueden estar vacíos.");
            }

            if (!(userName.Equals("igmR0sf4r", StringComparison.InvariantCultureIgnoreCase) && password.Equals("igmP4ssw0rd*963.", StringComparison.InvariantCultureIgnoreCase)))
            {
                throw new FaultException("Usuario desconocido o contraseña incorrecta.");
            }
        }
    }
}