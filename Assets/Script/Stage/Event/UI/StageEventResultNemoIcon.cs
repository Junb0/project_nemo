using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StageEventResultNemoIcon : MonoBehaviour
{
    private Animator namo_animator;
    [SerializeField] private TMP_Text desc;
    [SerializeField] private NemoIcon nemoIcon;
    private void Awake()
    {
        namo_animator = GetComponent<Animator>();
    }
    public void SetId(int id)
    {
        nemoIcon.SetId(id);
    }
    public void SetDesc(string desc)
    {
        this.desc.text = desc;
    }
    public void SuccessEffect()
    {
        namo_animator.SetTrigger("Success");
    }
    public void FailEffect()
    {
        namo_animator.SetTrigger("Fail");
    }

}
