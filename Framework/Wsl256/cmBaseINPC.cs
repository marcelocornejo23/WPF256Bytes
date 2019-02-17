using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wsl256
{
    #region cmBaseINPC
    public abstract class cmBaseINPC : INotifyPropertyChanged, ICloneable
    {
        #region Implementacion INotifyPropertyChanged
        protected void RaisePropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;

            if (handler != null)
            {
                handler(this,
                        new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Implementacion ICloneable
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        #endregion
    }
    #endregion
}
