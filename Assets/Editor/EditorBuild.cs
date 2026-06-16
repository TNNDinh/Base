using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Object = UnityEngine.Object;
// ReSharper disable once CheckNamespace
namespace Assets.Editor
{
    public class EditorBuild
    {
        private static string GetProjectName()
        {
            return Application.productName;
        }

        private static string[] GetScenePaths()
        {
            return (
                from scene in EditorBuildSettings.scenes
                where scene.enabled
                select scene.path
            ).ToArray();
        }

        // [MenuItem("Tools/Report Stage Economy")]
        // private static void PerformReportStageEconomy()
        // {
        //     var prefab = AssetDatabase.LoadAssetAtPath("Assets/Editor/LoadDataHelper.prefab", typeof(GameObject));
        //     if (prefab == null)
        //     {
        //         EditorApplication.Exit(1);
        //     }
        //     else
        //     {
        //         var loadDataHelperPrefab = prefab as GameObject;
        //         if (loadDataHelperPrefab != null)
        //         {
        //             var loadDataHelperScript = loadDataHelperPrefab.GetComponent<LoadDataHelper>();
        //             if (loadDataHelperScript == null)
        //             {
        //                 EditorApplication.Exit(1);
        //             }
        //             
        //             loadDataHelperScript.BuildDataAll(false, false);
        //             loadDataHelperScript.GenerateSummary();
        //             AssetDatabase.SaveAssets();
        //         }
        //         else
        //         {
        //             EditorApplication.Exit(1);
        //         }
        //     }
        // }

        [MenuItem("Project/BuildDataAll")]
        private static void BuildTextDataAndLocalize()
        {
            //PerformLoadDataHelper(Application.identifier == UtilityGame.PremiumBundleId, true);
            PerformLoadDataHelper(false, true);
        }
        
        private static void PerformLoadDataHelper(bool isPremium, bool downloadLanguages)
        {
            // var prefab = new GameObject("LoadDataHelper");
            // var script =  ObjectFactory.AddComponent<LoadDataHelper>(prefab);
            // script.LoadAllDataConfig();
        }

