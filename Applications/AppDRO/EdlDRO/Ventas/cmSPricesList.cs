using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enSPriceList
    {
        public int PListID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int PListTypeID { get; set; }
        public string PListTypeName { get; set; }
        public int DaysDue { get; set; }
        public decimal PerUtiMin { get; set; }
        public decimal PerUtiMis { get; set; }
        public decimal PerUtiSug { get; set; }
        public decimal PerUtiAdj { get; set; }
        public decimal PerHosMin { get; set; }
        public decimal PerHosMis { get; set; }
        public decimal PerHosSug { get; set; }
        public decimal PerHosAdj { get; set; }
        public decimal DesctoTro { get; set; }
        public decimal DesctoHos { get; set; }
        public int LOferID { get; set; }
        public int Codigo { get; set; }
    }

    public class cmSPriceList : Edl256.cmCRUD
    {
        private int _plistid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _plisttypeid;
        private string _plisttypename;
        private int _baslistid;
        private int _daysdue;
        private decimal _perutimis;
        private decimal _perutimin;
        private decimal _perutisug;
        private decimal _perutiadj;
        private int _loferid;
        private decimal _perhosmis;
        private decimal _perhosmin;
        private decimal _perhossug;
        private decimal _perhosadj;
        private decimal _desctotro;
        private decimal _desctohos;
        private int _codigo;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID");}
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
        public int PListTypeID
        {
            get { return _plisttypeid; }
            set { _plisttypeid = value; RaisePropertyChanged("PListTypeID"); }
        }
        public int BasListID
        {
            get { return _baslistid; }
            set { _baslistid = value; RaisePropertyChanged("BasListID"); }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
        }
        public decimal PerUtiMis
        {
            get { return _perutimis; }
            set { _perutimis = value; RaisePropertyChanged("PerUtiMis"); }
        }
        public decimal PerUtiMin
        {
            get { return _perutimin; }
            set { _perutimin = value; RaisePropertyChanged("PerUtiMin"); }
        }
        public decimal PerUtiSug
        {
            get { return _perutisug; }
            set { _perutisug = value; RaisePropertyChanged("PerUtiSug"); }
        }
        public decimal PerUtiAdj
        {
            get { return _perutiadj; }
            set { _perutiadj = value; RaisePropertyChanged("PerUtiAdj"); }
        }
        public decimal DesctoTro
        {
            get { return _desctotro; }
            set { _desctotro = value; RaisePropertyChanged("DesctoTro"); }
        }
        public int LOferID
        {
            get { return _loferid; }
            set { _loferid = value; RaisePropertyChanged("LOferID"); }
        }
        public decimal PerHosMis
        {
            get { return _perhosmis; }
            set { _perhosmis = value; RaisePropertyChanged("PerHosMis"); }
        }
        public decimal PerHosMin
        {
            get { return _perhosmin; }
            set { _perhosmin = value; RaisePropertyChanged("PerHosMin"); }
        }
        public decimal PerHosSug
        {
            get { return _perhossug; }
            set { _perhossug = value; RaisePropertyChanged("PerHosSug"); }
        }
        public decimal PerHosAdj
        {
            get { return _perhosadj; }
            set { _perhosadj = value; RaisePropertyChanged("PerHosAdj"); }
        }
        public decimal DesctoHos
        {
            get { return _desctohos; }
            set { _desctohos = value; RaisePropertyChanged("DesctoHos"); }
        }
        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; RaisePropertyChanged("Codigo");
                RaisePropertyChanged("Orden");
            }
        }
        public string PListTypeName
        {
            get { return _plisttypename; }
            set { _plisttypename = value; RaisePropertyChanged("PListTypeName"); }
        }

        public string Orden
        {
            get
            {
               return Codigo>0?"X":"";
            }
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
    }
}
