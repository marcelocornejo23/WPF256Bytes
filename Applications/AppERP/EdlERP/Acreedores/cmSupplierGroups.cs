using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region cmCrudSupplierGroup
    public class cmCrudSupplierGroup : cmCrudEntityGroup
    {
        public Edl256.FullObservableCollection<dgEntityGroup> Cities = new Edl256.FullObservableCollection<dgEntityGroup>();

        public cmCrudSupplierGroup()
        {
            Cities.CollectionChanged += Cities_CollectionChanged;
        }

        private void Cities_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }

        #region SetDetail
        public override void SetDetail()
        {
            base.SetDetail();
            //Detail.AddRange(Cities.Where(x => x.Include != null));
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            base.ResetList();
            if (Cities != null) Cities.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Cities.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
