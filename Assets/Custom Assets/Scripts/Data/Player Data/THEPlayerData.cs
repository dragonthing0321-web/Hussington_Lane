using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class THEPlayerData
{
    public int points;

    public THEPlayerData (THEPlayer player)
    {        
        points = player.points;
    }
}
