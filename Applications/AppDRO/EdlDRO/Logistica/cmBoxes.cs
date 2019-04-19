using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region dgBoxLabel
    public class dgBoxLabel : Edl256.dgRow
    {
        private int _carrierid;
        private string _carriername;
        private int _packid;
        private int _boxes;
        private bool _print;

        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }
        public bool Print
        {
            get { return _print; }
            set { _print = value; RaisePropertyChanged("Print"); }
        }
    }
    #endregion
    public class enBox
    {
        public int BoxID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmBox : Edl256.cmCRUD
    {
        private int _boxid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _boxtypeid;
        private bool? _cold;
        private int _sizeheight;
        private int _sizelength;
        private int _sizeweight;
        private int _sizewidth;
        private int _productid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BoxID
        {
            get { return _boxid; }
            set { _boxid = value; RaisePropertyChanged("BoxID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public bool? Cold
        {
            get { return _cold; }
            set { _cold = value; RaisePropertyChanged("Cold"); }
        }
        public int BoxTypeID
        {
            get { return _boxtypeid; }
            set { _boxtypeid = value; RaisePropertyChanged("BoxTypeID"); }
        }
        public int SizeHeight
        {
            get { return _sizeheight; }
            set { _sizeheight = value; RaisePropertyChanged("SizeHeight"); }
        }
        public int SizeLength
        {
            get { return _sizelength; }
            set { _sizelength = value; RaisePropertyChanged("SizeLength"); }
        }
        public int SizeWeight
        {
            get { return _sizeweight; }
            set { _sizeweight = value; RaisePropertyChanged("SizeWeight"); }
        }
        public int SizeWidth
        {
            get { return _sizewidth; }
            set { _sizewidth = value; RaisePropertyChanged("SizeWidth"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
    }
}
