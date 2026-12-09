using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AddressableLoader
{
    public static T Load<T>(string address)
    {
        var op = Addressables.LoadAssetAsync<T>(address);
        T t = op.WaitForCompletion();

        return t;
    }

    public static T[] LoadAllNoneMono<T>(string label)
    {
        var op = Addressables.LoadResourceLocationsAsync(label, typeof(T));
        IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation> locations = op.WaitForCompletion();

        List<T> a = new List<T>();
        for(int i = 0; i < locations.Count; ++i)
        {
            var loadOp = Addressables.LoadAssetAsync<T>(locations[i]);
            T gameObject = loadOp.WaitForCompletion();
            
            if(gameObject != null)
            {
                a.Add(gameObject);
            }
            else
            {
                Addressables.Release(gameObject);
            }
        }
        return a.ToArray();
    }

    public static T[] LoadAll<T>(string label) where T: MonoBehaviour
    {
        var op = Addressables.LoadResourceLocationsAsync(label, typeof(GameObject));
        IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation> locations = op.WaitForCompletion();

        List<T> a = new List<T>();
        for(int i = 0; i < locations.Count; ++i)
        {
            var loadOp = Addressables.LoadAssetAsync<GameObject>(locations[i]);
            GameObject gameObject = loadOp.WaitForCompletion();
            if(gameObject.TryGetComponent<T>(out T x))
            {
                a.Add(x);
            }
            else
            {
                Addressables.Release(gameObject);
            }
        }
        return a.ToArray();
    }

    public static Sprite GetSprite(string name)
    {
        if(string.IsNullOrEmpty(name))
            return null;

        var op = Addressables.LoadAssetAsync<Texture2D>(name);
        Texture2D texture = op.WaitForCompletion();
        
        if (texture != null)
        {
            Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            //Addressables.Release(op);
            return newSprite;
        }

        return null;
    }

    public static ScriptableObject LoadScriptableObject(string name)
    {
        var op = Addressables.LoadAssetAsync<ScriptableObject>(name);
        ScriptableObject scriptableObject = op.WaitForCompletion();
        return scriptableObject;
    }
}
