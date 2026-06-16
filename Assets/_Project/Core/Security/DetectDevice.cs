using System.IO;
using UnityEngine;

namespace BlackFace.Libraries.Modules.Security
{
    /// <summary>
    /// Kiểm tra thiết bị đã root hoặc giả lập
    /// </summary>
    public class DetectDevice : MonoBehaviour
    {
        public static string GetData()
        {
            string result = "";
            if (Application.platform == RuntimePlatform.Android)
            {
                var osBuild = new AndroidJavaClass("android.os.Build");
                string brand = osBuild.GetStatic<string>("BRAND");
                string fingerPrint = osBuild.GetStatic<string>("FINGERPRINT");
                string model = osBuild.GetStatic<string>("MODEL");
                string menufacturer = osBuild.GetStatic<string>("MANUFACTURER");
                string device = osBuild.GetStatic<string>("DEVICE");
                string product = osBuild.GetStatic<string>("PRODUCT");

                result += Application.installerName;
                result += "/";
                result += Application.installMode.ToString();
                result += "/";
                result += Application.buildGUID;
                result += "/";
                result += "Genuine :" + Application.genuine;
                result += "/";
                result += "Rooted : " + IsRooted();
                result += "/";
                result += "Emulator : " + IsEmulator();
                result += "/";
                result += "Model: " + model;
                result += "/";
                result += "Menufacturer : " + menufacturer;
                result += "/";
                result += "Device : " + device;
                result += "/";
                result += "Fingerprint : " + fingerPrint;
                result += "/";
                result += "Product : " + product;
            }
            else
            {
                result += Application.installerName;
                result += "/";
                result += Application.installMode.ToString();
                result += "/";
                result += Application.buildGUID;
                result += "/";
                result += "Genuine :" + Application.genuine;
                result += "/";
            }

            return result;
        }

        public static bool IsRooted()
        {
            bool isRoot = false;
            if (Application.platform == RuntimePlatform.Android)
            {
                if (IsRootedPrivate("/system/bin/su"))
                    isRoot = true;
                if (IsRootedPrivate("/system/xbin/su"))
                    isRoot = true;
                if (IsRootedPrivate("/system/app/SuperUser.apk"))
                    isRoot = true;
                if (IsRootedPrivate("/data/data/com.noshufou.android.su"))
                    isRoot = true;
                if (IsRootedPrivate("/sbin/su"))
                    isRoot = true;
            }
            return isRoot;
        }

        public static bool IsRootedPrivate(string path)
        {
            return File.Exists(path);
        }

        public static bool IsEmulator()
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                AndroidJavaClass osBuild;
                osBuild = new AndroidJavaClass("android.os.Build");
                string fingerPrint = osBuild.GetStatic<string>("FINGERPRINT");
                string model = osBuild.GetStatic<string>("MODEL");
                string menufacturer = osBuild.GetStatic<string>("MANUFACTURER");
                string brand = osBuild.GetStatic<string>("BRAND");
                string device = osBuild.GetStatic<string>("DEVICE");
                string product = osBuild.GetStatic<string>("PRODUCT");

                return fingerPrint.Contains("generic")
                    || fingerPrint.Contains("unknown")
                    || model.Contains("google_sdk")
                    || model.Contains("Emulator")
                    || model.Contains("Android SDK built for x86")
                    || menufacturer.Contains("Genymotion")
                    || (brand.Contains("generic") && device.Contains("generic"))
                    || product.Equals("google_sdk")
                    || product.Equals("unknown");
            }

            return Application.platform == RuntimePlatform.OSXEditor;
        }
    }
}