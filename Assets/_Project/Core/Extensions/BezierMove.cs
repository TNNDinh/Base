using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Assets.Scripts._4.CORE.Extensions
{
    /// <summary>
    /// Di chuyển theo vòng cung từ A -> B
    /// </summary>
    public class BezierMove : MonoBehaviour
    {
        public void MoveBySpeed(Vector2 startPoint, Vector2 endPoint, float speed = 20, Action success = null,
            bool isUI = false, bool isRandom = false, bool isRotateToward = false, float heightCustom = 0,
            float percentActive = 0f, UnityAction percentAction = null)
        {
            Vector2 direction = (endPoint - startPoint).normalized;
            float distance = Vector2.Distance(startPoint, endPoint);
            var height = heightCustom != 0 ? heightCustom : (distance / (isRandom ? Random.Range(-2, 2f) : 2f));
            var controlPoint = startPoint + direction * distance * 0.5f + Vector2.up * height;
            var _timeToFire = distance / speed;

            StartCoroutine(CalculateBezierPoint(startPoint,
                controlPoint, endPoint, _timeToFire, success, isUI, isRotateToward, percentActive, percentAction));
        }

        public void MoveByTime(Vector2 startPoint, Vector2 endPoint, float time = .2f, Action success = null,
            bool isUI = false, bool isRandom = false, bool isRotateToward = false, float heightCustom = 0,
            float percentActive = 0f, UnityAction percentAction = null)
        {
            Vector2 direction = (endPoint - startPoint).normalized;
            float distance = Vector2.Distance(startPoint, endPoint);
            var height =heightCustom != 0 ? heightCustom : (distance / (isRandom ? Random.Range(-2, 2f) : 2f));
            var controlPoint = startPoint + direction * distance * 0.5f + Vector2.up * height;

            StartCoroutine(CalculateBezierPointByTime(startPoint,
                controlPoint, endPoint, time, success, isUI, isRotateToward, percentActive, percentAction));
        }

        /// <summary>
        /// Di chuyển theo tốc độ
        /// </summary>
        /// <param name="p0"></param>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="_timeToFire"></param>
        /// <param name="success"></param>
        /// <returns></returns>
        private IEnumerator CalculateBezierPoint(Vector2 p0, Vector2 p1, Vector2 p2,
            float _timeToFire,
            Action success, bool isUI = false, bool rotateToward = false, float percentActive = 0f,
            UnityAction percentAction = null)
        {
            bool isActivePercenAction = false;
            float startTime = Time.time; // Thời gian bắt đầu di chuyển
            var rect = transform.GetComponent<RectTransform>();
            while (Time.time - startTime < _timeToFire)
            {
                float t = (Time.time - startTime) / _timeToFire;
                var pos = CalculatorPos(p0, p1, p2, t);
                if (isUI)
                {
                    rect.localPosition = pos;
                }
                else
                {
                    transform.position = pos;
                }

                //Kích hoạt sự kiện khi di chuyển được ? %
                if (percentActive != 0 && !isActivePercenAction &&
                    ((Time.time - startTime) / _timeToFire >= percentActive))
                {
                    percentAction?.Invoke();
                    isActivePercenAction = true;
                }

                if (rotateToward)
                {
                    Vector2 arrowDirection =
                        CalculatorPos(p0, p1, p2, t + 0.01f) - pos;
                    float angle = Mathf.Atan2(arrowDirection.y, arrowDirection.x) * Mathf.Rad2Deg;
                    // var targetPos = pos + (pos - (Vector2)transform.position).normalized;
                    // float angle = Mathf.Atan2(targetPos.y - transform.position.y, targetPos.x - transform.position.x) *
                    //               Mathf.Rad2Deg;
                    transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                }

                yield return new WaitForEndOfFrame();
            }

            success?.Invoke();
        }

        /// <summary>
        /// Di chuyển theo thời gian
        /// </summary>
        /// <param name="p0"></param>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="totalTime"></param>
        /// <param name="success"></param>
        /// <returns></returns>
        private IEnumerator CalculateBezierPointByTime(Vector2 p0, Vector2 p1, Vector2 p2, float totalTime,
            Action success, bool isUI = false, bool rotateToward = false, float percentActive = 0f,
            UnityAction percentAction = null)
        {
            bool isActivePercenAction = false;
            float startTime = Time.time;
            var rect = transform.GetComponent<RectTransform>();
            while (Time.time - startTime < totalTime)
            {
                // Tính tỷ lệ hoàn thành 
                float t = (Time.time - startTime) / totalTime;

                // Giới hạn t trong khoảng 0-1
                t = Mathf.Clamp01(t);
                var pos = CalculatorPos(p0, p1, p2, t);
                if (isUI)
                {
                    rect.localPosition = pos;
                }
                else
                {
                    transform.position = pos;
                }

                //Kích hoạt sự kiện khi di chuyển được ? %
                if (percentActive != 0 && !isActivePercenAction &&
                    ((Time.time - startTime) / totalTime >= percentActive))
                {
                    percentAction?.Invoke();
                    isActivePercenAction = true;
                }

                if (rotateToward)
                {
                    Vector2 arrowDirection =
                        CalculatorPos(p0, p1, p2, t + 0.01f) - pos;
                    float angle = Mathf.Atan2(arrowDirection.y, arrowDirection.x) * Mathf.Rad2Deg;
                    // var targetPos = pos + (pos - (Vector2)transform.position).normalized;
                    // float angle = Mathf.Atan2(targetPos.y - transform.position.y, targetPos.x - transform.position.x) *
                    //               Mathf.Rad2Deg;
                    transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                }

                yield return new WaitForEndOfFrame();
            }

            success?.Invoke();
        }

        private Vector2 CalculatorPos(Vector2 p0, Vector2 p1, Vector2 p2, float tParam)
        {
            float u = 1f - tParam;
            float tt = tParam * tParam;
            float uu = u * u;
            var pos = (uu * p0) + (2f * u * tParam * p1) + (tt * p2);
            return pos;
        }
    }
}