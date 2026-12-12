using UnityEngine;
using System.Collections.Generic;

public class EuropeManager : MonoBehaviour
{
    private const int EUROPE_DISTANCE = 3;

    [SerializeField] //Ships To Europe
    private List<ShipInTransit> shipsToEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsToEurope { get { return shipsToEurope; } set { shipsToEurope = value; } }

    [SerializeField] //Ships From Europe
    private List<ShipInTransit> shipsFromEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsFromEurope { get { return shipsFromEurope; } set { shipsFromEurope = value; } }

    [SerializeField]
    private List<NavalUnit> shipsInEurope = new List<NavalUnit>();
    public List<NavalUnit> ShipsInEurope { get { return shipsInEurope; } set { shipsInEurope = value; } }

    [SerializeField]
    private EUStock[] europeStocks = new EUStock[16];
    public EUStock[] EuropeStocks { get { return europeStocks; } set { europeStocks = value; } }

    [SerializeField]
    private NavalUnit curShip;
    public NavalUnit CurShip { get { return curShip; } set { curShip = value; } }

    [SerializeField]
    private List<LandUnit> landUnitsInEurope = new List<LandUnit>(); //people waiting at the port
    public List<LandUnit> LandUnitsInEurope { get { return landUnitsInEurope; } set { landUnitsInEurope = value; } }

    private int normalStock = 500;

    public static EuropeManager instance;

