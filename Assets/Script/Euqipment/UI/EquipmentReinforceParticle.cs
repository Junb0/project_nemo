using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Coffee.UIExtensions;

public class EquipmentReinforceParticle : MonoBehaviour
{
    [SerializeField] private UIParticle reinforceParticle;

    [SerializeField] private ParticleSystem[] particleSystems;

    [SerializeField] private Color[] colors;

    public void Play(int grade)
    {
        if (grade < 0 || grade >= colors.Length)
        {
            Debug.LogError("Invalid grade value: " + grade);
            return;
        }

        foreach (var ps in particleSystems)
        {
            var main = ps.main;
            main.startColor = colors[grade];
        }
        reinforceParticle.Play();
    }

}
