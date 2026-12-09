using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GuildPositionUI : MonoBehaviour
{
    public enum Position
    {
        Master,
        SubMaster,
        Member
    }
    [SerializeField] private Image positionIcon;
    
    public void SetPosition(Position position)
    {
        if(positionIcon == null)
        {
            return;
        }
        if(position == Position.Master)
        {
            positionIcon.sprite = AddressableLoader.GetSprite("Guild/GuildMasterIcon");
        }
        else if(position == Position.SubMaster)
        {
            positionIcon.sprite = AddressableLoader.GetSprite("Guild/GuildSubMasterIcon");
        }
        else if(position == Position.Member)
        {
            positionIcon.sprite = AddressableLoader.GetSprite("Guild/GuildMemberIcon");
        }
    }
    

}