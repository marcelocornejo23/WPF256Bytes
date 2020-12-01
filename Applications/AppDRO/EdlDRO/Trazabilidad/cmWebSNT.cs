using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgProcess
    public class dgProcess : Edl256.dgRow
    {
        private int _proctypeid;
        private string _proctypename;
        private bool _process;
        private int _registros;
        public int ProcTypeID
        {
            get { return _proctypeid; }
            set { _proctypeid = value; RaisePropertyChanged("ProcTypeID"); }
        }
        public string ProcTypeName
        {
            get { return _proctypename; }
            set { _proctypename = value; RaisePropertyChanged("ProcTypeName"); }
        }
        public int Registros
        {
            get { return _registros; }
            set { _registros = value; RaisePropertyChanged("Registros"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public string Flag { get; set; }
        public string ErrorMsg { get; set; }
    }
    #endregion

    #region dgProcTypes
    public class dgProcTypes : Edl256.dgRow
    {
        private int _proctypeid;
        private string _proctypename;
        private bool _process;
        public int ProcTypeID
        {
            get { return _proctypeid; }
            set { _proctypeid = value; RaisePropertyChanged("ProcTypeID"); }
        }
        public string ProcTypeName
        {
            get { return _proctypename; }
            set { _proctypename = value; RaisePropertyChanged("ProcTypeName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
    }
    #endregion

    public class cmWebSNT : Edl256.cmProc
    {
        #region Collections
        public Edl256.FullObservableCollection<dgProcTypes> ProcTypes = new Edl256.FullObservableCollection<dgProcTypes>();
        public Edl256.FullObservableCollection<dgProcess> Process = new Edl256.FullObservableCollection<dgProcess>();
        #endregion

        #region Constructor
        public cmWebSNT()
        {
            Process.CollectionChanged += Process_CollectionChanged;
            ProcTypes.Add(new dgProcTypes()
            {
                ProcTypeID = 0,
                ProcTypeName = "CATALOGO AGENTES GLN",
                Process = false
            });
            ProcTypes.Add(new dgProcTypes()
            {
                ProcTypeID = 1,
                ProcTypeName = "CATALOGO MEDICAMENTOS GTIN",
                Process = false
            });
            ProcTypes.Add(new dgProcTypes()
            {
                ProcTypeID = 2,
                ProcTypeName = "STOCK",
                Process = false
            });
            ProcTypes.Add(new dgProcTypes()
            {
                ProcTypeID = 3,
                ProcTypeName = "ENVIOS PROPIOS ALERTADOS",
                Process = false
            });
            ProcTypes.Add(new dgProcTypes()
            {
                ProcTypeID = 4,
                ProcTypeName = "TRANSACCIONES NO CONFIRMADAS",
                Process = false
            });
        }
        #endregion

        #region Totales
        private void Process_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("QtyRegistros");
        }
        public int QtyRegistros
        {
            get { return Process.Sum(x => x.Registros); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            //if (Files != null) Files.Clear();
        }
        #endregion
    }
}
