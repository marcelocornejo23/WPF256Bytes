using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Acreedores
{
    public class enFacType
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int InvTypeID { get; set; }
        public string AccAcrID { get; set; }
    }

    public class enFacTypeSupp
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsDefault { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public int OrdNum { get; set; }
        public int DecPrice { get; set; }
        public bool DruPrice { get; set; }
        public bool UniPrice { get; set; }
        public bool EnabledPBase { get; set; }
        public bool EnabledDisc1 { get; set; }
        public bool EnabledDisc2 { get; set; }
        public bool EnabledPrice { get; set; }
    }
    public class cdFacType : EdlERP.Deudores.cmFacType
    {
        private int _decprice;
        private bool? _druprice;
        private bool? _uniprice;
        private bool? _enabledpbase;
        private bool? _enableddisc1;
        private bool? _enableddisc2;
        private bool? _enabledprice;

        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool? DruPrice
        {
            get { return _druprice; }
            set { _druprice = value; RaisePropertyChanged("DruPrice"); }
        }
        public bool? UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
        }
        public bool? EnabledPBase
        {
            get { return _enabledpbase; }
            set { _enabledpbase = value; RaisePropertyChanged("EnabledPBase"); }
        }
        public bool? EnabledDisc1
        {
            get { return _enableddisc1; }
            set { _enableddisc1 = value; RaisePropertyChanged("EnabledDisc1"); }
        }
        public bool? EnabledDisc2
        {
            get { return _enableddisc2; }
            set { _enableddisc2 = value; RaisePropertyChanged("EnabledDisc2"); }
        }
        public bool? EnabledPrice
        {
            get { return _enabledprice; }
            set { _enabledprice = value; RaisePropertyChanged("EnabledPrice"); }
        }
    }
}
