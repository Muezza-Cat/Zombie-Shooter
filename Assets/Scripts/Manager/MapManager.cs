using System;
using System.Collections.Generic;
using UnityEngine;



public class MapManager : MonoBehaviour
{
    #region Singleton
    public static MapManager Instance { get; private set; }
    #endregion


    #region Enum
    public enum Map
    {
        Desert = 0,
        Hill,
        Mountain,
    }
    public Map currentMap;
    #endregion

    #region Fields
    [Header("Collection")]
    [SerializeField] private List<Map_Environment> mapEnvironmentList;
    #endregion

    #region Struct
    [Serializable]
    public struct Map_Environment
    {
        public Map map;
        public Transform mapEnvironment;
        public List<BombBarrel> bombBarrelList;
    }
    #endregion


    private void Awake()
    {
        Instance = this;
    }


    public void SwitchMap(Map map)
    {
        switch (map)
        {
            default:
            case Map.Desert:
                currentMap = Map.Desert;
                EnableMap(Map.Desert);
                break;
            case Map.Hill:
                currentMap = Map.Hill;
                EnableMap(Map.Hill);
                break;
            case Map.Mountain:
                currentMap = Map.Mountain;
                EnableMap(Map.Mountain);
                break;
        }
    }
    private void EnableMap(Map map)
    {
        foreach (Map_Environment map_Environment in mapEnvironmentList)
        {
            if (map_Environment.map != map)
            {
                map_Environment.mapEnvironment.gameObject.SetActive(false);
                continue;
            }

            map_Environment.mapEnvironment.gameObject.SetActive(true);
            EnableBarrelsForThisMap(map);
        }
    }


    //Update Pending......
    #region Explosives
    //Randomize the activity of prelisted barrels in the scene;
    private int minBombBarrelsInThisWave = 1;
    private int maxBombBarrelsInThisWave;
    private int barrelCountInThisWave;

    private void EnableBarrelsForThisMap(Map map)
    {
        if (GetBarrelListByMap(map) == null || GetBarrelListByMap(map).Count == 0)
        {
            Debug.LogError("No barrels found for map: " + map);
            return;
        }

        maxBombBarrelsInThisWave = GetBarrelListByMap(map).Count;

        barrelCountInThisWave = UnityEngine.Random.Range(minBombBarrelsInThisWave, maxBombBarrelsInThisWave + 1);

        DisableAllBombBarrels(map);
        for (int i = 0; i < barrelCountInThisWave; i++)
        {
            BombBarrel bombBarrel = GetBarrelListByMap(map)[i];
            bombBarrel.gameObject.SetActive(true);
        }
    }


    public void ResetAllBarrels(Map map)
    {
        DisableAllBombBarrels(map);
        foreach (BombBarrel barrel in GetBarrelListByMap(map))
        {
            barrel.gameObject.SetActive(true);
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
