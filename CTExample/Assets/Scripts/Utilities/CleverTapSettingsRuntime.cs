using System;
using System.Collections.Generic;
using System.IO;
using CleverTapSDK.Utilities;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Threading.Tasks;
#endif
#if (UNITY_WEBGL || UNITY_ANDROID) && !UNITY_EDITOR
using UnityEngine.Networking;
#endif

namespace CTExample
{
    public class CleverTapSettingsRuntime
    {
        // Path must be the same as CleverTapSDK CleverTapSettings JSON path
        private static readonly string jsonPath = Path.Combine(Application.streamingAssetsPath, "CleverTapSettings.json");

#if !(UNITY_WEBGL && !UNITY_EDITOR)
        private static CleverTapSettingsRuntime _instance;
        private static bool loaded;
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        private static Task<CleverTapSettingsRuntime> _instanceTask;
        private static readonly object _lock = new object();
#endif

        private CleverTapEnvironmentKey? _defaultEnvironment = null;

        public CleverTapEnvironmentKey DefaultEnvironment
        {
            get
            {
                if (_defaultEnvironment == null)
                {
                    _defaultEnvironment = CleverTapEnvironmentKey.PROD;

                    if (Debug.isDebugBuild)
                    {
                        string envString = PlayerPrefs.GetString("CleverTapEnvironment", "PROD");

                        if (Enum.TryParse<CleverTapEnvironmentKey>(envString, out CleverTapEnvironmentKey key))
                        {
                            _defaultEnvironment = key;
                        }
                    }
                }

                return _defaultEnvironment.Value;
            }
        }

        private Dictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential> _envCache;
        private Dictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential> EnvironmentsDict
        {
            get
            {
                if (_envCache == null && Environments != null)
                {
                    _envCache = Environments.ToDictionary();
                }

                return _envCache;
            }
        }

        public SerializableDictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential> Environments = new SerializableDictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential>();
        public string CleverTapAccountId => EnvironmentsDict?.TryGetValue(DefaultEnvironment, out var cred) == true ? cred.CleverTapAccountId : null;
        public string CleverTapAccountToken => EnvironmentsDict?.TryGetValue(DefaultEnvironment, out var cred) == true ? cred.CleverTapAccountToken : null;
        public string CleverTapAccountRegion => EnvironmentsDict?.TryGetValue(DefaultEnvironment, out var cred) == true ? cred.CleverTapAccountRegion : null;


#if !(UNITY_WEBGL && !UNITY_EDITOR)
        public static CleverTapSettingsRuntime Instance
        {
            get
            {
                if (!loaded)
                {
                    _instance = LoadSettings();
                    loaded = true;
                }
                return _instance;
            }
        }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        public static Task<CleverTapSettingsRuntime> Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instanceTask == null || _instanceTask.IsFaulted)
                    {
                        _instanceTask = LoadSettingsWebGL();
                    }
                }
                return _instanceTask;
            }
        }
#endif

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(CleverTapAccountId)
                   && !string.IsNullOrEmpty(CleverTapAccountToken);
        }

#if !(UNITY_WEBGL && !UNITY_EDITOR)
        private static CleverTapSettingsRuntime LoadSettings()
        {
            string json = ReadSettingsJson();
            if (!string.IsNullOrEmpty(json))
            {
                return JsonUtility.FromJson<CleverTapSettingsRuntime>(json);
            }
            Logger.LogWarning("CleverTapSettings JSON not found. \n" +
                "If you want to use CleverTapSettings runtime, check the CleverTapSettings \"Save to streaming assets\" option.");
            return null;
        }

        private static string ReadSettingsJson()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // On Android, StreamingAssets are inside the APK, so File cannot read them.
            // The file is local and small, so waiting here is fine. The time limit is a safety net against a freeze.
            const double TimeoutSeconds = 3;
            using (UnityWebRequest request = UnityWebRequest.Get(jsonPath))
            {
                request.SendWebRequest();
                double giveUpAt = Time.realtimeSinceStartupAsDouble + TimeoutSeconds;
                while (!request.isDone && Time.realtimeSinceStartupAsDouble < giveUpAt)
                {
                    System.Threading.Thread.Sleep(1);
                }
                return request.result == UnityWebRequest.Result.Success ? request.downloadHandler.text : null;
            }
#else
            return File.Exists(jsonPath) ? File.ReadAllText(jsonPath) : null;
#endif
        }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        private static async Task<CleverTapSettingsRuntime> LoadSettingsWebGL()
        {
            UnityWebRequest request = UnityWebRequest.Get(jsonPath);
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                await Task.Yield();
            }

            if (request.result == UnityWebRequest.Result.Success)
            {
                var json = request.downloadHandler.text;
                return JsonUtility.FromJson<CleverTapSettingsRuntime>(json);
            }
            else
            {
                Logger.LogWarning("Cannot load CleverTapSettings JSON at " + jsonPath);
                return null;
            }
        }
#endif
    }
}