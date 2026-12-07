using System.Collections.Generic;

[System.Serializable]
public class TownBuildingState
{
    public BuildingType buildingType;
    public bool isBuilt;
    public List<LandUnit> assignedWorkers = new List<LandUnit>();
    public int trainingProgress;
}
