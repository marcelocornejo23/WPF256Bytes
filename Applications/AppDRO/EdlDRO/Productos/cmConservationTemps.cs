using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enConservationTemp
    public class enConservationTemp
    {
        public int CTempID { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
    }
    #endregion

    #region cmConservationTemp

    public class cmConservationTemp : Edl256.cmCRUD
    {
        private int _ctempid;
        private string _name;
        private string _note;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
    }
    #endregion

    #region dgConservationTemp
    public class dgConservationTemp : Edl256.dgRowCrud
    {
        private int _ctempid;
        private string _ctempname;
        private bool _include;
        private bool _exclude;

        #region Properties
        public string CTempName
        {
            get { return _ctempname; }
            set { _ctempname = value; RaisePropertyChanged("CTempName"); }
        }
        public bool Include
        {
            get { return _include; }
            set { _include = value; RaisePropertyChanged("Include"); }
        }
        public bool Exclude
        {
            get { return _exclude; }
            set { _exclude = value; RaisePropertyChanged("Exclude"); }
        }
        #endregion

        #region Validation Unique
        public int CTempID
        {
            get { return _ctempid; }
            set
            {
                _ctempid = value;
                RaisePropertyChanged("CTempID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CTempID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CTempID":
                    if (CTempID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL LABORATORIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
