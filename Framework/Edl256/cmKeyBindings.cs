using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Edl256
{
    /// <summary>
    /// Clase de coleccion que se utiliza para definir combinaciones de teclas asociadas a texto
    /// que nos facilitan la escritura de frases de uso frecuente, ej: Ctrl+M "Aguante la Lepra"
    /// </summary>
    public class dgKeyBinding : Edl256.dgRow
    {
        private int _userid;
        private string _keygesture;
        private string _writetext;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }

        public string WriteText
        {
            get { return _writetext; }
            set { _writetext = value; RaisePropertyChanged("WriteText"); }
        }

        #region Validation Unique
        public string KeyGesture
        {
            get { return _keygesture; }
            set
            {
                _keygesture = value;
                RaisePropertyChanged("KeyGesture");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return KeyGesture.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "KeyGesture":
                    if (String.IsNullOrEmpty(KeyGesture))
                        ErrorMsg = "DEBE INGRESAR LA COMBINACION DE TECLAS";
                    break;
                case "WriteText":
                    if (String.IsNullOrEmpty(WriteText))
                        ErrorMsg = "EL TEXTO NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
}
