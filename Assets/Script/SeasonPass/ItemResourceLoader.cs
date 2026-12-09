using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ItemResourceLoader
{
    private static Dictionary<string, Sprite> SpriteDitionary = new Dictionary<string, Sprite>();
    public static Sprite GetSprite(string name)
    {
        if(string.IsNullOrEmpty(name))
            return null;
        if(!SpriteDitionary.ContainsKey(name))
        {
            var op = Addressables.LoadAssetAsync<Texture2D>(name);
            Texture2D texture = op.WaitForCompletion();
            
            if (texture != null)
            {
                Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                SpriteDitionary.Add(name, newSprite);
                Addressables.Release(op);
            }
        }
        
        if(SpriteDitionary.ContainsKey(name))
            return SpriteDitionary[name];
        else
            return null;
    }
}
