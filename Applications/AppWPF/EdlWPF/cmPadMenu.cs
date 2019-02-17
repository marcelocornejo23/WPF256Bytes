using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enPadMenu 
    {
        public int PadID { get; set; }
        public string Name { get; set; }
        public int OrdNum { get; set; }
    }
    public class dgPadMenu : Edl256.dgRow
    {
        public int PadID { get; set; }
        public string Icon { get; set; }
        public int OrdNum { get; set; }

        #region Validation Unique
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                RaisePropertyChanged("Name");
                RaisePropertyChanged("UniqueID");
            }
        }

        public override string UniqueID
        {
            get
            {
                return Name;
            }
        }
        #endregion

        #region Validation IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch(ColumnName)
            {
                case "Name":
                    if(string.IsNullOrEmpty(Name))
                        ErrorMsg= "LA DESCRIPCION NO PUEDE QUEDAR VACIA";
                    break;
                case "Icon":
                    if (string.IsNullOrEmpty(Icon))
                        ErrorMsg = "DEBE ESPECIFICAR EL NOMBRE DEL ICONO";
                    break;
            }
            return ErrorMsg;
        }

        public override StringBuilder CompareColumns(StringBuilder error)
        {
            //// apply object level validation rules
            //if (StartTime.CompareTo(EndTime) > 0)
            //{
            //    error.Append((error.Length != 0 ? ", " : "") +
            //                  "EndTime must be after StartTime");
            //}
            return error;
        }
        #endregion
    }
}
