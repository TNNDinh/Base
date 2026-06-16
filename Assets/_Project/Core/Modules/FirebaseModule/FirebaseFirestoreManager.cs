using Assets.Scripts._4.CORE.Extensions;
using Firebase.Extensions;
using Firebase.Firestore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using Random = System.Random;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    public static class FirebaseFirestoreManager
    {
        #region Base

        public static FirestoreStatus WaitingStatus;

        public enum FirestoreStatus
        {
            None,
            Waiting,
            Success,
            Faulted,
        }

        private static FirebaseFirestore db;

        public static void Init()
        {
            db = FirebaseFirestore.DefaultInstance;
        }

        public static FirebaseFirestore Data() => db;

        public static FirebaseFirestore GetSource() => db;

        public static void PurchaseDataVip30Day<T>(this T data, string accountId)
        {
            DocumentReference docRef = db.Collection("Players").Document(accountId).Collection("Vip30Day")
                .Document("Informations");

            docRef.SetAsync(data.ToDictionary()).ContinueWithOnMainThread(task2 => { });
        }

        public static void GetAllDocuments<T>(this List<T> result, string link, UnityAction onSuccess, UnityAction onFailed)
        {
            if (db == null)
            {
                return;
            }

            CollectionReference citiesRef = db.Collection(link);
            citiesRef.GetSnapshotAsync().ContinueWithOnMainThread((events) =>
            {
                if (events.Status != TaskStatus.Faulted)
                {
                    WaitingStatus = FirestoreStatus.Success;
                    foreach (DocumentSnapshot e in events.Result.Documents)
                    {
                        result.Add(e.ConvertTo<T>());
                    }

                    onSuccess?.Invoke();
                }
                else
                {
                    WaitingStatus = FirestoreStatus.Faulted;
                    onFailed?.Invoke();
                }
            });
        }

        public static void GetDocument<T>(this T result, string link, string doc, UnityAction onSuccess, UnityAction onFailed)
        {
            if (db == null)
            {
                return;
            }

            var citiesRef = db.Collection(link).Document(doc);
            citiesRef.GetSnapshotAsync().ContinueWithOnMainThread(x =>
            {
                if (x.Status != TaskStatus.Faulted)
                {
                    WaitingStatus = FirestoreStatus.Success;
                    var a = x.Result;
                    result = a.ConvertTo<T>();

                    onSuccess?.Invoke();
                }
                else
                {
                    WaitingStatus = FirestoreStatus.Faulted;
                    onFailed?.Invoke();
                }
            });
        }

        public static void Test()
        {
            //var user = db.Collection("users").Document("alovelace");

            //user.GetSnapshotAsync().ContinueWithOnMainThread(x =>
            //{
            //    var a = x.Result;
            //    var data = a.ToDictionary();
            //});

            CollectionReference citiesRef = db.Collection("Users");
            Query query = citiesRef.WhereGreaterThan("Born", 1);
            query.GetSnapshotAsync().ContinueWithOnMainThread((querySnapshotTask) =>
            {
                Debug.Log(querySnapshotTask.Result.Documents.Count());
                //foreach (DocumentSnapshot documentSnapshot in querySnapshotTask.Result.Documents)
                //{
                //    Debug.Log(String.Format("Document {0} returned by query Capital=true", documentSnapshot.Id));
                //}
            });

            //    CollectionReference usersRef = db.Collection("users").Document("alovelace");
            //usersRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
            //{
            //    QuerySnapshot snapshot = task.Result;
            //    foreach (DocumentSnapshot document in snapshot.Documents)
            //    {
            //        Debug.Log(String.Format("User: {0}", document.Id));
            //        Dictionary<string, object> documentDictionary = document.ToDictionary();
            //        Debug.Log(String.Format("First: {0}", documentDictionary["First"]));
            //        if (documentDictionary.ContainsKey("Middle"))
            //        {
            //            Debug.Log(String.Format("Middle: {0}", documentDictionary["Middle"]));
            //        }

            //        Debug.Log(String.Format("Last: {0}", documentDictionary["Last"]));
            //        Debug.Log(String.Format("Born: {0}", documentDictionary["Born"]));
            //    }

            //    Debug.Log("Read all data from the users collection.");
            //});

            //for (int i = 0; i < 100000; i++)
            //{
            //    DocumentReference docRef = db.Collection("users").Document(RandomString(6));
            //    Dictionary<string, object> user = new Dictionary<string, object>
            //    {
            //        { "First", RandomString(6) },
            //        { "Middle", RandomString(6) },
            //        { "Born", UnityEngine.Random.Range(1000, 100000) }
            //    };
            //    docRef.SetAsync(user).ContinueWithOnMainThread(task =>
            //    {
            //        Debug.Log(task.Status);
            //    });
            //}
        }

        private static Random random = new Random();

        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        #endregion
    }
}
