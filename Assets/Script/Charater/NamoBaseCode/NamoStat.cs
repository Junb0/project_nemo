public class NamoStat
{
    public enum StatType
    {
        Damage,
        Hp,
        MoveSpeed,
        AttackSpeed,
        TimeScale,
        HitDamageScale,
        Guard,
        k_Poison,
        k_Fire,
        k_Electric,
        k_Shield,
        k_Grow,
        k_Injection,
        k_Explosion,
        k_Summon,
        k_Aura,
        k_Overlapping
    }

    public enum ModifierType
    {
        Override, // 레이어의 다른 값을 무시하고 이 값으로 설정
        Additive, //레이어 내에서 합산
    }
}
public  struct modifierStat
{
    public float value;
    public NamoStat.ModifierType type;
    public NamoStat.StatType statType;
    public StatLayer layer;
}
public enum StatLayer
{
    Base = 0,
    Multiply = 1,
    FinalMultiply = 2,
    Additive = 3,
    DeBuff = 4,
    RFinalMultiply = 5,
}
public enum LayerOperation
{
    Add,
    Multiply,
}
public enum LayerInOperation
{
    Add,
    Multiply,
}
public static class StatLayerInfo
{
    public static readonly LayerOperation[] Operations =
    {
        LayerOperation.Multiply,  
        LayerOperation.Multiply,     
        LayerOperation.Multiply, 
        LayerOperation.Add,
        LayerOperation.Multiply, 
        LayerOperation.Multiply 
    };
    public static readonly LayerInOperation[] InLayerOperations =
    {
        LayerInOperation.Add,  
        LayerInOperation.Add,     
        LayerInOperation.Add,
        LayerInOperation.Add,
        LayerInOperation.Multiply, 
        LayerInOperation.Add 
    };
}
//layer
//(공격력 및 체력에 한함)
//0 : 공격력 / 체력
//1 : 근력 / 생명력
//2 : 최종 데미지
//3 .. 그외

//(나머지)
//0 기본 스탯
//2 : 최종 데미지
//1, 3 .. 그외

