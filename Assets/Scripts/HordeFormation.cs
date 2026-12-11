using UnityEngine;
using System.Collections.Generic;




public class HordeFormation : MonoBehaviour
{
    [Header("Main Horde Settings")]
    [SerializeField] private int rowCount = 5;
    [SerializeField] private int columnCount = 5;

    [SerializeField] private int unitCountInRow = 5; //Try to keep these odd not even;
    [SerializeField] private int unitCountInColumn = 5;

    [SerializeField] private float unitSeparationX = 1f;
    [SerializeField] private float unitSeparationZ = 1f;

    [Header("Important List")]
    public List<Vector3> unitPositions;
    public List<EnemyUnit> units;

    [SerializeField] private GameObject zombiePrefab;


    private void Start()
    {
        unitPositions = new List<Vector3>();
        units = new List<EnemyUnit>();

        //InitializePositions();
        PositionInitializerV2();
    }

    private void InitializePositions()
    {
        //Try to keep the units count in row and column odd for symmetrical shaped horde;

        Vector3 position;
        for (int i = 0; i < unitCountInRow; i++)
        {
            //xPos : 0, 1, 2, -1, -2
            float xPos = i;
            if (i > Mathf.FloorToInt(unitCountInRow / 2))
            {
                xPos = Mathf.FloorToInt(unitCountInRow / 2) - i;
            }

            for (int j = 0; j < unitCountInColumn; j++)
            {
                //zPos : 0, 1, 2, -1, -2
                float zPos = j;
                if (j > Mathf.FloorToInt(unitCountInColumn / 2))
                {
                    zPos = Mathf.FloorToInt(unitCountInColumn / 2) - j;
                }

                position = new Vector3(xPos * unitSeparationZ, 0f, zPos * unitSeparationX);
                unitPositions.Add(position);

                EnemyUnit unit = Instantiate(zombiePrefab, position, Quaternion.identity).GetComponent<EnemyUnit>();
                units.Add(unit);
            }
        }
    }


    float zPos;
    float xPos;
    float nextColumnStartingPoint;
    private void PositionInitializerV2()
    {
        unitPositions.Clear();

        Vector3 position;
        for (float row = 0; row > -rowCount; row--)
        {
            zPos = row * unitSeparationZ;

            for (float column = 0f; column < unitCountInColumn; column++)
            {
                if (row == 0) //For first row
                {
                    xPos = column * unitSeparationX;
                    if (column > Mathf.FloorToInt(unitCountInColumn / 2)) xPos = (Mathf.FloorToInt(unitCountInColumn / 2) - column) * unitSeparationX;
                }
                else //other rows except first;
                {
                    if (nextColumnStartingPoint <= 0f) xPos = nextColumnStartingPoint + column * unitSeparationX;
                    if (nextColumnStartingPoint > 0f) xPos = nextColumnStartingPoint - column * unitSeparationX; 
                }

                position = new Vector3(xPos, 0f, zPos);
                unitPositions.Add(position);

                EnemyUnit unit = Instantiate(zombiePrefab, transform.TransformPoint(position), Quaternion.identity).GetComponent<EnemyUnit>();
                units.Add(unit);
            }

            nextColumnStartingPoint = xPos;
        }
    }

    private void Update()
    {
        AssignUnitPosition();      
    }


    private void AssignUnitPosition()
    {
        for (int i = 0; i < units.Count; i++)
        {
            Vector3 worldPosition = transform.TransformPoint(unitPositions[i]);
            units[i].assignedPosition = worldPosition;
        }
    }
}
