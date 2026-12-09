using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
public enum AutoDataType
{
    ARTIFACT,
    EVENT_ARTIFACT,
    BLESSING,
    TRAIT,
    EVENT,
    EVENT_END,
    UNIT,
    EVENT_OTHER,
}
public enum AutoUnitType
{
    ATTKING,
    HPKING
}

public interface IAutoObject
{
    public void TryAuto();
}
public interface IAutoData
{
    AutoDataType GetAutoDataType();
}
public struct AutoDataUnit : IAutoData
{
    public AutoUnitType unitType;
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataArtifact : IAutoData
{
    public int[] artifactIds;
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataEventArtifact : IAutoData
{
    public int[] artifactIds;
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataTrait : IAutoData
{
    public int[] traitIds;
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataBlessing  : IAutoData
{
    public int[] blessingIds;
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataEvent : IAutoData
{
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataEventOther : IAutoData
{
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoDataEventEnd : IAutoData
{
    public AutoDataType autoDataType;
    public AutoDataType GetAutoDataType()
    {
        return autoDataType;
    }
}
public struct AutoReturnData
{
    public AutoDataType type;
    public int id;
}
public class AutoSystem
{
    private static bool isAuto = false;
    public static bool IsAuto()
    {
        return isAuto;
    }
    public static void SetAuto(bool auto)
    {
        isAuto = auto;
    }
    private static AutoIngameSystem autoIngameSystem;
    public static AutoIngameSystem GetAutoIngameSystem()
    {
        if(autoIngameSystem == null)
        {
            return null;
        }
        return autoIngameSystem;
    }
    public static void SetAutoIngameSystem(AutoIngameSystem system)
    {
        autoIngameSystem = system;
    }
}