using System;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class StageSigmoid
{
    public static float HpSigmoid(float ratio)
    {
        if (ratio >= 2.5f)
        {
            float extra = ratio * 60f - 150f;
            return 282f * Mathf.Pow(1.3f, extra);
        }

        if (ratio > 1f)
        {
            float extra = ratio * 60f - 60f;
            return 30f + extra * (1f + extra * 0.02f);
		}

        float sigmoid = 1f / (1f + (float)Mathf.Exp(-7 * (ratio - 0.65f)));

        float min = 1f / (1f + (float)Mathf.Exp(7 * 0.65f));
        float max = 1f / (1f + (float)Mathf.Exp(-7 * 0.35f));

        float normalized = (sigmoid - min) / (max - min);
        return 0.02f + normalized * 29.95f;
    }
    public static float AttSigmoid(float ratio)
    {
        if (ratio >= 2.5f) {
            float extra = ratio * 60f - 150f;
            return 92.16f * Mathf.Pow(1.3f, extra);
        }
        if (ratio > 1) {
            float extra = ratio * 60f - 60f;
            return 9f + extra * 0.33f * (1f + extra * 0.02f);
        }

        float sigmoid = 1f / (1f + (float)Mathf.Exp(-7 * (ratio - 0.65f)));

        float min = 1f / (1f + (float)Mathf.Exp(7 * 0.65f));
        float max = 1f / (1f + (float)Mathf.Exp(-7 * 0.35f));

        float normalized = (sigmoid - min) / (max - min);
        if(ratio>1)
        {
            int extra = (int)(ratio*60 - 60);
            return 9+extra * 0.67f*(1+extra*0.008f);    
        }


        return 0.02f + normalized * 8.95f;
        
    }
}