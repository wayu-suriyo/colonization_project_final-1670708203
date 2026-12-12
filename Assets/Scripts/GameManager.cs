using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Grid grid;

    [SerializeField]
    private Transform hexParent;

    [SerializeField]
    private GameObject hexPrefab;

    public const int WIDTH = 50; //no. of Column in this map
    public const int HEIGHT = 60; //no. of Row in this map

    [SerializeField]
    private Hex[,] allHexes = new Hex[WIDTH, HEIGHT];
    public Hex[,] AllHexes { get { return allHexes; } }

    [SerializeField]
    private HexData[] hexData;
    public HexData[] HexData { get { return hexData; } }

    [SerializeField]
    private bool showingText;

    [SerializeField]
    private int oceanEdgeIndex;

    [SerializeField]
    private Faction playerFaction;
    public Faction PlayerFaction { get { return playerFaction; } }

    [SerializeField]
    private Faction[] factions; //England, France, Spain, Netherland, Portugal
    public Faction[] Factions { get { return factions; } }

    [SerializeField]
    private FactionData[] factionData;
    public FactionData[] FactionData { get { return factionData; } }

    [SerializeField]
    private GameObject landUnitPrefab;

    [SerializeField]
    private GameObject navalUnitPrefab;

    [SerializeField]
    private GameObject townPrefab;

    [SerializeField]
    private Unit curUnit;
    public Unit CurUnit { get { return curUnit; } set { curUnit = value; } }

    [SerializeField]
    private Unit curTarget;
    public Unit CurTarget { get { return curTarget; } set { curTarget = value; } }

    [SerializeField]
    private Unit curAiUnit;
    public Unit CurAiUnit { get { return curAiUnit; } set { curAiUnit = value; } }

    [SerializeField]
    private LandUnitData[] landUnitData;
    public LandUnitData[] LandUnitData { get { return landUnitData; } }

    [SerializeField]
    private NavalUnitData[] navalUnitData;
    public NavalUnitData[] NavalUnitData { get { return navalUnitData; } }

    [SerializeField]
    private bool playerTurn = true;
    public bool PlayerTurn { get { return playerTurn; } set { playerTurn = value; } }

    [SerializeField]
    private int gameTurn = 1;
    public int GameTurn { get { return gameTurn; } set { gameTurn = value; } }

    [SerializeField]
    private int nativeTownNum;

    [SerializeField]
    private Town curTown;
    public Town CurTown { get { return curTown; } set { curTown = value; } }

    public const int ARCTICNORTH = HEIGHT - 2; //58
    public const int ARCTICSOUTH = 2;

    public const int TUNDRANORTH = HEIGHT - 6; //54
    public const int TUNDRASOUTH = 6;

    public const int GRASSNORTH = HEIGHT - 12; //48
    public const int GRASSSOUTH = 12;

    public const int PRAIRIENORTH = HEIGHT - 20; //40
    public const int PRAIRIESOUTH = 20;

    public const int SAVANNANORTH = HEIGHT - 24; //36
    public const int SAVANNASOUTH = 24;

    public const int TROPICALNORTH = HEIGHT - 30; //30
    public const int TROPICALSOUTH = 30;

    [SerializeField]
    private ProductData[] productData;
    public ProductData[] ProductData { get { return productData; } }

    [SerializeField]
    private BuildingData[] buildingData;
    public BuildingData[] BuildingData { get { return buildingData; } }

    [SerializeField]
    private Sprite hammerIcon;
    public Sprite HammerIcon { get { return hammerIcon; } }

    [SerializeField]
    private int year = 1600;
    public int Year { get { return year; } set { year = value; } }

    [SerializeField]
    private Unit winner;

    [SerializeField]
    private Unit loser;

    [SerializeField]
    private Faction curForeignFaction; //cur Faction that player's meeting
    public Faction CurForeignFaction { get { return curForeignFaction; } set { curForeignFaction = value; } }

    private bool foundNewLand = false; //has player found a new world?
    public bool FoundNewLand { get { return foundNewLand; } set { foundNewLand = value; } }

    private bool firstTimeMakeLandfall = false;
    public bool FirstTimeMakeLandfall { get { return firstTimeMakeLandfall; } set { firstTimeMakeLandfall = value; } }

    private bool firstColonyFounded = false;
    public bool FirstColonyFounded { get { return firstColonyFounded; } }

    private bool pendingFirstColonyEvent = false;
    private NavalUnit recentlyReturnedShip = null;

    private bool firstTradeCompleted = false;
    public bool FirstTradeCompleted { get { return firstTradeCompleted; } }

    private int sugarSoldToEurope;
    public int SugarSoldToEurope { get { return sugarSoldToEurope; } }

    private int tobaccoSoldToEurope;
    public int TobaccoSoldToEurope { get { return tobaccoSoldToEurope; } }

    private int cottonSoldToEurope;
    public int CottonSoldToEurope { get { return cottonSoldToEurope; } }

    private bool kingQuestCompleted = false;
    public bool KingQuestCompleted { get { return kingQuestCompleted; } }

    public static GameManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetUpFaction();
        SelectPlayerFaction();
        DetermineOcean();
        GenerateAllHexes();

        GenerateAllEuropeanShips();
        GenerateAllEuropeanExplorerUnits();
        GenerateAllNativeTowns();
        GenerateAllNativeUnits();

        ShowFirstKingDialogText();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null || !playerTurn)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame && UIManager.instance != null)
        {
            UIManager ui = UIManager.instance;
            if (ui.OrderPanel != null && ui.OrderPanel.activeInHierarchy)
            {
                ui.ToggleOrderPanel(false);
                return;
            }
            if (ui.PurchaseShipPanel != null && ui.PurchaseShipPanel.activeInHierarchy)
            {
                ui.TogglePurchasePanel(false);
                return;
            }
            if (ui.TrainUnitPanel != null && ui.TrainUnitPanel.activeInHierarchy)
            {
                ui.ToggleTrainPanel(false);
                return;
            }
            if (ui.InEurope)
            {
                ui.ToggleEuropePanel(false);
                return;
            }
            if (ui.TownPanel != null && ui.TownPanel.activeInHierarchy)
            {
                ui.ToggleTownPanel(false);
                return;
            }
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
            EuropePanel();

        bool uiModalOpen = UIManager.instance != null &&
            ((UIManager.instance.TownPanel != null && UIManager.instance.TownPanel.activeInHierarchy) ||
             UIManager.instance.InEurope);

        if (uiModalOpen)
            return;

        if (Keyboard.current.iKey.wasPressedThisFrame)
            ToggleHexText();

        if (Keyboard.current.tabKey.wasPressedThisFrame)
            SelectNextPlayerUnit();

        if (Keyboard.current.backspaceKey.wasPressedThisFrame)
            Endturn();
    }

    private void GenerateAllHexes()
    {
        for (int x = 0; x < WIDTH; x++)
        {
            for (int y = 0; y < HEIGHT; y++)
            {
                Vector3 hexPos = grid.GetCellCenterWorld(new Vector3Int(x, y));
                //Debug.Log(hexPos);

                GameObject hexObj = Instantiate(hexPrefab, hexPos, Quaternion.identity, hexParent);
                Hex hex = hexObj.GetComponent<Hex>();

                int n = Random.Range(oceanEdgeIndex - 3, oceanEdgeIndex + 4);

                if (x >= n)
                    hex.HexInit(x, y, hexPos, this, 0);//Ocean
                else
                {
                    /*int i = Random.Range(1, hexData.Length);
                    hex.HexInit(x, y, hexPos, this, i);//Land*/
                    GenerateAllBiomes(x, y, hex, hexPos);//Land
                }

                //Debug.Log($"{x}:{y}");
                allHexes[x, y] = hex;
            }
        }
    }

    private void ToggleHexText()
    {
        foreach (Hex hex in allHexes)
            hex.ToggleAllBasicText(!showingText);

        showingText = !showingText;
    }

    private void DetermineOcean()
    {
        oceanEdgeIndex = WIDTH - Random.Range(7, 10);
        //Debug.Log($"min:{oceanEdgeIndex}");
    }

    private void SetUpFaction()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            factions[i].FactionInit(factionData[i]);
        }
    }

    public void SelectPlayerFaction()
    {
        int i = Settings.playerNationId;
        playerFaction = factions[i];
    }

    private void GenerateEuropeanShip(Faction faction, int yPos)
    {
        int x = WIDTH - 2; //near right edge of a map
        int y = yPos;
        Hex hex = allHexes[x, y];

        GameObject obj = Instantiate(navalUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        ship.UnitInit(this, faction, navalUnitData[0]); //Caravel
        ship.SetupPosition(hex);
        faction.Units.Add(ship); //First Unit of European nations is a ship

        if (faction == playerFaction)
        {
            ClearDarkFogAroundUnit(ship);
            SelectPlayerUnit(ship);
            CameraController.instance.MoveCamera(ship.CurPos);
            ship.Visible = true;
        }
        else
        {
            Hex destinationHex = FindNearestLandHexToLand(yPos);
            if (destinationHex != null)
                ship.SetUnitDestination(destinationHex);
        }
    }

    private void GenerateAllEuropeanShips()
    {
        int interval = HEIGHT / 5;
        int n = HEIGHT;

        List<int> spots = new List<int>();

        for (int i = 0; i < 5; i++)
        {
            n -= Random.Range(5, interval);
            spots.Add(n);
        }

        for (int i = 0; i < 5; i++)
        {
            int index = Random.Range(0, spots.Count);
            int yPosition = spots[index];
            spots.RemoveAt(index);
            GenerateEuropeanShip(factions[i], yPosition);
        }
    }

    public void ShowToggleBorder(Unit unit)
    {
        if (unit.Faction == playerFaction)
            unit.ToggleBorder(true, Color.green);
        else
            unit.ToggleBorder(true, Color.red);
    }

    public void ClearToggleBorder(Unit unit)
    {
        unit.ToggleBorder(false, Color.green);
    }

    public void FocusPlayerUnit(Unit unit)
    {
        ShowToggleBorder(unit);
    }

    public void ClearDarkFogAroundUnit(Unit unit)
    {
        if (unit == null)
            return;

        if (unit.CurHex == null)
            return;

        unit.CurHex.DiscoverHex();

        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, unit.CurHex);

        //Debug.Log(adjHexes.Count);

        foreach (Hex hex in adjHexes)
        {
            hex.DiscoverHex();
        }
    }

    public void SelectPlayerUnit(Unit unit)
    {
        if (unit == null)
            return;

        if (curUnit != null)
        {
            ClearToggleBorder(curUnit);
            curUnit.SetUnitToNormalLayerOrder();

            if (curUnit.UnitStatus == UnitStatus.OnBoard)
                curUnit.gameObject.SetActive(false);
        }

        if (unit is LandUnit landUnit && landUnit.UnitStatus == UnitStatus.OnBoard &&
            landUnit.TransportShip != null && landUnit.TransportShip.CurHex != null)
        {
            Hex shipHex = landUnit.TransportShip.CurHex;
            if (landUnit.CurHex != shipHex)
            {
                if (landUnit.CurHex != null)
                    landUnit.CurHex.UnitsInHex.Remove(landUnit);
                landUnit.SetupPosition(shipHex);
            }
            landUnit.transform.position = shipHex.Pos;
            landUnit.CurPos = shipHex.Pos;
        }

        if (unit.UnitType == UnitType.Land &&
            unit.UnitStatus != UnitStatus.WorkInField &&
            unit.UnitStatus != UnitStatus.WorkInTown &&
            unit.UnitStatus != UnitStatus.Hidden)
        {
            unit.gameObject.SetActive(true);
            unit.SetUnitToFrontLayerOrder();
        }

        curUnit = unit;

        if (unit.UnitStatus != UnitStatus.Hidden && unit.CurHex != null)
            CameraController.instance.MoveCamera(curUnit.transform.position);

        HideOtherLandUnits(curUnit);
        FocusPlayerUnit(curUnit);
        //Debug.Log(curUnit);
    }

    public bool CheckIfHexIsAdjacent(Hex centerHex, Hex targetHex)
    {
        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, centerHex);

        return (adjHexes.Contains(targetHex)) ? true : false;
    }

    public void LeaveSeenFogAroundUnit(Unit unit)
    {
        if (unit == null || unit.CurHex == null)
            return;

        unit.CurHex.SeenHex();

        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, unit.CurHex);

        //Debug.Log(adjHexes.Count);

        foreach (Hex hex in adjHexes)
        {
            hex.SeenHex();
        }
    }

    public void ClearDarkFogAroundEveryUnit(Faction faction)
    {
        if (faction == null)
            return;

        foreach (Unit unit in faction.Units)
        {
            if (unit == null || unit.CurHex == null || unit.UnitStatus == UnitStatus.Hidden)
                continue;

            //Debug.Log($"{unit.UnitName} discovers:");
            ClearDarkFogAroundUnit(unit);
        }

        if (faction.Towns != null)
        {
            foreach (Town town in faction.Towns)
            {
                if (town == null || town.CurHex == null)
                    continue;

                town.CurHex.DiscoverHex();
                foreach (Hex adjHex in HexCalculator.GetHexAround(allHexes, town.CurHex))
                {
                    adjHex.DiscoverHex();
                }
            }
        }
    }

    private void GenerateBiome(int x, int y, Hex hex, Vector3 hexPos, int defaultTerrain, List<int> otherTerrain)
    {
        int n = Random.Range(1, 101);

        if (n <= 50)
            hex.HexInit(x, y, hexPos, this, defaultTerrain);//Main Biome Land
        else
        {
            int i = Random.Range(0, otherTerrain.Count);
            hex.HexInit(x, y, hexPos, this, otherTerrain[i]);//Other Biome Land
        }
    }

    private void GenerateAllBiomes(int x, int y, Hex hex, Vector3 hexPos)
    {
        int n = Random.Range(1, 101);

        //Arctic
        if ((y >= 0 && y < ARCTICSOUTH) || (y >= ARCTICNORTH && y < HEIGHT))
        {
            GenerateBiome(x, y, hex, hexPos, 8, new List<int> { 5 });//Tundra
        }

        //Tundra
        else if ((y >= ARCTICSOUTH && y < TUNDRASOUTH) || (y >= TUNDRANORTH && y < ARCTICNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 5, new List<int> { 1 });//Grassland
        }

        //Grassland
        else if ((y >= TUNDRASOUTH && y < GRASSSOUTH) || (y >= GRASSNORTH && y < TUNDRANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 1, new List<int> { 2, 5 });//Prairie, Tundra
        }

        //Prairie
        else if ((y >= GRASSSOUTH && y < PRAIRIESOUTH) || (y >= PRAIRIENORTH && y < GRASSNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 2, new List<int> { 1, 3, 4 });//Grassland, Savanna, Plain
        }

        //Savanna
        else if ((y >= PRAIRIESOUTH && y < SAVANNASOUTH) || (y >= SAVANNANORTH && y < PRAIRIENORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 3, new List<int> { 1, 2, 4, 6 });//Grassland, Prairie, Plain, Desert
        }

        //Tropical
        else if ((y >= SAVANNASOUTH && y < TROPICALSOUTH) || (y >= 30 && y < SAVANNANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 4, new List<int> { 1, 7 });//Plain, Swamp
        }

        //**Special Conditions**
        //Hills
        if (n > 80)
        {
            hex.ClearForest();
            GenerateBiome(x, y, hex, hexPos, 9, new List<int> { 10 });//Mountains
        }
    }

    private void GeneratePassengerUnit(Faction faction, Hex hex, int unitId, bool show, NavalUnit ship)//ship passengers
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, ship.PassengerParent.transform);
        obj.transform.localPosition = Vector3.zero;
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);

        unit.UnitStatus = UnitStatus.OnBoard;
        unit.TransportShip = ship;
        obj.SetActive(false);

        faction.Units.Add(unit);
        ship.Passengers.Add(unit);
    }

    private void GenerateAllEuropeanExplorerUnits()
    {
        for (int i = 0; i < 5; i++)
        {
            NavalUnit firstShip = factions[i].Units[0].gameObject.GetComponent<NavalUnit>();

            GeneratePassengerUnit(factions[i], firstShip.CurHex, 1, false, firstShip); //Veteran Soldiers
            GeneratePassengerUnit(factions[i], firstShip.CurHex, 2, false, firstShip); //Hardy Pioneers
        }
    }

    private int FindIndexOfCurUnit()
    {
        if (playerFaction.Units.Contains(curUnit))
        {
            for (int i = 0; i < playerFaction.Units.Count; i++)
            {
                if (curUnit == playerFaction.Units[i])
                    return i;
            }
            return -1;
        }
        else
            return -1;
    }

    private void SelectNextPlayerUnit()
    {
        if (!playerTurn || playerFaction == null || playerFaction.Units == null || playerFaction.Units.Count == 0)
            return;

        int startIndex = FindIndexOfCurUnit();
        int count = playerFaction.Units.Count;

        for (int offset = 1; offset <= count; offset++)
        {
            int idx = (startIndex + offset) % count;
            Unit candidate = playerFaction.Units[idx];
            if (candidate == null || candidate.CurHex == null)
                continue;

            if (candidate.UnitStatus == UnitStatus.WorkInField ||
                candidate.UnitStatus == UnitStatus.WorkInTown ||
                candidate.UnitStatus == UnitStatus.Hidden ||
                candidate.UnitStatus == UnitStatus.ToBoard)
                continue;

            SelectPlayerUnit(candidate);
            return;
        }
    }

    public void GenerateTown(Faction faction, Hex curHex)
    {
        GameObject obj = Instantiate(townPrefab, curHex.Pos, Quaternion.identity, faction.TownParent);
        Town town = obj.GetComponent<Town>();

        town.TownInit(this, faction);
        town.CurHex = curHex;
        town.CurPos = town.CurHex.Pos;
        faction.Towns.Add(town);

        curHex.HasTown = true;
        curHex.Town = town;

        if (faction == playerFaction)
        {
            curTown = town;

            if (!firstColonyFounded)
            {
                firstColonyFounded = true;
                if (!playerTurn)
                    pendingFirstColonyEvent = true;
                else if (DialogManager.instance != null)
                    DialogManager.instance.ToggleFirstColonyEvent(true);
            }
        }
    }

    private void GenerateAllNativeTowns()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            nativeTownNum = Random.Range(5, 10);

            for (int j = 0; j < nativeTownNum; j++)
            {
                int landEdge = oceanEdgeIndex - 1;

                int x = Random.Range(0, landEdge);
                int y = Random.Range(0, HEIGHT);
                Hex hex = allHexes[x, y];

                if (hex.HasTown || HexCalculator.CheckIfHexAroundHasTown(allHexes, hex))
                    continue;

                if (hex.HexType == HexType.Mountains || hex.HexType == HexType.Ocean)
                    continue;

                if (hex.HexType != HexType.Ocean)
                    GenerateTown(factions[i], hex);
            }
        }
    }

    private void GenerateLandUnit(Faction faction, Hex hex, int unitId, bool show)//normal land units
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);
        unit.ShowHideSprite(show);

        faction.Units.Add(unit);
    }

    private void GenerateAllNativeUnits()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            foreach (Town town in factions[i].Towns)
            {
                int id = factions[i].IsTropicalNatives ? 4 : 3;  //Tropical or Plain Indians

                for (int j = 0; j < 2; j++)
                {
                    GenerateLandUnit(factions[i], town.CurHex, id, false);
                }
            }
        }
    }

    public void CheckUnitClearingLand(Faction faction, Unit unit)
    {
        if (unit != null && unit.UnitStatus == UnitStatus.Clearing && unit.CurHex != null)
        {
            unit.CurHex.ClearForest();
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    public void CheckUnitBuildingSettlement(Faction faction, Unit unit)
    {
        if (unit != null && unit.UnitStatus == UnitStatus.Building && unit.CurHex != null)
        {
            GenerateTown(faction, unit.CurHex);
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    public void ResetAllUnits(Faction faction)
    {
        if (faction == null || faction.Units == null)
            return;

        foreach (Unit unit in faction.Units)
        {
            if (unit == null)
                continue;

            CheckUnitClearingLand(faction, unit);
            CheckUnitBuildingSettlement(faction, unit);
            unit.MovePoint = unit.MovePointMax;
        }
    }

    public void SelectAiUnit(Unit unit)
    {
        //Debug.Log($"{unit.Faction}:{unit.UnitName}");

        if (curUnit != null)
            ClearToggleBorder(curUnit);

        if (curAiUnit != null)
            ClearToggleBorder(curAiUnit);

        curAiUnit = unit;
        //UpdateCanGoHex();

        if (curAiUnit != null && curAiUnit.Visible)
            FocusPlayerUnit(curAiUnit);
        //Debug.Log($"{curAiUnit.Faction}:{curAiUnit.UnitName}");
    }

    public void SelectPlayerFirstUnit()
    {
        if (playerFaction == null || playerFaction.Units == null || playerFaction.Units.Count == 0)
            return;

        Unit chosen = null;
        Unit fallback = null;

        foreach (Unit unit in playerFaction.Units)
        {
            if (unit == null || unit.CurHex == null)
                continue;

            if (unit.UnitStatus == UnitStatus.WorkInField ||
                unit.UnitStatus == UnitStatus.WorkInTown ||
                unit.UnitStatus == UnitStatus.Hidden ||
                unit.UnitStatus == UnitStatus.ToBoard)
                continue;

            if (fallback == null)
                fallback = unit;

            if (unit.UnitStatus != UnitStatus.OnBoard)
            {
                chosen = unit;
                break;
            }
        }

        if (chosen == null)
            chosen = fallback;

        if (chosen != null)
        {
            SelectPlayerUnit(chosen);
            CameraController.instance.MoveCamera(chosen.CurPos);
        }
        else if (curUnit != null)
        {
            ClearToggleBorder(curUnit);
            curUnit = null;
        }
    }

    public void Endturn()
    {
        if (playerTurn == false)
            return;

        if (curUnit != null)
            curUnit.ToggleBorder(false, Color.green);

        year++;
        DialogManager.instance.ToggleAiMoveDialog(true);

        UIManager.instance.CheckActiveUIPanel();
        EuropeManager.instance.UpdateShipInTransitTurn();

        Debug.Log("End Turn");
        playerTurn = false;
        AIManager.instance.StartAITurn();
    }

    public NavalUnit CheckIfHexHasOurShipToBoard(Hex hex, Faction faction)
    {
        if (hex == null || faction == null)
            return null;

        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit != null && unit.UnitType == UnitType.Naval && unit.Faction == faction)
            {
                NavalUnit ship = (NavalUnit)unit;
                if ((ship.Passengers.Count + ship.CargoList.Count) < ship.CargoHoldNum)
                    return ship;
            }
        }
        return null;
    }

    public void SetupCurrentTown(Town town)//setup town panel
    {
        curTown = town;
        Hex[] aroundHexes = HexCalculator.GetHexAroundToArray(allHexes, curTown.CurHex);

        UIManager.instance.ToggleTownPanel(true);
        UIManager.instance.SetupCurrentTown(curTown.CurHex, aroundHexes);
    }

    public void AccumulateStockAllTowns()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            for (int j = 0; j < factions[i].Towns.Count; j++)
            {
                factions[i].Towns[j].AccumulateToWarehouse();
            }
        }
    }

    public void StartNewTurn()
    {
        playerTurn = true;

        if (recentlyReturnedShip != null && recentlyReturnedShip.CurHex != null &&
            recentlyReturnedShip.UnitStatus != UnitStatus.Hidden)
        {
            SelectPlayerUnit(recentlyReturnedShip);
            CameraController.instance.MoveCamera(recentlyReturnedShip.CurPos);
            recentlyReturnedShip = null;
        }
        else
        {
            recentlyReturnedShip = null;
            SelectPlayerFirstUnit();
        }

        AccumulateStockAllTowns();

        EuropeManager.instance.RandomImmigrantsToNewWorld();

        EuropeManager.instance.ConsumeEUStock();

        DialogManager.instance.ToggleAiMoveDialog(false);

        if (pendingFirstColonyEvent)
        {
            pendingFirstColonyEvent = false;
            if (DialogManager.instance != null)
                DialogManager.instance.ToggleFirstColonyEvent(true);
        }
    }

    public void HideOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit == null || thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other != null && other.UnitType == UnitType.Land && other.Faction == playerFaction)
            {
                if (other != thisUnit)
                    other.gameObject.SetActive(false);
            }
        }
    }

    public void ShowOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit == null || thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other != null && other.UnitType == UnitType.Land && other.Faction == playerFaction)
            {
                if (other != thisUnit && (other.UnitStatus != UnitStatus.WorkInField && other.UnitStatus != UnitStatus.WorkInTown && other.UnitStatus != UnitStatus.OnBoard && other.UnitStatus != UnitStatus.Hidden))
                {
                    other.gameObject.SetActive(true);
                    return;
                }
            }
        }
    }

    public void EuropePanel()
    {
        UIManager.instance.CheckEuropePanel();
    }

    public void CheckShipToEurope()
    {
        //Debug.Log("Checking Ship");
        foreach (Unit unit in playerFaction.Units)
        {
            if (unit != null && unit.UnitType == UnitType.Naval && unit.CurHex != null && unit.UnitStatus != UnitStatus.Hidden)
            {
                if (unit.CurHex.X == WIDTH - 1)
                {
                    NavalUnit ship = (NavalUnit)unit;
                    CameraController.instance.MoveCamera(unit.CurPos);

                    //Debug.Log("Go to Europe?");
                    EuropeManager.instance.QuestionGoToEurope(ship);
                    return;
                }
            }
        }
    }

    private int GetPreferredReturnRow(NavalUnit ship)
    {
        if (ship != null && ship.LastReturnY >= 0 && ship.LastReturnY < HEIGHT)
            return ship.LastReturnY;

        if (playerFaction != null && playerFaction.Towns != null)
        {
            foreach (Town town in playerFaction.Towns)
            {
                if (town != null && town.CurHex != null)
                    return town.CurHex.Y;
            }
        }

        if (playerFaction != null && playerFaction.Units != null)
        {
            foreach (Unit u in playerFaction.Units)
            {
                if (u != null && u != ship && u.CurHex != null && u.UnitStatus != UnitStatus.Hidden)
                    return u.CurHex.Y;
            }
        }

        return HEIGHT / 2;
    }

    private Hex FindOceanReturnHex(int preferredY)
    {
        int clampedY = Mathf.Clamp(preferredY, 0, HEIGHT - 1);
        int[] candidateXs = { WIDTH - 2, WIDTH - 1 };

        for (int offset = 0; offset < HEIGHT; offset++)
        {
            int[] ys = offset == 0 ? new[] { clampedY } : new[] { clampedY + offset, clampedY - offset };
            foreach (int y in ys)
            {
                if (y < 0 || y >= HEIGHT)
                    continue;

                foreach (int x in candidateXs)
                {
                    Hex candidate = allHexes[x, y];
                    if (candidate != null && candidate.HexType == HexType.Ocean)
                        return candidate;
                }
            }
        }

        return allHexes[WIDTH - 2, clampedY];
    }

    private void MoveEuropeanShip(NavalUnit ship)
    {
        if (ship == null)
            return;

        int preferredY = GetPreferredReturnRow(ship);
        Hex hex = FindOceanReturnHex(preferredY);

        Debug.Log($"Return Ship Position: {hex.X},{hex.Y} ({hex.Pos})");

        if (ship.CurHex != null && ship.CurHex != hex)
            ship.CurHex.UnitsInHex.Remove(ship);

        ship.UnitStatus = UnitStatus.None;
        ship.MovePoint = ship.MovePointMax;
        ship.SetupPosition(hex);
        ship.gameObject.transform.position = hex.Pos;
        ship.CurPos = hex.Pos;
        ship.gameObject.SetActive(true);
        ship.Visible = true;
        ship.ShowHideSprite(true);

        // Sync every onboard passenger to the ship's arrival hex and transform
        foreach (LandUnit passenger in ship.Passengers)
        {
            if (passenger == null)
                continue;

            if (passenger.CurHex != null && passenger.CurHex != hex)
                passenger.CurHex.UnitsInHex.Remove(passenger);

            if (ship.PassengerParent != null)
            {
                passenger.transform.SetParent(ship.PassengerParent.transform, false);
                passenger.transform.localPosition = Vector3.zero;
            }

            passenger.transform.position = hex.Pos;
            passenger.SetupPosition(hex);
            passenger.UnitStatus = UnitStatus.OnBoard;
            passenger.TransportShip = ship;
            passenger.MovePoint = passenger.MovePointMax;
            passenger.ChangeStatusIcon();
            passenger.gameObject.SetActive(false);
        }

        ClearDarkFogAroundUnit(ship);
        recentlyReturnedShip = ship;
        SelectPlayerUnit(ship);
        CameraController.instance.MoveCamera(ship.CurPos);
    }

    public void CheckToGenerateShipFromEurope(NavalUnit ship)
    {
        if (ship == null)
            return;

        if (!playerFaction.Units.Contains(ship))
            playerFaction.Units.Add(ship);

        MoveEuropeanShip(ship);
    }

    private IEnumerator ShowCasualtyReportWait(float seconds)
    {
        //attacking animation
        yield return new WaitForSeconds(seconds);
        Debug.Log("Show Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(true);
    }

    private void CalculateCombatLogic(Unit ourUnit, Unit enemyUnit, out Unit combatWinner, out Unit combatLoser)
    {
        int ourStr = ourUnit.Strength;
        int enemyStr = enemyUnit.Strength;

        if (ourUnit.CurHex != null && ourUnit.CurHex.HasTown && ourUnit.CurHex.Town != null &&
            ourUnit.CurHex.Town.Faction == ourUnit.Faction && ourUnit.CurHex.Town.HasBuilding(BuildingType.Stockade))
            ourStr += 2;

        if (enemyUnit.CurHex != null && enemyUnit.CurHex.HasTown && enemyUnit.CurHex.Town != null &&
            enemyUnit.CurHex.Town.Faction == enemyUnit.Faction && enemyUnit.CurHex.Town.HasBuilding(BuildingType.Stockade))
            enemyStr += 2;

        if (ourStr > enemyStr)
        {
            combatWinner = ourUnit;
            combatLoser = enemyUnit;
        }
        else if (ourStr < enemyStr)
        {
            combatWinner = enemyUnit;
            combatLoser = ourUnit;
        }
        else//draw
        {
            int n = Random.Range(0, 2);

            if (n == 0)
            {
                combatWinner = ourUnit;
                combatLoser = enemyUnit;
            }
            else
            {
                combatWinner = enemyUnit;
                combatLoser = ourUnit;
            }
        }
    }

    public void SetupDeadUnit(Unit deadUnit)
    {
        if (deadUnit == null)
            return;

        Faction faction = deadUnit.Faction;
        Hex hex = deadUnit.CurHex;

        if (deadUnit.UnitType == UnitType.Naval)
        {
            NavalUnit ship = (NavalUnit)deadUnit;

            foreach (LandUnit passenger in ship.Passengers)
            {
                if (passenger == null)
                    continue;

                if (hex != null && hex.UnitsInHex.Contains(passenger))
                    hex.UnitsInHex.Remove(passenger);

                if (faction != null)
                    faction.Units.Remove(passenger);

                if (passenger.gameObject != null)
                    Destroy(passenger.gameObject);
            }
        }

        if (hex != null && hex.UnitsInHex.Contains(deadUnit))
            hex.UnitsInHex.Remove(deadUnit);

        if (faction != null)
            faction.Units.Remove(deadUnit);

        if (deadUnit.gameObject != null)
            Destroy(deadUnit.gameObject);
    }

    private void ShowMilitaryResultDialog(Unit combatWinner, Unit combatLoser)
    {
        if (combatWinner == null || combatLoser == null)
            return;

        Unit playerUnit = null;

        if (combatWinner.Faction == playerFaction)
            playerUnit = combatWinner;
        else if (combatLoser.Faction == playerFaction)
            playerUnit = combatLoser;

        if (playerUnit != null)
        {
            if (playerUnit.UnitType == UnitType.Naval)
                DialogManager.instance.ShowNavalCombatResult(combatWinner, combatLoser);
            else
                DialogManager.instance.ShowArmyCombatResult(combatWinner, combatLoser);
        }
        else if ((combatWinner.Faction != null && combatWinner.Faction.MetByPlayer) ||
                 (combatLoser.Faction != null && combatLoser.Faction.MetByPlayer))
            DialogManager.instance.ShowScoutCombatResult(combatWinner, combatLoser);
    }

    private IEnumerator ShowUnitDies(float seconds, Unit combatWinner, Unit combatLoser)
    {
        yield return new WaitForSeconds(seconds);
        Debug.Log("Hide Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(false);

        //loser dies animation
        Debug.Log("Animation");

        SetupDeadUnit(combatLoser);
        ShowMilitaryResultDialog(combatWinner, combatLoser);
    }

    public void StartCombat(Unit attacker, Unit defender)
    {
        if (attacker == null || defender == null)
            return;

        bool involvesPlayer = attacker.Faction == playerFaction || defender.Faction == playerFaction;
        bool eitherVisible = attacker.Visible || defender.Visible ||
            (attacker.CurHex != null && attacker.CurHex.Visible) ||
            (defender.CurHex != null && defender.CurHex.Visible);

        CalculateCombatLogic(attacker, defender, out Unit combatWinner, out Unit combatLoser);

        if (!involvesPlayer && !eitherVisible)
        {
            SetupDeadUnit(combatLoser);
            return;
        }

        DialogManager.instance.CombatAnalysisInit(attacker, defender);

        if (involvesPlayer)
            StartCoroutine(ShowCasualtyReportWait(0.5f));

        StartCoroutine(ShowUnitDies(4f, combatWinner, combatLoser));
    }

    public void ShowFirstKingDialogText()
    {
        DialogManager.instance.ShowFirstKingQuestDialogText();
    }

    public bool CheckIfAroundHexHasTown(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasTown(allHexes, hex);
    }

    public void CheckUnmetFaction(Unit unit)
    {
        Faction faction = null;

        if (unit.Faction == playerFaction)
            faction = HexCalculator.CheckNeverMetFaction(allHexes, unit);
        else if (unit.Faction.MetByPlayer == false)
            faction = HexCalculator.UnMetFactionCheckForPlayer(allHexes, unit);

        if (faction != null)
        {
            curForeignFaction = faction;
            DialogManager.instance.ToggleForeignDialog(true);
        }
    }

    //Ship bought from Europe (off-map until it sails to the New World)
    public NavalUnit GenerateHiddenShip(int id)
    {
        GameObject obj = Instantiate(navalUnitPrefab, Vector3.zero, Quaternion.identity, playerFaction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        ship.UnitInit(this, playerFaction, navalUnitData[id]);
        ship.CurHex = null;
        ship.CurPos = Vector2.zero;
        ship.UnitStatus = UnitStatus.Hidden;
        obj.SetActive(false);

        playerFaction.Units.Add(ship);

        return ship;
    }

    public bool CheckShipPriceAndMoney(int i)
    {
        if (playerFaction.Money < navalUnitData[i].price)
            return false;
        else
            return true;
    }

    public void PayShipPrice(int i)
    {
        playerFaction.Money -= navalUnitData[i].price;
    }

    public bool CheckLandUnitPriceAndMoney(int i)
    {
        if (playerFaction.Money < landUnitData[i].price)
            return false;
        else
            return true;
    }

    //Land Unit bought/recruited in Europe (off-map until shipped to the New World)
    public LandUnit GenerateHiddenLandUnit(int id)
    {
        GameObject obj = Instantiate(landUnitPrefab, Vector3.zero, Quaternion.identity, playerFaction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, playerFaction, landUnitData[id]);
        unit.CurHex = null;
        unit.CurPos = Vector2.zero;
        unit.UnitStatus = UnitStatus.Hidden;
        obj.SetActive(false);

        playerFaction.Units.Add(unit);

        return unit;
    }

    public void PayUnitPrice(int i)
    {
        playerFaction.Money -= landUnitData[i].price;
    }

    public void CheckIfPassengerReadyToBoardShip(NavalUnit ship, Hex hex, Faction faction)
    {
        List<Unit> unitsToRemove = new List<Unit>();

        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Land && unit.UnitStatus == UnitStatus.ToBoard)
            {
                if ((ship.Passengers.Count + ship.CargoList.Count) < ship.CargoHoldNum)
                {
                    LandUnit landUnit = (LandUnit)unit;
                    landUnit.BoardingShip(ship);
                    landUnit.gameObject.SetActive(false);
                    unitsToRemove.Add(unit);
                }
            }
        }

        foreach (Unit unit in unitsToRemove)
            hex.UnitsInHex.Remove(unit);
    }

    public void CheckPassengerArriving(NavalUnit ship, Hex hex, Faction faction)
    {
        if (ship == null || hex == null || faction == null)
            return;

        foreach (LandUnit unit in ship.Passengers)
        {
            if (unit == null)
                continue;

            if (unit.CurHex != null && unit.CurHex != hex)
                unit.CurHex.UnitsInHex.Remove(unit);

            //ArriveAtPort
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
            unit.transform.SetParent(faction.UnitParent.transform, false);
            unit.transform.position = hex.Pos;
            unit.SetupPosition(hex);
            unit.TransportShip = null;
        }
        ship.Passengers.Clear();
    }

    private Hex FindNearestLandHexToLand(int y)
    {
        int min = oceanEdgeIndex - 3;
        int max = oceanEdgeIndex + 4;

        Hex destHex = null;

        for (int x = min; x <= max; x++)
        {
            //Debug.Log($"checking:{x},{y}");
            if (allHexes[x, y].HexType != HexType.Ocean)
            {
                //Debug.Log($"found:{x},{y}");
                destHex = allHexes[x, y];
            }
        }
        return destHex;
    }

    public int GetIfProductIDDoubledFromExpert(Hex hex)
    {
        LandUnit landUnit = (LandUnit)hex.Labor;
        if (landUnit == null)
            return -1;

        int productID = -1;

        switch (landUnit.LandUnitType)
        {
            case LandUnitType.Farmers:
                if (hex.HexType != HexType.Ocean)
                    productID = 0;//Corn
                break;
            case LandUnitType.Fishermen:
                if (hex.HexType == HexType.Ocean)
                    productID = 0;//Fish
                break;
            case LandUnitType.SugarPlanters:
                productID = 1;
                break;
            case LandUnitType.TobaccoPlanters:
                productID = 2;
                break;
            case LandUnitType.CottonPlanters:
                productID = 3;
                break;
            case LandUnitType.FurTrappers:
                productID = 4;
                break;
            case LandUnitType.Lumberjacks:
                productID = 5;
                break;
            case LandUnitType.OreMiners:
                productID = 6;
                break;
            case LandUnitType.SilverMiners:
                productID = 7;
                break;
            case LandUnitType.Ranchers:
                productID = 8;
                break;
            case LandUnitType.RumDistillers:
                productID = 9;
                break;
            case LandUnitType.Tobacconists:
                productID = 10;
                break;
            case LandUnitType.CottonWeavers:
                productID = 11;
                break;
            case LandUnitType.FurTraders:
                productID = 12;
                break;
            case LandUnitType.Blacksmiths:
                productID = 14;
                break;
            case LandUnitType.Gunsmiths:
                productID = 15;
                break;
            case LandUnitType.Carpenters:
                productID = 16;//Hammers
                break;
            case LandUnitType.FirebrandPreachers:
                productID = 17;//Crosses
                break;
            case LandUnitType.Statesmen:
                productID = 18;//Bells
                break;
        }
        return productID;
    }

    public void ToAttackNationAtPeace(Unit defender)
    {
        if (defender.Faction != null)
        {
            curForeignFaction = defender.Faction;
            curTarget = defender;
            DialogManager.instance.ToggleArmyDialog(true);
            DialogManager.instance.WhetherToDeclareWarOnNation();
        }
    }

    public bool CheckIfHexAroundHasLand(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasLand(allHexes, hex);
    }

    public void CheckIfFoundNewLand(Hex hex)
    {
        if (foundNewLand == false)
        {
            if (CheckIfHexAroundHasLand(hex))
            {
                DialogManager.instance.ToggleNewLandEvent(true);
                foundNewLand = true;
            }
        }
    }

    public void CheckIfFirstTimeMakeLandfall(Hex hex)
    {
        if (firstTimeMakeLandfall == false && hex.HexType != HexType.Ocean)
        {
            DialogManager.instance.ToggleMakeLandfallEvent(true);
            firstTimeMakeLandfall = true;
        }
    }

    public BuildingData GetBuildingData(BuildingType type)
    {
        if (buildingData == null)
            return null;

        foreach (BuildingData b in buildingData)
        {
            if (b != null && b.buildingType == type)
                return b;
        }
        return null;
    }

    public int GetBuildingWorkerOutput(LandUnit worker, BuildingData data)
    {
        if (worker == null || data == null)
            return 0;

        int rate = data.baseRatePerWorker > 0 ? data.baseRatePerWorker : 3;
        if (data.hasExpert && worker.LandUnitType == data.expertUnitType)
            return rate * 2;
        if (worker.LandUnitType == LandUnitType.PettyCriminals)
            return Mathf.Max(1, rate - 1);
        return rate;
    }

    public void RecordEuropeSale(int productId, int quantity)
    {
        if (quantity <= 0)
            return;

        if (!firstTradeCompleted)
        {
            firstTradeCompleted = true;
            if (DialogManager.instance != null)
                DialogManager.instance.ToggleFirstTradeEvent(true);
        }

        if (productId == 1) sugarSoldToEurope += quantity;
        else if (productId == 2) tobaccoSoldToEurope += quantity;
        else if (productId == 3) cottonSoldToEurope += quantity;

        if (!kingQuestCompleted &&
            sugarSoldToEurope >= 10 &&
            tobaccoSoldToEurope >= 10 &&
            cottonSoldToEurope >= 10)
        {
            kingQuestCompleted = true;
            playerFaction.Money += 500;
            if (UIManager.instance != null)
            {
                UIManager.instance.UpdateMoneyText();
                UIManager.instance.UpdateMoneyEuropeText();
            }
            if (DialogManager.instance != null)
                DialogManager.instance.ShowKingQuestCompletedDialog();
        }
    }

    public LandUnit SpawnFreeColonistInTown(Town town)
    {
        if (town == null || town.CurHex == null || landUnitData == null || landUnitData.Length == 0)
            return null;

        GameObject obj = Instantiate(landUnitPrefab, town.CurHex.Pos, Quaternion.identity, town.Faction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();
        unit.UnitInit(this, UIManager.instance, town.Faction, landUnitData[0]);
        unit.SetupPosition(town.CurHex);
        town.Faction.Units.Add(unit);
        if (curUnit != null && curUnit.CurHex == town.CurHex)
            obj.SetActive(false);

        if (DialogManager.instance != null)
            DialogManager.instance.ShowColonyNotice($"Population grew in <color=yellow>{town.TownName}</color>! A new <color=yellow>Free Colonist</color> is ready.");

        return unit;
    }

    public void PromoteColonistToExpert(LandUnit worker, int newLandUnitDataId)
    {
        if (worker == null || landUnitData == null || newLandUnitDataId < 0 || newLandUnitDataId >= landUnitData.Length)
            return;

        Hex prevHex = worker.CurHex;
        UnitStatus prevStatus = worker.UnitStatus;
        worker.UnitInit(this, UIManager.instance, worker.Faction, landUnitData[newLandUnitDataId]);
        if (prevHex != null)
            worker.SetupPosition(prevHex);
        worker.UnitStatus = prevStatus;
    }

    public void SelectNextPlayerUnitPublic()
    {
        if (!playerTurn)
            return;

        SelectNextPlayerUnit();
    }

    public void TriggerClearForest()
    {
        if (!playerTurn)
            return;

        if (curUnit is LandUnit lu)
            lu.ClearingLand();
    }

    public void TriggerBuildSettlement()
    {
        if (!playerTurn)
            return;

        if (curUnit is LandUnit lu)
            lu.BuildSettlement();
    }

    public void OpenCurrentHexTown()
    {
        if (!playerTurn)
            return;

        if (UIManager.instance != null &&
            (UIManager.instance.InEurope ||
             (UIManager.instance.TownPanel != null && UIManager.instance.TownPanel.activeInHierarchy)))
        {
            return;
        }

        if (curUnit != null && curUnit.CurHex != null && curUnit.CurHex.HasTown &&
            curUnit.CurHex.Town != null && curUnit.CurHex.Town.Faction == playerFaction)
        {
            SetupCurrentTown(curUnit.CurHex.Town);
        }
    }
}