        public static void PerformBuildAndroid()
        {
            var arguments = Environment.GetCommandLineArgs();
            var locationPathName = "";
            var buildVersion = "";
            var bundleVersionCodeStr = "";
            var buildType = "";
            var packageName = "";
            var facebookAppIndex = "";
            var productName = "";
            var scriptingBackend = ScriptingImplementation.IL2CPP;
            for (var i = 0; i < arguments.Length; i++)
            {
                var id = arguments[i];

                if (id.Equals("-out"))
                {
                    locationPathName = arguments[i + 1];
                    Debug.Log("locationPathName: " + locationPathName);
                }
                else 
                if (id.Equals("-buildParams"))
                {
                    var paramsString = arguments[i + 1];
                    if (string.IsNullOrEmpty(paramsString))
                    {
                        continue;
                    }

                    var paramsArray = paramsString.Split(';');
                    foreach (var param in paramsArray)
                    {
                        var paramDetails = param.Split(':');
                        if (paramDetails.Length != 2)
                        {
                            Debug.LogError($"Invalid param{param}");
                        }
                        else
                        {
                            switch (paramDetails[0])
                            {
                                case "packageName":
                                    packageName = paramDetails[1];
                                    Debug.Log("packageName: " + packageName);
                                    break;
                                case "finalBuildVersion":
                                    buildVersion = paramDetails[1];
                                    Debug.Log("buildVersion: " + buildVersion);
                                    break;
                                case "buildType":
                                    buildType = paramDetails[1];
                                    Debug.Log("buildType: " + buildType);
                                    break;
                                case "bundleVersionCode":
                                    bundleVersionCodeStr = paramDetails[1];
                                    Debug.Log("bundleVersionCodeStr: " + bundleVersionCodeStr);
                                    break;
                                case "facebookAppIndex":
                                    facebookAppIndex = paramDetails[1];
                                    Debug.Log("facebookAppIndex: " + facebookAppIndex);
                                    break;
                                case "productName":
                                    productName = paramDetails[1];
                                    Debug.Log("productName: " + productName);
                                    break;
                                case "scriptingBackend":
                                    var value = paramDetails[1];
                                    scriptingBackend =
                                        value == "Mono2x" ? ScriptingImplementation.Mono2x : ScriptingImplementation.IL2CPP;
                                    Debug.Log("scriptingBackend: " + scriptingBackend);
                                    break;
                            }
                        }
                    }
                }
            }

            // var isPremiumVersion = packageName == UtilityGame.PremiumBundleId;
            // PerformLoadDataHelper(isPremiumVersion,false);
            // if (isPremiumVersion)
            // {
            //     OverrideForPremiumVersion();
            // }

            // if (!string.IsNullOrEmpty(locationPathName))
            // {
            //     PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, scriptingBackend);
            //     PlayerSettings.bundleVersion = buildVersion;
            //     int bundleVersionCode;
            //     if (!int.TryParse(bundleVersionCodeStr, out bundleVersionCode))
            //     {
            //         bundleVersionCode = 1;
            //     }
            //
            //     PlayerSettings.Android.bundleVersionCode = bundleVersionCode;
            //     var projectPath = Regex.Replace(Application.dataPath, "/Assets$", string.Empty);
            //     // ReSharper disable StringLiteralTypo
            //     PlayerSettings.Android.keystoreName = $"{projectPath}/keystore/key.keystore";
            //     PlayerSettings.Android.keystorePass = "ezg2022";
            //     PlayerSettings.Android.keyaliasName = "ezgstudio";
            //     PlayerSettings.Android.keyaliasPass = "ezg2022";
            //     
            //     PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, packageName);
            //     var fbSetting = Resources.Load<FacebookSettings>("FacebookSettings");
            //     FacebookSettings.SelectedAppIndex = int.Parse(facebookAppIndex);
            //     ManifestMod.GenerateManifest();
            //     PlayerSettings.productName = productName;
            //     EditorUtility.SetDirty(fbSetting);
            //     AssetDatabase.SaveAssets();
            //     GenerateXmlFromGoogleServicesJson.ForceJsonUpdate();
            //
            //     locationPathName += "\\" + GetProjectName() + ".{0}";
            //     // ReSharper restore StringLiteralTypo
            //     
            //     const BuildTarget buildTarget = BuildTarget.Android;
            //     Debug.Log($"BuildType:{buildType}");
            //     if (buildType == BuildTypeRelease)
            //     {
            //         locationPathName += ".aab";
            //         VerifySymbols(VerifyDefineSymbols, buildTarget);
            //         RemoveDefineSymbols(NotReleaseSymbols, buildTarget);
            //         AddDefineSymbols(ReleaseSymbols, buildTarget);
            //         PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            //         EditorUserBuildSettings.buildAppBundle = true;
            //         EditorUserBuildSettings.androidCreateSymbolsZip = true;
            //         EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            //         EditorUserBuildSettings.androidBuildType = AndroidBuildType.Release;
            //         EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            //     }
            //     else if (buildType == BuildTypeBeta)
            //     {
            //         locationPathName += ".apk";
            //         AddDefineSymbols(BetaSymbols, buildTarget);
            //         EditorUserBuildSettings.buildAppBundle = false;
            //         PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
            //     }
            //     else
            //     {
            //         locationPathName += ".apk";
            //         EditorUserBuildSettings.buildAppBundle = false;
            //         PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
            //     }
            //     
            //     PlayServicesResolver.Resolve();
            //     
            //     var binaryFileName = string.Format(locationPathName, PlayerSettings.bundleVersion);
            //     var error = BuildPipeline.BuildPlayer(GetScenePaths(), binaryFileName, buildTarget,
            //         BuildOptions.CompressWithLz4HC);
            //     Debug.Log("UnityBuildPlayerResult:" + error.summary.result);
            //
            //     if (buildType == BuildTypeRelease)
            //     {
            //         ReverseDefineSymbolsToDefault(ReleaseSymbols, buildTarget, NotReleaseSymbols);
            //     }
            //     else if (buildType == BuildTypeBeta)
            //     {
            //         ReverseDefineSymbolsToDefault(BetaSymbols, buildTarget);
            //     }
            //
            //     EditorApplication.Exit(error.summary.result == BuildResult.Succeeded ? 0 : 1);
            // }
            // else
            // {
            //     EditorApplication.Exit(1);
            // }
        }

