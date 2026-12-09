using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageFade : MonoBehaviour
{
    private Animator animator;
    public  void Awake() {
        animator = GetComponent<Animator>();
    }
    public void FadeIn()
    {
        animator.Play("Fade");
    }

}