    void Awake()
    {
        instance = this;
        if (landUnitsInEurope == null)
            landUnitsInEurope = new List<LandUnit>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitStartPrice();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InitStartPrice()
    {
        GameManager gameMgr = GameManager.instance;

        for (int i = 0; i < europeStocks.Length; i++)
        {
            europeStocks[i] =
                new EUStock(i,
                gameMgr.ProductData[i].startBid, gameMgr.ProductData[i].startAsk,
                normalStock);
        }
    }

    public void QuestionGoToEurope(NavalUnit ship)
    {
        curShip = ship;
        DialogManager.instance.GoToEuropeQuestion();
    }

    public void AllowToGoToEurope()
    {
        if (curShip == null)
            return;

        if (!shipsToEurope.Exists(s => s != null && s.Ship == curShip))
        {
            ShipInTransit shipInTransit = new ShipInTransit(curShip, EUROPE_DISTANCE);
            shipsToEurope.Add(shipInTransit);
        }

        if (curShip.CurHex != null)
        {
            curShip.LastReturnY = curShip.CurHex.Y;
            GameManager.instance.LeaveSeenFogAroundUnit(curShip);
            curShip.CurHex.UnitsInHex.Remove(curShip);
        }

        foreach (LandUnit passenger in curShip.Passengers)
        {
            if (passenger == null)
                continue;

            if (passenger.CurHex != null)
                passenger.CurHex.UnitsInHex.Remove(passenger);

            passenger.CurHex = null;
            passenger.gameObject.SetActive(false);
        }

        NavalUnit departingShip = curShip;
        departingShip.CurHex = null;
        departingShip.UnitStatus = UnitStatus.Hidden;
        departingShip.gameObject.SetActive(false);

        GameManager.instance.ClearDarkFogAroundEveryUnit(GameManager.instance.PlayerFaction);

        if (GameManager.instance.CurUnit == departingShip)
        {
            GameManager.instance.ClearToggleBorder(departingShip);
            GameManager.instance.CurUnit = null;
            GameManager.instance.SelectPlayerFirstUnit();
        }
    }

    public void UpdateShipInTransitTurn()
    {
        if (landUnitsInEurope == null)
            landUnitsInEurope = new List<LandUnit>();

        //To Europe
        List<ShipInTransit> shipsReachEurope = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsToEurope)
        {
            if (shipInTransit == null || shipInTransit.Ship == null)
            {
                shipsReachEurope.Add(shipInTransit);
                continue;
            }

            if (shipInTransit.TurnLeft <= 1)
            {
                if (!shipsInEurope.Contains(shipInTransit.Ship))
                    shipsInEurope.Add(shipInTransit.Ship);
                shipsReachEurope.Add(shipInTransit);

                //Passenger arrives Europe
                foreach (LandUnit passenger in shipInTransit.Ship.Passengers)
                {
                    if (passenger == null)
                        continue;

                    if (passenger.CurHex != null)
                        passenger.CurHex.UnitsInHex.Remove(passenger);

                    passenger.CurHex = null;
                    passenger.TransportShip = null;
                    if (GameManager.instance != null && GameManager.instance.PlayerFaction != null &&
                        GameManager.instance.PlayerFaction.UnitParent != null)
                    {
                        passenger.transform.SetParent(GameManager.instance.PlayerFaction.UnitParent, false);
                    }
                    passenger.UnitStatus = UnitStatus.Hidden;
                    passenger.ChangeStatusIcon();
                    passenger.gameObject.SetActive(false);

                    if (!landUnitsInEurope.Contains(passenger))
                        landUnitsInEurope.Add(passenger);
                }
                shipInTransit.Ship.Passengers.Clear();
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachEU in shipsReachEurope)
        {
            if (shipsToEurope.Contains(shipReachEU))
                shipsToEurope.Remove(shipReachEU);
        }
        shipsReachEurope.Clear();

        //--------------

        //From Europe
        List<ShipInTransit> shipsReachNewWorld = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsFromEurope)
        {
            if (shipInTransit == null || shipInTransit.Ship == null)
            {
                shipsReachNewWorld.Add(shipInTransit);
                continue;
            }

            if (shipInTransit.TurnLeft <= 1)
            {
                NavalUnit ship = shipInTransit.Ship;

                //Show up in Map01
                GameManager.instance.CheckToGenerateShipFromEurope(ship);
                shipsReachNewWorld.Add(shipInTransit);
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachNW in shipsReachNewWorld)
        {
            if (shipsFromEurope.Contains(shipReachNW))
                shipsFromEurope.Remove(shipReachNW);
        }
        shipsReachNewWorld.Clear();
    }

    public void UpdateEuropePrice(int i)
    {
        int diffStock = europeStocks[i].Quantity - normalStock;
        //Debug.Log($"Diff Stock-{i} = {diffStock}");

        int diffPrice = diffStock / -100;
        //Debug.Log($"Diff Price-{i} = {diffPrice}");

        europeStocks[i].UpdatePrice(diffPrice);

        if (diffPrice != 0)
            DialogManager.instance.PriceChangeNotification(i, europeStocks[i].BidPrice);
    }

    public void AllowToGoToNewWorld(NavalUnit ship)
    {
        if (ship == null)
            return;

        if (!shipsFromEurope.Exists(s => s != null && s.Ship == ship))
        {
            ShipInTransit shipInTransit = new ShipInTransit(ship, EUROPE_DISTANCE);
            shipsFromEurope.Add(shipInTransit);
        }

        shipsInEurope.Remove(ship);

        UIManager.instance.UpdateIconsFromEuropeToNewWorld();
    }

    public void CheckIfPassengerInEuropeReadyToBoardShip(NavalUnit ship)
    {
        if (ship == null || landUnitsInEurope == null)
            return;

        List<LandUnit> unitsToRemove = new List<LandUnit>();

        foreach (LandUnit landUnit in landUnitsInEurope)
        {
            if (landUnit == null)
            {
                unitsToRemove.Add(landUnit);
                continue;
            }

            if (landUnit.UnitType == UnitType.Land && landUnit.UnitStatus == UnitStatus.ToBoard)
            {
                if ((ship.Passengers.Count + ship.CargoList.Count) < ship.CargoHoldNum)
                {
                    landUnit.BoardingShip(ship);
                    landUnit.gameObject.SetActive(false);
                    unitsToRemove.Add(landUnit);
                }
            }
        }

        foreach (LandUnit unit in unitsToRemove)
            landUnitsInEurope.Remove(unit);
    }

    public void ConsumeEUStock()
    {
        for (int i = 0; i < europeStocks.Length; i++)
        {
            europeStocks[i].UpdateQuantity(Random.Range(-1, -25));
            UpdateEuropePrice(i);
        }
    }

    public void RandomImmigrantsToNewWorld()
    {
        int n = Random.Range(0, 100);

        if (n < 10)
        {
            SpawnGuaranteedImmigrant();
        }
    }

    public void SpawnGuaranteedImmigrant()
    {
        int max = GameManager.instance.LandUnitData.Length;
        int id = Random.Range(0, max);
        if (id == 3 || id == 4) // Indian
            id = 0;
        UIManager.instance.CreateRandomImmigrantsUnitDragInEuropePort(id);
        DialogManager.instance.ImmigrantsNotification(id);
    }

    public bool RecruitImmigrantForGold(int cost = 400)
    {
        if (GameManager.instance.PlayerFaction.Money < cost)
            return false;

        GameManager.instance.PlayerFaction.Money -= cost;
        int max = GameManager.instance.LandUnitData.Length;
        int id = Random.Range(0, max);
        if (id == 3 || id == 4)
            id = 0;

        UIManager.instance.CreateRandomImmigrantsUnitDragInEuropePort(id);
        UIManager.instance.UpdateMoneyEuropeText();
        return true;
    }
}
