using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    public class cmWebSNT : Edl256.cmProc
    {
        #region Collections
        public Edl256.FullObservableCollection<Edl256.dgProcTypes> ProcTypes = new Edl256.FullObservableCollection<Edl256.dgProcTypes>();
        public Edl256.FullObservableCollection<Edl256.dgProcess> Process = new Edl256.FullObservableCollection<Edl256.dgProcess>();
        #endregion

        #region Constructor
        public cmWebSNT()
        {
            Process.CollectionChanged += Process_CollectionChanged;
            ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 0,
                ProcTypeName = "CATALOGO AGENTES GLN",
                Process = false
            });
            ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 1,
                ProcTypeName = "CATALOGO MEDICAMENTOS GTIN",
                Process = false
            });
            ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 2,
                ProcTypeName = "ACTUALIZACION DE STOCK",
                Process = false
            });
            ProcTypes.Add(new Edl256.dgProcTypes()
            {
                ProcTypeID = 3,
                ProcTypeName = "ENVIOS PROPIOS ALERTADOS",
                Process = false
            });
            ProcTypes.Add(new Edl256.dgProcTypes()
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
