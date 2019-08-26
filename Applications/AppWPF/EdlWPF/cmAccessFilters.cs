using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enAccessFilter
    {
        public int AccessFilterID { get; set; }
        public string Name { get; set; }
    }
    public class dgAccessFilter : Edl256.dgRow
    {
        public int AccessFilterID { get; set; }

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
            }
            return ErrorMsg;
        }
        #endregion
    }
}