        private const string SourceIconFolder = "_SuperKid/Art/Sprites/IconApp/AndroidPremium";
        private const string TargetIconFolder = "_SuperKid/Art/Sprites/IconApp/Android";
        private const string SourceTangleFolder = "premiumTangleFiles";
        private const string TargetTangleFolder = "Plugins/UnityPurchasing/generated";
        private static void OverrideForPremiumVersion()
        {
            var info = new DirectoryInfo(Application.dataPath);
            
            var sourceDirName = Path.Combine(info.FullName, SourceIconFolder);
            var destDirName = Path.Combine(info.FullName, TargetIconFolder);
            DirectoryCopy(sourceDirName, destDirName, "*.png");
            
            sourceDirName = Path.Combine(info.Parent.FullName, SourceTangleFolder);
            destDirName = Path.Combine(info.FullName, TargetTangleFolder);
            DirectoryCopy(sourceDirName, destDirName, "*.cs");
            
            AssetDatabase.Refresh();
        }
        
        private static void DirectoryCopy(string sourceDirName, string destDirName, string searchPattern)
        {
            foreach (var filePath in Directory.GetFiles(sourceDirName, searchPattern, SearchOption.AllDirectories))
            {
                var fileDirName = Path.GetDirectoryName(filePath);
                var fileName = Path.GetFileName(filePath);
                var newFilePath = Path.Combine(fileDirName.Replace(sourceDirName, destDirName), fileName);
                File.Copy(filePath, newFilePath, true);
            }
        }

        public static void PerformBuildIos()
        {
            var arguments = Environment.GetCommandLineArgs();
            var locationPathName = "";
            var buildVersion = "";
            var buildType = "";
            var bundleVersionCodeStr = "";
            var packageName = "";
            var facebookAppIndex = "";
            for (var i = 0; i < arguments.Length; i++)
            {
                var id = arguments[i];
                if (id.Equals("-out"))
                {
                    locationPathName = arguments[i + 1];
                    Debug.Log("locationPathName: " + locationPathName);
                }
                else if (id.Equals("-buildParams"))
                {
                    var paramsString = arguments[i + 1];
                    if (string.IsNullOrEmpty(paramsString))
                    {
                        continue;
                    }

                    var paramsArray = paramsString.Split(';');
                    foreach (var param in paramsArray)
                    {
                        var paramDetails = param.Split(':');
                        if (paramDetails.Length != 2)
                        {
                            Debug.LogError($"Invalid param{param}");
                        }
                        else
                        {
                            switch (paramDetails[0])
                            {
                                case "packageName":
                                    packageName = paramDetails[1];
                                    Debug.Log("packageName: " + packageName);
                                    break;
                                case "finalBuildVersion":
                                    buildVersion = paramDetails[1];
                                    Debug.Log("buildVersion: " + buildVersion);
                                    break;
                                case "buildType":
                                    buildType = paramDetails[1];
                                    Debug.Log("buildType: " + buildType);
                                    break;
                                case "facebookAppIndex":
                                    facebookAppIndex = paramDetails[1];
                                    Debug.Log("facebookAppIndex: " + facebookAppIndex);
                                    break;
                                case "bundleVersionCode":
                                    bundleVersionCodeStr = paramDetails[1];
                                    Debug.Log("bundleVersionCodeStr: " + bundleVersionCodeStr);
                                    break;
                            }
                        }
                    }
                }
            }

            //PerformLoadDataHelper(packageName == UtilityGame.PremiumBundleId, false);
            
            if (!string.IsNullOrEmpty(locationPathName))
            {
                PlayerSettings.bundleVersion = buildVersion;
                int bundleVersionCode;
                if (!int.TryParse(bundleVersionCodeStr, out bundleVersionCode))
                {
                    bundleVersionCode = 1;
                }

                PlayerSettings.iOS.buildNumber = $"{bundleVersionCode}";
                var buildTarget = BuildTarget.iOS;
                if (buildType == BuildTypeRelease)
                {
                    VerifySymbols(VerifyDefineSymbols, buildTarget);
                    RemoveDefineSymbols(NotReleaseSymbols, buildTarget);
                    AddDefineSymbols(ReleaseSymbols, buildTarget);
                }
                else if (buildType == BuildTypeBeta)
                {
                    AddDefineSymbols(BetaSymbols, buildTarget);
                }
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS ,packageName);
                // var fbSetting = Resources.Load<FacebookSettings>("FacebookSettings");
                // FacebookSettings.SelectedAppIndex = int.Parse(facebookAppIndex);
                // ManifestMod.GenerateManifest();
                // EditorUtility.SetDirty(fbSetting);
                AssetDatabase.SaveAssets();
                //GenerateXmlFromGoogleServicesJson.ForceJsonUpdate();
                PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
                var error = BuildPipeline.BuildPlayer(GetScenePaths(), locationPathName, buildTarget,
                    BuildOptions.None);
                Debug.Log("UnityBuildPlayerResult:" + error.summary.result);
                if (buildType == BuildTypeRelease)
                {
                    ReverseDefineSymbolsToDefault(ReleaseSymbols, buildTarget, NotReleaseSymbols);
                }
                else if (buildType == BuildTypeBeta)
                {
                    ReverseDefineSymbolsToDefault(BetaSymbols, buildTarget);
                }

                EditorApplication.Exit(error.summary.result == BuildResult.Succeeded ? 0 : 1);
            }
            else
            {
                EditorApplication.Exit(1);
            }
        }

