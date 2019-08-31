using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmCrudProductGroup
    public class cmCrudProductGroup : EdlERP.cmEntityGroup
    {
        public Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory> Laboratories = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory>();
        public Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug> Drugs = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug>();
        public Edl256.FullObservableCollection<EdlDRO.dgProductType> ProductTypes = new Edl256.FullObservableCollection<EdlDRO.dgProductType>();
        public Edl256.FullObservableCollection<EdlDRO.dgConservationTemp> ConservationTemps = new Edl256.FullObservableCollection<EdlDRO.dgConservationTemp>();
        public Edl256.FullObservableCollection<EdlERP.dgAmountGroup> AmountGroups = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();

        #region ResetList
        public override void ResetList()
        {
            if (Laboratories != null) Laboratories.Clear();
            if (Drugs != null) Drugs.Clear();
            if (ProductTypes != null) ProductTypes.Clear();
            if (ConservationTemps != null) ConservationTemps.Clear();
            if (AmountGroups != null) AmountGroups.Clear();
        }
        #endregion
    }
    #endregion
}
