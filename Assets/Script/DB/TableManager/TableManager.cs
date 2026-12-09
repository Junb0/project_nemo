using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

    // Addressable CSV만 처리 가능
    public static class TableManager
    {
        private static string _rootPath;
        private static Dictionary<string, object> _overridenTables = new Dictionary<string, object>();
        
        [RuntimeInitializeOnLoadMethod]
        public static void RuntimeInitializeOnLoad()
        {
            _rootPath = null;
            _overridenTables.Clear();
        }

        public static List<T> Get<T>(string tableName)
        {
            if (_overridenTables.TryGetValue(tableName, out var table))
            {
                return (List<T>) table;
            }
            
            var path = $"{tableName}";
            var textAsset = Addressables.LoadAssetAsync<TextAsset>(path).WaitForCompletion();
            if (textAsset == null)
            {
                Debug.LogError($"Failed to load table at address {path}");
            }
            return CSVReader.ReadTextAsset<T>(textAsset);
        }
        
        public static void Override<T>(string tableName, List<T> table)
        {
            _overridenTables[tableName] = table;
        }

        public static List<Dictionary<string, object>> Get(string tableName)
        {
            if (string.IsNullOrEmpty(_rootPath))
            {
                // _rootPath = CoconutConfig.Get<TableConfig>().rootFolderAddress;
            }
            
            if (_overridenTables.TryGetValue(tableName, out var table))
            {
                return (List<Dictionary<string, object>>) table;
            }
            
            var path = $"{tableName}";
            var textAsset = Addressables.LoadAssetAsync<TextAsset>(path).WaitForCompletion();
            if (textAsset == null)
            {
                Debug.LogError($"Failed to load table at address {path}");
                return null;
            }
            return CSVReader.ReadTextAsset(textAsset);
        }
    }
