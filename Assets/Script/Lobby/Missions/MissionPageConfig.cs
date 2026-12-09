using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class MissionPageConfig
{

    public int GetOpenMoveStage(string page)
    {
        switch(page)
        {
            case "Overlay_Abyss":
                return 5;
            case "Lobby_Dungeon":
                return 4;
            case "Overlay_Training":
                return 3;
            case "Overlay_Kitchen":
                return 6;
            case "Lobby_Spirit":
                return 8;
        }

        return 0;
    }

}
