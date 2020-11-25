using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enAgentType : Edl256.cmBaseINot
    {
        public int ATypeID { get; set; }
        public string Name { get; set; }
        private bool _compras;
        private bool _ventas;
        public bool Compras
        {
            get { return _compras; }
            set { _compras = value; 
                RaisePropertyChanged("Compras");
                RaisePropertyChanged("OperCompras");
            }
        }
        public bool Ventas
        {
            get { return _ventas; }
            set { _ventas = value; RaisePropertyChanged("Ventas");
                RaisePropertyChanged("OperVentas");
            }
        }
        public string OperCompras
        {
            get { return _compras ? "X" : " "; }
        }
        public string OperVentas
        {
            get { return _ventas ? "X" : " "; }
        }
    }

    public class cmAgentType : Edl256.cmCRUD
    {
        private int _atypeid;
        private string _name;
        private bool? _compras;
        private bool? _ventas;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Compras
        {
            get { return _compras; }
            set { _compras = value; RaisePropertyChanged("Compras"); }
        }
        public bool? Ventas
        {
            get { return _ventas; }
            set { _ventas = value; RaisePropertyChanged("Ventas"); }
        }
    }
}
