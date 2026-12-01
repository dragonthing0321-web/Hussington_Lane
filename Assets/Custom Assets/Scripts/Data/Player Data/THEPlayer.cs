using System.Collections; 
using System.Collections.Generic;   
using UnityEngine;

public class THEPlayer : MonoBehaviour
{
  public int points = 0;
  public static THEPlayer Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }
    void Start()
    {
        LoadPlayer();
    }

    public void SavePlayer ()
    {
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer ()
    {
        THEPlayerData data = SaveSystem.LoadPlayer();
        if (data != null)
        {
            points = data.points;
        }
    }

    public void ChangePoints (int amount) 
    {
        points += amount;
    }
}
