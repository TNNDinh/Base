using Assets.Scripts._4.CORE.Frameworks;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts._4.CORE.Modules.UpdateManager
{
    public class UpdateManager : Singleton<UpdateManager>
    {
        #region Fields

        private static HashSet<IUpdateManager> _table = new HashSet<IUpdateManager>();

        #endregion

        #region Methods

        public void Register(IUpdateManager obj)
        {
            if (obj != null)
                _table.Add(obj);
        }

        public void Unregister(IUpdateManager obj)
        {
            if (obj != null)
                _table.Remove(obj);
        }

        private void OnDisable()
        {
            _table = new();
        }

        private void Update()
        {
            //var e = _table.GetEnumerator(); //avoid gc by calling GetEnumerator and iterating manually
            //while (e.MoveNext())
            //{
            //    e.Current.UpdateMe();
            //}

            //var list = _table.ToList();
            //foreach (var s in _table.ToList())
            //{
            //    s.UpdateMe();
            //}

            foreach (var item in _table.ToArray())
                item.UpdateMe();
        }

        #endregion
    }
}