using System;
using System.Collections.Generic;
using UnityEngine;



public class MapManager : MonoBehaviour
{
    #region Singleton
    public static MapManager Instance { get; private set; }
    #endregion


    public enum Map
    {
        Desert = 0,
        Hill,
        Mountain,
    }
    public Map currentMap;
    

    [Header("Collection")]
    [SerializeField] private List<Map_Environment> mapEnvironmentList;


    [Serializable]
    public struct Map_Environment
    {
        public Map map;
        public Transform mapEnvironment;
        public List<BombBarrel> bombBarrelList;
    }


    private void Awake()
    {
        Instance = this;

        bombBarrelsForThisWave = new List<BombBarrel>();    
    }



    public void ToggleMap(Map map)
    {
        switch (map)
        {
            default:
            case Map.Desert:
                SwitchMap(Map.Desert);
                break;
            case Map.Hill:
                SwitchMap(Map.Hill);
                break;
            case Map.Mountain:
                SwitchMap(Map.Mountain);
                break;
        }
    }


    private void SwitchMap(Map map)
    {
        foreach (Map_Environment map_Environment in mapEnvironmentList)
        {
            if (map_Environment.map != map)
            {
                map_Environment.mapEnvironment.gameObject.SetActive(false);
                continue;
            }

            map_Environment.mapEnvironment.gameObject.SetActive(true);
            EnableBarrelsForThisScene(map);
        }
    }




    //Update Pending......
    #region Explosives
    //Randomize the activity of prelisted barrels in the scene;
    private int minBombBarrelsInThisWave = 1;
    private int maxBombBarrelsInThisWave;

    private List<BombBarrel> bombBarrelsForThisWave;
    private void EnableBarrelsForThisScene(Map map)
    {
        bombBarrelsForThisWave.Clear();
        maxBombBarrelsInThisWave = GetBarrelListByMap(map).Count;

        int barrelCountInThisWave = UnityEngine.Random.Range(minBombBarrelsInThisWave, maxBombBarrelsInThisWave + 1);

        DisableAllBombBarrels(map);
        for (int i = 0; i < barrelCountInThisWave; i++)
        {
            BombBarrel bombBarrel = GetBarrelListByMap(map)[i];
            bombBarrelsForThisWave.Add(bombBarrel); //Not needed;
            bombBarrel.gameObject.SetActive(true);
        }
    }
    private void DisableAllBombBarrels(Map map)
    {
        foreach (BombBarrel bombBarrel in GetBarrelListByMap(map))
        {
            bombBarrel.gameObject.SetActive(false);
        }
    }
    //Pos of the barrels are rigid;
    private List<BombBarrel> GetBarrelListByMap(Map map)
    {
        foreach (Map_Environment map_Environment in mapEnvironmentList)
        {
            if (map_Environment.map != map) continue;

            return map_Environment.bombBarrelList;
        }
        return null;
    }
    #endregion
}
