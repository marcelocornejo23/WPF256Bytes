using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enPaymentMethod
    public class enPaymentMethod
    {
        public int PayMethID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmPaymentMethod
    public class cmPaymentMethod : Edl256.cmCRUD
    {
        private int _paymethid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
     }
    #endregion
}
