using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmCrudProductGroup
    public class cmCrudProductGroup : EdlERP.cmCrudEntityGroup
    {
        public Edl256.FullObservableCollection<EdlERP.dgEntityGroup> Laboratories = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();
        public Edl256.FullObservableCollection<EdlERP.dgEntityGroup> Drugs = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();

        public cmCrudProductGroup()
        {
            Laboratories.CollectionChanged += Laboratories_CollectionChanged;
            Laboratories.CollectionChanged += Drugs_CollectionChanged;
        }

        private void Laboratories_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }
        private void Drugs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }

        #region SetDetail
        public override void SetDetail()
        {
            base.SetDetail();
            Detail.AddRange(Laboratories.Where(x => x.Include != null));
            Detail.AddRange(Drugs.Where(x => x.Include != null));
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            base.ResetList();
            if (Laboratories != null) Laboratories.Clear();
            if (Drugs != null) Drugs.Clear();
        }
        #endregion
    }
    #endregion
}
