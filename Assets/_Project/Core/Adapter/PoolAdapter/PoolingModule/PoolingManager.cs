using Assets.Scripts._4.CORE.Frameworks;
using Assets.Scripts._4.CORE.Modules.PoolingModule;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackFace.Libraries.Modules.Pooling
{
    /// <summary>
    /// Quản lý toàn bộ các object pooling
    /// </summary>
    public class PoolingManager : Singleton<PoolingManager>
    {
        #region Fields

        /// <summary>
        /// xoá parent khi return pool 
        /// </summary>
        private bool _removeParentWhenReturnPool = false;

        private bool _allowReturnPool = true;

        /// <summary>
        /// New pooling cached object
        /// </summary>
        private Dictionary<string, Queue<GameObject>> _pools = new();

        /// <summary>
        /// Cache object with controller
        /// </summary>
        //private Dictionary<GameObject, Queue<object>> _poolsT = new();
        private Dictionary<string, Queue<object>> _poolsT = new();

        /// <summary>
        /// Vị trí mặc định khi khởi tạo các object
        /// </summary>
        private Vector3 _defaultPos = new Vector3(-999999, -999999, 0);

        #endregion

        #region Functions normal

        /// <summary>
        /// Khởi tạo trước số lượng
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="number"></param>
        /// <param name="quater"></param>
        /// <param name="parent"></param>
        public void PreInit(GameObject obj, int number, Quaternion quater, Transform parent = null)
        {
            _pools.Add(obj.name, new());

            for (var i = 0; i < number; i++)
            {
                var objInstantiate = Instantiate(obj, _defaultPos, quater, parent);
                objInstantiate.name = obj.name;
                objInstantiate.SetActive(false);
                objInstantiate.transform.rotation = quater;
                if (parent != null)
                    objInstantiate.transform.SetParent(parent);

                objInstantiate.AddComponent<PoolingComponent>().ReturnPool += () => ReturnPool(obj, objInstantiate);
                ReturnPool(obj, objInstantiate, true);
            }
        }

        /// <summary>
        /// Tạo data khi chưa có
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos"></param>
        /// <param name="quater"></param>
        /// <param name="parent"></param>
        /// <param name="isShowObject"></param>
        /// <returns></returns>
        private GameObject InitData(GameObject obj, Vector3 pos, Quaternion quater, Transform parent = null,
            bool isShowObject = true)
        {
            var objInstantiate = Instantiate(obj, pos, quater, parent);
            objInstantiate.name = obj.name;
            objInstantiate.SetActive(isShowObject);
            objInstantiate.transform.position = pos;
            objInstantiate.transform.rotation = quater;
            if (parent != null)
                objInstantiate.transform.SetParent(parent);
            var poolingData = objInstantiate.GetComponent<PoolingComponent>();

            if (poolingData == null)
            {
                poolingData = objInstantiate.AddComponent<PoolingComponent>();
                poolingData.ReturnPool += () => ReturnPool(obj, objInstantiate);
                poolingData.Remove += () => { RemoveObject(obj); };
            }
            else
            {
                poolingData.ReturnPool = () => ReturnPool(obj, objInstantiate);
                poolingData.Remove += () => { RemoveObject(obj); };
            }

            return objInstantiate;
        }

        /// <summary>
        /// Show object
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos">vị trí show</param>
        /// <param name="quater">trục xoay</param>
        /// <param name="parent">tranform cha</param>
        /// <param name="isShowObject">show object luôn hay ko</param>
        /// <returns></returns>
        public GameObject Show(GameObject obj, Vector3 pos, Quaternion quater, Transform parent = null,
            bool isShowObject = true)
        {
            if (_pools.GetValueOrDefault(obj.name) == null)
            {
                _pools.Add(obj.name, new Queue<GameObject>());
            }

            if (_pools[obj.name].Any())
            {
                var objInPool = _pools[obj.name].Dequeue();
                if (objInPool != null)
                {
                    objInPool.transform.position = pos;
                    objInPool.transform.rotation = quater;
                    objInPool.SetActive(true);
                    if (parent != null)
                        objInPool.transform.SetParent(parent);
                    return objInPool;
                }
            }

            return InitData(obj, pos, quater, parent, isShowObject);
        }

        /// <summary>
        /// Show object
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos">vị trí show</param>
        /// <param name="parent">tranform cha</param>
        /// <param name="isShowObject">show object luôn hay ko</param>
        /// <returns></returns>
        public GameObject Show(GameObject obj, Vector3 pos, Transform parent = null, bool isShowObject = true)
        {
            return Show(obj, pos, Quaternion.identity, parent, isShowObject);
        }

        /// <summary>
        /// Return to pool
        /// </summary>
        /// <param name="mainObject"></param>
        /// <param name="obj"></param>
        public void ReturnPool(GameObject mainObject, GameObject obj, bool forceReturn = false)
        {
            if (_allowReturnPool || forceReturn)
            {
                _pools[mainObject.name]?.Enqueue(obj);
            }

            if (_removeParentWhenReturnPool)
            {
                obj.transform.parent = null;
            }
        }

        #endregion

        #region Functions for T

        /// <summary>
        /// Khởi tạo trước số lượng
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="number"></param>
        /// <param name="quater"></param>
        /// <param name="parent"></param>
        public void PreInit<T>(GameObject obj, int number, Quaternion quater, Transform parent = null)
        {
            if (_poolsT.ContainsKey(obj.name))
            {
                return;
            }
            _poolsT.Add(obj.name, new());

            for (var i = 0; i < number; i++)
            {
                var objInstantiate = Instantiate(obj, _defaultPos, quater, parent);
                objInstantiate.name = obj.name;
                objInstantiate.SetActive(false);
                objInstantiate.transform.rotation = quater;
                if (parent != null)
                    objInstantiate.transform.SetParent(parent);

                var controller = objInstantiate.GetComponent<T>();

                var result = new PoolingDataModel<T>()
                {
                    GObject = objInstantiate,
                    Controller = controller,
                };

                var poolingData = objInstantiate.AddComponent<PoolingComponent>();
                poolingData.ReturnPool += () => ReturnPool(obj, result);
                poolingData.Remove += () => { RemoveObject(obj); };

                ReturnPool<T>(obj, result, true);
            }
        }

        /// <summary>
        /// Tạo data khi chưa có
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos"></param>
        /// <param name="quater"></param>
        /// <param name="parent"></param>
        /// <param name="isShowObject"></param>
        /// <returns></returns>
        private T InitData<T>(GameObject obj, Vector3 pos, Quaternion quater, Transform parent = null,
            bool isShowObject = true, bool isUI = false)
        {
            var objInstantiate = Instantiate(obj, pos, quater, parent);
            objInstantiate.name = obj.name;
            objInstantiate.SetActive(isShowObject);
            if (isUI)
            {
                objInstantiate.GetComponent<RectTransform>().localPosition = pos;
            }
            else
            {
                objInstantiate.transform.position = pos;
            }

            objInstantiate.transform.rotation = quater;
            if (parent != null)
                objInstantiate.transform.SetParent(parent);

            var controller = objInstantiate.GetComponent<T>();

            var result = new PoolingDataModel<T>()
            {
                GObject = objInstantiate,
                Controller = controller,
            };

            var poolingData = objInstantiate.AddComponent<PoolingComponent>();
            poolingData.ReturnPool += () => ReturnPool(obj, result);
            poolingData.Remove += () => { RemoveObject(obj); };

            return controller;
        }

        /// <summary>
        /// Show object
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos">vị trí show</param>
        /// <param name="quater">trục xoay</param>
        /// <param name="parent">tranform cha</param>
        /// <param name="isShowObject">show object luôn hay ko</param>
        /// <returns></returns>
        public T Show<T>(GameObject obj, Vector3 pos, Quaternion quater, Transform parent = null,
            bool isShowObject = true, bool isUI = false)
        {
            if (_poolsT.GetValueOrDefault(obj.name) == null)
            {
                _poolsT.Add(obj.name, new());
            }

            if (_poolsT[obj.name].Any())
            {
                var objInPool = (PoolingDataModel<T>)_poolsT[obj.name].Dequeue();
                objInPool.GObject.SetActive(isShowObject);
                if (isUI)
                {
                    objInPool.GObject.GetComponent<RectTransform>().localPosition = pos;
                }
                else
                {
                    objInPool.GObject.transform.position = pos;
                }

                objInPool.GObject.transform.rotation = quater;
                if (parent != null)
                    objInPool.GObject.transform.SetParent(parent);
                objInPool.IsNewCreate = false;
                return objInPool.Controller;
            }

            return InitData<T>(obj, pos, Quaternion.identity, parent, isShowObject, isUI);
        }

        /// <summary>
        /// Show object
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="pos">vị trí show</param>
        /// <param name="parent">tranform cha</param>
        /// <param name="isShowObject">show object luôn hay ko</param>
        /// <returns></returns>
        public T Show<T>(GameObject obj, Vector3 pos, Transform parent = null, bool isShowObject = true,
            bool isUI = false)

        {
            return Show<T>(obj, pos, Quaternion.identity, parent, isShowObject, isUI);
        }

        public T Show<T>(GameObject obj, Transform parent = null, bool isShowObject = true, bool isUI = false)

        {
            return Show<T>(obj, Vector3.zero, Quaternion.identity, parent, isShowObject, isUI);
        }

        private PoolingDataModel<T> InitDataWithModel<T>(GameObject obj, Vector3 pos, Quaternion quater,
            Transform parent = null, bool isShowObject = true)
        {
            var objInstantiate = Instantiate(obj, pos, quater, parent);
            objInstantiate.name = obj.name;
            objInstantiate.SetActive(isShowObject);
            objInstantiate.transform.position = pos;
            objInstantiate.transform.rotation = quater;
            if (parent != null)
                objInstantiate.transform.SetParent(parent);

            var controller = objInstantiate.GetComponent<T>();
            var poolingData = objInstantiate.GetComponent<PoolingComponent>();

            var result = new PoolingDataModel<T>()
            {
                GObject = objInstantiate,
                Controller = controller,
                IsNewCreate = true,
            };


            if (poolingData == null)
            {
                poolingData = objInstantiate.AddComponent<PoolingComponent>();
                poolingData.ReturnPool += () => ReturnPool(obj, result);
                poolingData.Remove += () => { RemoveObject(obj); };
            }
            else
            {
                poolingData.ReturnPool = () => ReturnPool(obj, result);
                poolingData.Remove += () => { RemoveObject(obj); };
            }

            return result;
        }

        public PoolingDataModel<T> ShowWithModel<T>(GameObject obj, Vector3 pos, Quaternion quater,
            Transform parent = null, bool isShowObject = true)
        {
            if (_poolsT.GetValueOrDefault(obj.name) == null)
            {
                _poolsT.Add(obj.name, new());
            }

            if (_poolsT[obj.name].Any())
            {
                var objInPool = (PoolingDataModel<T>)_poolsT[obj.name].Dequeue();
                objInPool.GObject.SetActive(isShowObject);
                objInPool.GObject.transform.position = pos;
                objInPool.GObject.transform.rotation = quater;
                if (parent != null)
                    objInPool.GObject.transform.SetParent(parent);
                objInPool.IsNewCreate = false;
                return objInPool;
            }

            return InitDataWithModel<T>(obj, pos, Quaternion.identity, parent, isShowObject);
        }

        public PoolingDataModel<T> ShowWithModel<T>(GameObject obj, Vector3 pos, Transform parent = null,
            bool isShowObject = true)
        {
            return ShowWithModel<T>(obj, pos, Quaternion.identity, parent, isShowObject);
        }

        /// <summary>
        /// Return to pool
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mainObject"></param>
        /// <param name="data"></param>
        public void ReturnPool<T>(GameObject mainObject, PoolingDataModel<T> data, bool forceReturn = false)
        {
            if (_allowReturnPool || forceReturn)
            {
                // Tạo pool nếu chưa có
                if (!_poolsT.ContainsKey(mainObject.name))
                    _poolsT[mainObject.name] = new();

                _poolsT[mainObject.name].Enqueue(data);
            }

            if (_removeParentWhenReturnPool)
                data.GObject.transform.parent = null;
        }


        public void ClearPool<T>(GameObject obj)
        {
            if (_poolsT.ContainsKey(obj.name))
                _poolsT.Remove(obj.name);
        }

        public void ClearPool(GameObject obj)
        {
            if (_pools.ContainsKey(obj.name))
                _pools.Remove(obj.name);
            if (_poolsT.ContainsKey(obj.name))
                _poolsT.Remove(obj.name);
        }

        public void ClearPool(string objName)
        {
            if (_pools.ContainsKey(objName))
                _pools.Remove(objName);
            if (_poolsT.ContainsKey(objName))
                _poolsT.Remove(objName);
        }

        /// <summary>
        /// Remove object khỏi pool (overload đơn giản)
        /// </summary>
        public void RemoveObject(GameObject obj)
        {
            // Xóa toàn bộ pool của prefab này
            if (_pools.ContainsKey(obj.name))
            {
                _pools.Remove(obj.name);
            }

            if (_poolsT.ContainsKey(obj.name))
            {
                _poolsT.Remove(obj.name);
            }
        }

        #endregion

        #region Functions for T not in Pool

        public static T Instantiate<T>(GameObject obj, Transform parent = null, bool isShowObject = true)
        {
            var objInstantiate = Instantiate(obj, Vector3.zero, Quaternion.identity, parent);
            objInstantiate.name = obj.name;
            objInstantiate.SetActive(isShowObject);
            if (parent != null)
                objInstantiate.transform.SetParent(parent);
            return objInstantiate.GetComponent<T>();
        }

        public static T Instantiate<T>(GameObject obj, Vector3 pos, Transform parent = null, bool isShowObject = true,
            bool isUI = false)
        {
            var objInstantiate = Instantiate(obj, pos, Quaternion.identity, parent);
            objInstantiate.name = obj.name;
            objInstantiate.SetActive(isShowObject);
            if (parent != null)
                objInstantiate.transform.SetParent(parent);

            if (isUI)
            {
                objInstantiate.GetComponent<RectTransform>().localPosition = pos;
            }

            return objInstantiate.GetComponent<T>();
        }

        #endregion

        #region General functions

        /// <summary>
        /// Clear toàn bộ pool khi chuyển scene
        /// </summary>
        /// <param name="scene"></param>
        /// <param name="mode"></param>
        private void OnLoadScene(Scene scene, LoadSceneMode mode)
        {
            _pools.Clear();
            _poolsT.Clear();
        }

        public void ClearCache()
        {
            _allowReturnPool = false;
            _pools.Clear();
            _poolsT.Clear();
        }

        /// <summary>
        /// Gọi sau khi chuyển scene xong
        /// </summary>
        public void EnableReturnPool()
        {
            _allowReturnPool = true;
        }

        private void OnApplicationQuit()
        {
            _allowReturnPool = false;
        }

        #endregion
    }
}