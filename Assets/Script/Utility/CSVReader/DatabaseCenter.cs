using System;
using System.Collections.Generic;
using UnityEngine;
using System.Numerics;

#if UNITY_EDITOR
using UnityEditor;
#endif

public abstract class Database
{
    protected List<Dictionary<string, object>> ReadResource(string path)
    {
        var resource = CSVReader.ReadResource(path);
        if (resource != null) return resource;
        return CSVReader.ReadResource(path);
    }

    protected Enum GetEnum(Dictionary<string, object> table, string key, Type enumType)
    {
        string typeString = table[key].ToString();
        return (Enum)System.Enum.Parse(enumType, typeString);
    }

    protected double GetDouble(Dictionary<string, object> table, string key, float defaultValue = 0)
    {
        if(!table.ContainsKey(key))
        {
            Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return defaultValue;
        }
        if(string.IsNullOrEmpty(table[key].ToString()))
        {
            return defaultValue;
        }
        double value = double.Parse(table[key].ToString(), System.Globalization.CultureInfo.InvariantCulture);
        return value;
    }

    protected float GetFloat(Dictionary<string, object> table, string key, float defaultValue = 0)
    {
        if(!table.ContainsKey(key))
        {
            Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return defaultValue;
        }
        if(string.IsNullOrEmpty(table[key].ToString()))
        {
            return defaultValue;
        }
        float value = 0;
        float.TryParse(table[key].ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value);
        return value;
    }

    protected float[] GetFloatArray(Dictionary<string, object> table, string key, string divider)
    {
        if(!table.ContainsKey(key))
        {
            Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return null;
        }
        if(string.IsNullOrEmpty(table[key].ToString()))
        {
            return null;
        }
        string[] values = table[key].ToString().Split(divider);
        float[] result = new float[values.Length];
        for (int i = 0; i < result.Length; i++)
        {
            if(float.TryParse(values[i], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out result[i]) == false)
            {
                Debug.LogError("Error parsing float: " + values[i]);
            }
        }
        return result;
    }

    protected bool GetBool(Dictionary<string, object> table, string key, bool defaultValue)
    {
        if(!table.ContainsKey(key))
        {
            // Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return defaultValue;
        }
        if(string.IsNullOrEmpty(table[key].ToString()))
        {
            return defaultValue;
        }
        bool value = bool.TryParse(table[key].ToString(), out bool result) ? result : defaultValue;
        return value;
    }

    protected int GetInt(Dictionary<string, object> table, string key)
    {
        if(!table.ContainsKey(key))
        {
            Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return 0;
        }
        if(string.IsNullOrEmpty(table[key].ToString()))
        {
            return 0;
        }
        int value = (int)table[key];
        return value;
    }
    protected BigInteger GetBigIntiger(Dictionary<string, object> table, string key)
    {
        if(!table.ContainsKey(key))
        {
            Debug.LogError("NOT HAVE KEY " + key + " IN " + table);
            return 0;
        }
        string keystr = table[key].ToString();
        if(string.IsNullOrEmpty(keystr))
        {
            return 0;
        }
        BigInteger value = BigInteger.Parse(keystr, System.Globalization.NumberStyles.Float);
        return value;
    }
    protected string GetString(Dictionary<string, object> table, string key)
    {
        if(!table.ContainsKey(key))
        {
            return "";
        }
        return table[key].ToString();
    }
}

public abstract class WritableDatabase : Database, ISaveable
{
    public abstract void Save();
    public abstract void Load();
}

public static class DatabaseCenter
{
    private static Dictionary<Type, Database> _databases = new Dictionary<Type, Database>();
    
#if UNITY_EDITOR
    [InitializeOnEnterPlayMode]
    private static void InitializeOnEnterPlayMode()
    {
        _databases.Clear();
    }
#endif
    
    public static T Get<T>() where T : Database
    {
        if (_databases.TryGetValue(typeof(T), out var db)) return db as T;
        if(Application.isPlaying) Debug.LogError($"No DB of type {typeof(T)} exists!");
        return null;
    }

    public static bool IsRegistered(Type t)
    {
        return _databases.ContainsKey(t);
    }

    public static Database GetRegistered(Type t)
    {
        if (_databases.TryGetValue(t, out var db)) return db;
        return null;
    }

    public static void Register<T>(T db) where T : Database
    {
        var type = db.GetType();
        if (_databases.ContainsKey(type))
        {
            Debug.LogError($"DB of type {type} was already registered!");
            return;
        }
        _databases.Add(type, db);
        if (db is WritableDatabase writable)
        {
            writable.Load();
        }
        SteamTables.Apply(db);
    }

    public static List<Database> GetAll()
    {
        var list = new List<Database>();
        foreach (var pair in _databases)
        {
            list.Add(pair.Value);
        }
        return list;
    }public static void Clear()
    {
        _databases.Clear();
    }
}
