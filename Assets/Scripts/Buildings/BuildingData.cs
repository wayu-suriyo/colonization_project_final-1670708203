using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/BuildingData")]
public class BuildingData : ScriptableObject
{
    public BuildingType buildingType;
    public string buildingName;
    public string description;
    public Sprite icon;
    public bool isStarterBuilding;
    public int hammerCost;
    public int goldRushCost;
    public int maxWorkers = 3;
    public int inputProductId = -1;
    public int outputProductId = -1;
    public int baseRatePerWorker = 3;
    public bool hasExpert;
    public LandUnitType expertUnitType;
    public Vector2 plotPosition;
}
