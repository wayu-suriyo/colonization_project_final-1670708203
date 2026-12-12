using UnityEngine;
using UnityEngine.InputSystem;

public enum LandUnitType
{
    FreeColonists,
    VeteranSoldiers,
    HardyPioneers,
    PlainIndians,
    TropicalIndians,
    SeasonedScouts,
    Farmers,
    Fishermen,
    Lumberjacks,
    Carpenters,
    OreMiners,
    Blacksmiths,
    SugarPlanters,
    TobaccoPlanters,
    CottonPlanters,
    FurTrappers,
    SilverMiners,
    Ranchers,
    RumDistillers,
    Tobacconists,
    CottonWeavers,
    FurTraders,
    Missionaries,
    FirebrandPreachers,
    Statesmen,
    Gunsmiths,
    PettyCriminals
}

public class LandUnit : Unit
{
    [SerializeField]
    private LandUnitType landUnitType;
    public LandUnitType LandUnitType { get { return landUnitType; } set { landUnitType = value; } }

    [SerializeField]
    private int toolsNum; //max 100
    public int ToolsNum { get { return toolsNum; } set { toolsNum = value; } }

    [SerializeField]
    private int musketsNum; //max 50
    public int MusketsNum { get { return musketsNum; } set { musketsNum = value; } }

    [SerializeField]
    private int horseNum; //max 50
    public int HorseNum { get { return horseNum; } set { horseNum = value; } }

    [SerializeField]
    private bool armed = false;
    public bool Armed { get { return armed; } set { armed = value; } }

    [SerializeField]
    private bool hasMusket = false;
    public bool HasMusket { get { return hasMusket; } set { hasMusket = value; } }

    [SerializeField]
    private bool hasHorse = false;
    public bool HasHorse { get { return hasHorse; } set { hasHorse = value; } }

    [SerializeField]
    private NavalUnit transportShip;
    public NavalUnit TransportShip { get { return transportShip; } set { transportShip = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (Keyboard.current == null || gameMgr == null || !gameMgr.PlayerTurn)
            return;

        bool modalOpen = uiMgr != null &&
            (uiMgr.InEurope || (uiMgr.TownPanel != null && uiMgr.TownPanel.activeInHierarchy));
        if (modalOpen)
            return;

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                BuildSettlement();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                ClearingLand();
        }
    }

    public void UnitInit(GameManager gameMgr, UIManager uiMgr, Faction fact, LandUnitData data)
    {
        base.gameMgr = gameMgr;
        base.uiMgr = uiMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.unitIcon;
        unitStatus = UnitStatus.None;

        landUnitType = data.landUnitType;
        if (landUnitType == LandUnitType.HardyPioneers)
            toolsNum = 100;

        armed = data.armed;

        hasMusket = data.hasMusket;
        if (hasMusket)
            musketsNum = 50;

        hasHorse = data.hasHorse;
        if (hasHorse)
            horseNum = 50;
    }

    private void MakeLandFall()
    {
        unitStatus = UnitStatus.None;
        if (faction != null && faction.UnitParent != null)
            gameObject.transform.SetParent(faction.UnitParent.transform, true);

        if (transportShip != null)
        {
            transportShip.Passengers.Remove(this);
            transportShip = null;
        }
    }

    public void ClearingLand()
    {
        if (unitStatus == UnitStatus.Clearing || curHex == null)
            return;

        if (landUnitType != LandUnitType.HardyPioneers)
            return;

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains
            || curHex.HexType == HexType.Hills || !curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Forest");
        }
        else if (toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else
        {
            Debug.Log("Clearing");
            unitStatus = UnitStatus.Clearing;
            toolsNum -= 20;
            ChangeStatusIcon();
        }
    }

    public void BuildSettlement()
    {
        if (unitStatus == UnitStatus.Building || curHex == null || curHex.HasTown)
            return;

        if (landUnitType != LandUnitType.HardyPioneers)
            return;

        Debug.Log("Build Settlement");

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains || curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Cleared Land");
            uiMgr.ShowColonyClearLandText();
        }
        else if (toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else if (gameMgr.CheckIfAroundHexHasTown(curHex))
        {
            Debug.Log("Must not be next to another town or village");
            uiMgr.ShowColonyHasOtherTownAroundText();
        }
        else
        {
            Debug.Log("Building");
            unitStatus = UnitStatus.Building;
            toolsNum -= 20;
            ChangeStatusIcon();
        }
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        //Debug.Log($"{unitName}:walks");
        if (targetHex == null || isMoving)
            return;

        if (unitStatus == UnitStatus.Clearing || unitStatus == UnitStatus.Building ||
            unitStatus == UnitStatus.WorkInField || unitStatus == UnitStatus.WorkInTown)
        {
            return;
        }

        if (targetHex.HexType != HexType.Ocean)
        {
            base.PrepareMoveToHex(targetHex);

            if (isMoving && unitStatus == UnitStatus.OnBoard)
                MakeLandFall();
        }
        else if (gameMgr.CheckIfHexHasOurShipToBoard(targetHex, faction) != null)
        {
            base.PrepareMoveToHex(targetHex);
        }
    }

    public override bool TryMoveInstantToHex(Hex targetHex)
    {
        if (targetHex == null || isMoving)
            return false;

        if (unitStatus == UnitStatus.Clearing || unitStatus == UnitStatus.Building ||
            unitStatus == UnitStatus.WorkInField || unitStatus == UnitStatus.WorkInTown)
        {
            return false;
        }

        if (targetHex.HexType != HexType.Ocean)
        {
            if (!base.TryMoveInstantToHex(targetHex))
                return false;

            if (unitStatus == UnitStatus.OnBoard)
                MakeLandFall();

            return true;
        }
        else if (gameMgr.CheckIfHexHasOurShipToBoard(targetHex, faction) != null)
        {
            return base.TryMoveInstantToHex(targetHex);
        }

        return false;
    }

    public void BoardingShip(NavalUnit ship)
    {
        if (ship == null)
            return;

        if (transportShip != null && transportShip != ship)
            transportShip.Passengers.Remove(this);

        if (curHex != null && curHex != ship.CurHex)
            curHex.UnitsInHex.Remove(this);

        if (!ship.Passengers.Contains(this))
            ship.Passengers.Add(this);

        transportShip = ship;
        if (ship.PassengerParent != null)
        {
            transform.SetParent(ship.PassengerParent.transform, false);
            transform.localPosition = Vector3.zero;
        }

        curHex = ship.CurHex;
        if (ship.CurHex != null)
        {
            CurPos = ship.CurHex.Pos;
            transform.position = ship.CurHex.Pos;
            if (!ship.CurHex.UnitsInHex.Contains(this))
                ship.CurHex.UnitsInHex.Add(this);
        }

        unitStatus = UnitStatus.OnBoard;
        ChangeStatusIcon();
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        if (destinationHex != null && !suppressAutoChain)
            CheckMoveToDestination();

        gameMgr.CheckUnmetFaction(this);

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFirstTimeMakeLandfall(curHex);

        if (hex.HexType != HexType.Ocean)
            return; //after this will be boarding ship process

        //Check again if this ship can be boarded
        NavalUnit ship = gameMgr.CheckIfHexHasOurShipToBoard(hex, faction);

        if (ship != null)
            BoardingShip(ship);
    }
}