        private const string BuildTypeRelease = "release";
        private const string BuildTypeBeta = "beta";

        private static readonly string[] NotReleaseSymbols =
        {
            "ENABLE_LOG"
        };

        private static readonly string[] VerifyDefineSymbols =
        {
        };

        private static readonly string[] ReleaseSymbols =
        {
            "USE_RELEASE"
        };

        private static readonly string[] BetaSymbols =
        {
            "USE_BETA"
        };

        private static void AddDefineSymbols(IEnumerable<string> symbols, BuildTarget buildTarget)
        {
            var buildTargetGroup = buildTarget == BuildTarget.Android
                ? BuildTargetGroup.Android
                : BuildTargetGroup.iOS;
            var definesString =
                PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            var allDefines = definesString.Split(';').ToList();
            allDefines.AddRange(symbols.Except(allDefines));
            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup,
                string.Join(";", allDefines.ToArray()));
        }

        private static void RemoveDefineSymbols(IEnumerable<string> symbols, BuildTarget buildTarget)
        {
            var buildTargetGroup = buildTarget == BuildTarget.Android
                ? BuildTargetGroup.Android
                : BuildTargetGroup.iOS;
            var definesString =
                PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            var allDefines = definesString.Split(';').ToList();
            foreach (var symbol in symbols)
            {
                allDefines.Remove(symbol);
            }

            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup,
                string.Join(";", allDefines.ToArray()));
        }

        private static void VerifySymbols(IEnumerable<string> symbols, BuildTarget buildTarget)
        {
            var buildTargetGroup = buildTarget == BuildTarget.Android
                ? BuildTargetGroup.Android
                : BuildTargetGroup.iOS;
            var definesString =
                PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            var allDefines = definesString.Split(';').ToList();
            foreach (var symbol in symbols)
            {
                if (!allDefines.Contains(symbol))
                {
                    throw new Exception("NOT HAVE DEFINE " + symbol);
                }
            }
        }

        private static void ReverseDefineSymbolsToDefault(IEnumerable<string> symbols, BuildTarget buildTarget,
            IEnumerable<string> symbolsReAdd = null)
        {
            var buildTargetGroup = buildTarget == BuildTarget.Android
                ? BuildTargetGroup.Android
                : BuildTargetGroup.iOS;
            var definesString =
                PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            var allDefines = definesString.Split(';').ToList();
            foreach (var symbol in symbols)
            {
                allDefines.Remove(symbol);
            }

            if (symbolsReAdd != null)
            {
                foreach (var symbol in symbolsReAdd)
                {
                    if (!allDefines.Contains(symbol))
                        allDefines.Add(symbol);
                }
            }

            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup,
                string.Join(";", allDefines.ToArray()));
        }
    }
}