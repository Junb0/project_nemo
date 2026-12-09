using UnityEngine;

public class GradeColor
{
    public static Color GetColorByGrade(int grade)
    {
        /* ffa915
유물 : ff2015
희귀 : 1573ff
고급 : 99ff15
일반: FFFFFF*/
    
        switch (grade)
        {
            case 0:
                return Color.white;
            case 1:
                return new Color(0.6f, 1f, 0.086f); // 99ff15
            case 2:
                return new Color(0.082f, 0.451f, 1f); // 1573ff
            case 3:
                return new Color(1f, 0.125f, 0.082f); // ff2015
            case 4:
                return new Color(1f, 0.662f, 0.082f); // ffa915
            case 5:
                return new Color(0.878f, 0.125f, 0f); // ff82ff
            default:
                return Color.white;
        }
    }
}
