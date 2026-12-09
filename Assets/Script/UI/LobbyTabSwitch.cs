using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LobbyTabSwitch : MonoBehaviour
{
    [SerializeField]
    private GameObject[] tab_objects;

    [SerializeField]
    private RectTransform[] button_transforms;

    [SerializeField]
    private RectTransform tab_anchor_transform;

    private int select_index;

    private float interpolated_factor;

    private void Start()
    {
        SelectIndex(select_index);
        interpolated_factor = select_index;
    }

    private void Update()
    {
        tab_anchor_transform.localPosition = Vector3.Lerp(tab_anchor_transform.localPosition, Vector3.zero, Time.deltaTime * 16f);
        interpolated_factor = Mathf.Lerp(interpolated_factor, select_index, Time.deltaTime * 16f);

        for (int index = 0; index < button_transforms.Length; ++index)
        {
            float factor = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(index - interpolated_factor) * 0.5f), 2f);
            Vector2 v = button_transforms[index].sizeDelta;
            v.y = Mathf.Lerp(320, 440f, factor);
            v.y -= Mathf.Repeat(v.y, 10f);
            button_transforms[index].sizeDelta = v;
        }
    }

    public void SelectIndex(int index)
    {
        for (int i = 0; i < tab_objects.Length; ++i)
            tab_objects[i].SetActive(i == index);

        if (select_index == index)
            return;

        bool upward = index > select_index;
        tab_anchor_transform.localPosition = Vector3.right * (upward ? 80f : -80f);
        select_index = index;
    }
}
