using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 글자가 그려진 판 안 그림('자동' · '아티' 단추)을 언어에 맞게 바꾼다(docs/steam/PLAN.md 3-3).
// 한국어가 아니면 Resources/SteamSprites/<영어 그림>을 쓴다. 판이 뜰 때와 언어를 바꿀 때(SteamText.Language) 부른다.
public static class SteamSprites
{
    // 원본 스프라이트 이름 → 영어 그림 이름
    private static readonly Dictionary<string, string> english = new Dictionary<string, string>
    {
        { "button_auto_hangul", "button_auto_en" },
        { "button_artifact", "button_artifact_en" },
    };
    private static readonly Dictionary<Image, Sprite> originals = new Dictionary<Image, Sprite>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        originals.Clear();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (SteamMode.Enabled) SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "StageTest") return;
        originals.Clear();
        foreach (var root in scene.GetRootGameObjects())
            foreach (var image in root.GetComponentsInChildren<Image>(true))
                if (image.sprite != null && english.ContainsKey(image.sprite.name)) originals[image] = image.sprite;
        Apply();
    }

    public static void Apply()
    {
        foreach (var o in originals)
            if (o.Key != null) o.Key.sprite = SteamText.Language == 0 ? o.Value : Resources.Load<Sprite>("SteamSprites/" + english[o.Value.name]);
    }
}
