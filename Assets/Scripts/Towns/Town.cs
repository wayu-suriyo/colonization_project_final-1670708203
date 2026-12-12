using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Town : MonoBehaviour, IPointerClickHandler
{
    public const int FOOD_GROWTH_THRESHOLD = 100;
    public const int CROSS_IMMIGRANT_THRESHOLD = 20;

    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    private string townName;
    public string TownName { get { return townName; } set { townName = value; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    private int[] warehouse = new int[16];
    public int[] Warehouse { get { return warehouse; } set { warehouse = value; } }

    [SerializeField]
    private int[] totalYieldThisTurn = new int[16]; //no. of all resource production this turn
    public int[] TotalYieldThisTurn { get { return totalYieldThisTurn; } set { totalYieldThisTurn = value; } }

    [SerializeField]
    private int crossNum; //no. of crosses produced in this turn
    public int CrossNum { get { return crossNum; } set { crossNum = value; } }

    [SerializeField]
    private int bellNum; //no. of bells produced in this turn
    public int BellNum { get { return bellNum; } set { bellNum = value; } }

    [Header("Buildings & Colony Production")]
    [SerializeField]
    private List<TownBuildingState> buildings = new List<TownBuildingState>();
    public List<TownBuildingState> Buildings { get { return buildings; } }

    [SerializeField]
    private int hammersStored;
    public int HammersStored { get { return hammersStored; } set { hammersStored = value; } }

    [SerializeField]
    private BuildingType currentBuildTarget = BuildingType.Dock;
    public BuildingType CurrentBuildTarget { get { return currentBuildTarget; } set { currentBuildTarget = value; } }

    [SerializeField]
    private int crossesStored;
    public int CrossesStored { get { return crossesStored; } set { crossesStored = value; } }

    [SerializeField]
    private int bellsStored;
    public int BellsStored { get { return bellsStored; } set { bellsStored = value; } }

    public int StorageCap => HasBuilding(BuildingType.Warehouse) ? 300 : 100;

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
        townName = GenerateColonyName(fact);
        InitBuildings();
    }

    private string GenerateColonyName(Faction fact)
    {
        int idx = fact.Towns.Count;
        string[] names;
        switch (fact.Nation)
        {
            case Nation.England: names = new[] { "Jamestown", "Plymouth", "Boston", "New London" }; break;
            case Nation.France: names = new[] { "Quebec", "Montreal", "New Orleans", "Port Royal" }; break;
            case Nation.Spain: names = new[] { "Santo Domingo", "Havana", "Veracruz", "Lima" }; break;
            case Nation.Netherland: names = new[] { "New Amsterdam", "Fort Orange", "Willemstad", "Curacao" }; break;
            case Nation.Portugal: names = new[] { "Sao Vicente", "Salvador", "Recife", "Rio de Janeiro" }; break;
            default: return $"{fact.Nation} Village {idx + 1}";
        }
        return idx < names.Length ? names[idx] : $"{fact.Nation} Colony {idx + 1}";
    }

    private void InitBuildings()
    {
        buildings.Clear();
        if (gameManager == null || gameManager.BuildingData == null)
            return;

        bool firstUnbuiltSet = false;
        foreach (BuildingData data in gameManager.BuildingData)
        {
            if (data == null) continue;
            TownBuildingState st = new TownBuildingState
            {
                buildingType = data.buildingType,
                isBuilt = data.isStarterBuilding,
                trainingProgress = 0
            };
            buildings.Add(st);
            if (!st.isBuilt && !firstUnbuiltSet)
            {
                currentBuildTarget = data.buildingType;
                firstUnbuiltSet = true;
            }
        }
    }

    public TownBuildingState GetBuildingState(BuildingType type)
    {
        foreach (TownBuildingState st in buildings)
        {
            if (st.buildingType == type)
                return st;
        }
        return null;
    }

    public bool HasBuilding(BuildingType type)
    {
        TownBuildingState st = GetBuildingState(type);
        return st != null && st.isBuilt;
    }

    public void SelectBuildTarget(BuildingType type)
    {
        TownBuildingState st = GetBuildingState(type);
        if (st != null && !st.isBuilt)
            currentBuildTarget = type;
    }

    public int GetBuildingOutputPerTurn(BuildingData data)
    {
        if (data == null || gameManager == null)
            return 0;

        TownBuildingState st = GetBuildingState(data.buildingType);
        if (st == null || !st.isBuilt)
            return 0;

        int total = 0;
        for (int i = st.assignedWorkers.Count - 1; i >= 0; i--)
        {
            LandUnit w = st.assignedWorkers[i];
            if (w == null)
            {
                st.assignedWorkers.RemoveAt(i);
                continue;
            }
            total += gameManager.GetBuildingWorkerOutput(w, data);
        }
        return total;
    }

    public bool RushBuildCurrentTarget()
    {
        if (gameManager == null || faction == null)
            return false;

        TownBuildingState targetState = GetBuildingState(currentBuildTarget);
        BuildingData targetData = gameManager.GetBuildingData(currentBuildTarget);
        if (targetState == null || targetData == null || targetState.isBuilt)
            return false;

        if (faction.Money < targetData.goldRushCost)
            return false;

        faction.Money -= targetData.goldRushCost;
        targetState.isBuilt = true;
        hammersStored = 0;
        SelectNextUnbuiltTarget();
        return true;
    }

    private void SelectNextUnbuiltTarget()
    {
        foreach (TownBuildingState st in buildings)
        {
            if (!st.isBuilt)
            {
                currentBuildTarget = st.buildingType;
                return;
            }
        }
    }

    public void AccumulateToWarehouse()
    {
        for (int i = 0; i < 16; i++)
        {
            warehouse[i] += totalYieldThisTurn[i];
        }

        ProcessEndOfTurnSystems();

        int cap = StorageCap;
        for (int i = 0; i < 16; i++)
        {
            if (warehouse[i] < 0) warehouse[i] = 0;
            if (warehouse[i] > cap) warehouse[i] = cap;
        }
    }

    private void ProcessEndOfTurnSystems()
    {
        if (gameManager == null || gameManager.BuildingData == null || buildings == null || buildings.Count == 0)
            return;

        if (!faction.IsEuropean)
            return;

        // 1. Manufacturing buildings (6 raw-to-manufactured chains)
        foreach (BuildingData data in gameManager.BuildingData)
        {
            if (data == null || data.inputProductId < 0 || data.outputProductId < 0)
                continue;

            int capacity = GetBuildingOutputPerTurn(data);
            if (capacity <= 0)
                continue;

            int consumed = Mathf.Min(warehouse[data.inputProductId], capacity);
            if (consumed > 0)
            {
                warehouse[data.inputProductId] -= consumed;
                warehouse[data.outputProductId] += consumed;
            }
        }

        // 2. Carpenter's Shop: Lumber -> Hammers -> Construct queued building
        BuildingData carpData = gameManager.GetBuildingData(BuildingType.CarpentersShop);
        if (carpData != null)
        {
            int hammerCap = GetBuildingOutputPerTurn(carpData);
            if (hammerCap > 0 && warehouse[5] > 0)
            {
                int used = Mathf.Min(warehouse[5], hammerCap);
                warehouse[5] -= used;
                hammersStored += used;
            }
        }

        TownBuildingState buildTargetState = GetBuildingState(currentBuildTarget);
        BuildingData buildTargetData = gameManager.GetBuildingData(currentBuildTarget);
        if (buildTargetState != null && buildTargetData != null && !buildTargetState.isBuilt)
        {
            if (hammersStored >= buildTargetData.hammerCost)
            {
                hammersStored -= buildTargetData.hammerCost;
                buildTargetState.isBuilt = true;
                SelectNextUnbuiltTarget();
                if (faction == gameManager.PlayerFaction && DialogManager.instance != null)
                    DialogManager.instance.ShowColonyNotice($"<color=yellow>{townName}</color> completed construction of <color=yellow>{buildTargetData.buildingName}</color>!");
            }
        }

        // 3. Town Hall (+50% with Printing Press) -> Liberty Bells
        BuildingData hallData = gameManager.GetBuildingData(BuildingType.TownHall);
        int bells = 1 + GetBuildingOutputPerTurn(hallData);
        if (HasBuilding(BuildingType.PrintingPress))
            bells = Mathf.CeilToInt(bells * 1.5f);
        bellNum = bells;
        bellsStored += bells;

        // 4. Church -> Crosses -> Guaranteed European Immigrant
        if (HasBuilding(BuildingType.Church))
        {
            BuildingData churchData = gameManager.GetBuildingData(BuildingType.Church);
            int crosses = 2 + GetBuildingOutputPerTurn(churchData);
            crossNum = crosses;
            crossesStored += crosses;
            while (crossesStored >= CROSS_IMMIGRANT_THRESHOLD && faction == gameManager.PlayerFaction)
            {
                crossesStored -= CROSS_IMMIGRANT_THRESHOLD;
                if (EuropeManager.instance != null)
                    EuropeManager.instance.SpawnGuaranteedImmigrant();
            }
        }
        else
        {
            crossNum = 0;
        }

        // 5. Stable -> Breed Horses (+2/turn when >= 2 horses & >= 10 food)
        if (HasBuilding(BuildingType.Stable) && warehouse[8] >= 2 && warehouse[0] >= 10)
        {
            warehouse[8] += 2;
        }

        // 6. Schoolhouse -> Train Free Colonist / Criminal into Expert in 3 turns
        TownBuildingState schoolState = GetBuildingState(BuildingType.Schoolhouse);
        if (schoolState != null && schoolState.isBuilt && schoolState.assignedWorkers.Count > 0)
        {
            LandUnit trainee = schoolState.assignedWorkers[0];
            if (trainee != null && (trainee.LandUnitType == LandUnitType.FreeColonists || trainee.LandUnitType == LandUnitType.PettyCriminals))
            {
                schoolState.trainingProgress++;
                if (schoolState.trainingProgress >= 3)
                {
                    schoolState.trainingProgress = 0;
                    int[] expertIds = { 6, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18, 19 };
                    int newId = expertIds[Random.Range(0, expertIds.Length)];
                    if (newId < gameManager.LandUnitData.Length)
                    {
                        gameManager.PromoteColonistToExpert(trainee, newId);
                        if (faction == gameManager.PlayerFaction && DialogManager.instance != null)
                            DialogManager.instance.ShowColonyNotice($"Schoolhouse in <color=yellow>{townName}</color> graduated a new <color=yellow>{trainee.UnitName}</color>!");
                    }
                }
            }
        }

        // 7. Custom House -> Auto-sell manufactured goods above 20 units
        if (HasBuilding(BuildingType.CustomHouse) && faction == gameManager.PlayerFaction && EuropeManager.instance != null)
        {
            for (int i = 9; i <= 15; i++)
            {
                if (warehouse[i] > 20)
                {
                    int excess = warehouse[i] - 20;
                    int price = EuropeManager.instance.EuropeStocks[i].BidPrice;
                    faction.Money += excess * price;
                    warehouse[i] = 20;
                    gameManager.RecordEuropeSale(i, excess);
                }
            }
        }

        // 8. Colony Population Growth (100 Food -> New Free Colonist)
        if (faction == gameManager.PlayerFaction && warehouse[0] >= FOOD_GROWTH_THRESHOLD)
        {
            warehouse[0] -= FOOD_GROWTH_THRESHOLD;
            gameManager.SpawnFreeColonistInTown(this);
        }
    }

    public string BuildLedgerSummary()
    {
        if (gameManager == null || gameManager.BuildingData == null)
            return "";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        bool anyChain = false;
        foreach (BuildingData data in gameManager.BuildingData)
        {
            if (data == null || data.inputProductId < 0 || data.outputProductId < 0)
                continue;
            int rate = GetBuildingOutputPerTurn(data);
            if (rate > 0)
            {
                string inName = gameManager.ProductData[data.inputProductId].productName;
                string outName = gameManager.ProductData[data.outputProductId].productName;
                sb.AppendLine($"• {inName} → {outName}: <color=#A6F7A6>+{rate}/turn</color>");
                anyChain = true;
            }
        }

        BuildingData carp = gameManager.GetBuildingData(BuildingType.CarpentersShop);
        int hRate = GetBuildingOutputPerTurn(carp);
        if (hRate > 0)
        {
            sb.AppendLine($"• Lumber → Hammers: <color=#FFD700>+{hRate}/turn</color>");
            anyChain = true;
        }

        if (!anyChain)
            sb.AppendLine("<color=#CCCCCC>Drag colonists onto built workshops or hex tiles to produce.</color>");

        return sb.ToString().TrimEnd();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameManager == null || !gameManager.PlayerTurn)
            return;

        //Debug.Log("Mouse Click");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (faction == gameManager.PlayerFaction)
                gameManager.SetupCurrentTown(this);
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (gameManager.CurUnit == null || gameManager.CurUnit.CurHex == null || curHex == null)
                return;

            //Debug.Log($"To Move Hex:{curHex.X}, {curHex.Y}");
            if (gameManager.CheckIfHexIsAdjacent(gameManager.CurUnit.CurHex, curHex))
            {
                if (faction == gameManager.PlayerFaction)//same side unit
                {
                    //Debug.Log("True");
                    gameManager.CurUnit.PrepareMoveToHex(curHex);
                }
                else//diff side unit
                {
                    //Debug.Log($"{gameMgr.CurUnit} Attacks {townName}");
                }
            }
        }
    }
}
