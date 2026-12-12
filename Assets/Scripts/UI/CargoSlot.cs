using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NavalUnit ship;

    [SerializeField]
    private int holdId;

    [SerializeField]
    private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get { return cargoDrag; } set { cargoDrag = value; } }

    [SerializeField]
    private UIManager uiMgr;

    [SerializeField]
    private GameManager gameMgr;

    [SerializeField]
    private EuropeManager EUMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        EUMgr = EuropeManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SlotInit(NavalUnit ship, int holdId)
    {
        this.ship = ship;
        this.holdId = holdId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log($"Drop on Slot:{holdId}");
        if (ship == null || eventData.pointerDrag == null)
            return;

        if (ship.CargoList.Count > holdId)//there's something in this hold
        {
            if (ship.CargoList[holdId].Quantity >= 100)
                return;
        }
        GameObject obj = eventData.pointerDrag;
        StockDrag stockDrag = obj.GetComponent<StockDrag>();

        if (stockDrag == null || stockDrag.Cargo == null || stockDrag.Cargo.Quantity <= 0)
            return;

        if (uiMgr.InEurope)
        {
            int askPrice = EUMgr.EuropeStocks[stockDrag.Cargo.ProductID].AskPrice;
            if (askPrice > 0)
            {
                int maxAffordable = Mathf.Max(0, gameMgr.PlayerFaction.Money / askPrice);
                if (maxAffordable <= 0)
                    return;

                int originalQty = stockDrag.Cargo.Quantity;
                int attemptQty = Mathf.Min(originalQty, maxAffordable);
                int unbought = originalQty - attemptQty;
                stockDrag.Cargo.Quantity = attemptQty;

                int cargoLeft = ship.AddCargo(holdId, stockDrag.Cargo);
                int boughtQty = attemptQty - cargoLeft;

                uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlotsEurope);
                gameMgr.PlayerFaction.Money -= boughtQty * askPrice;
                uiMgr.UpdateMoneyEuropeText();
                EUMgr.UpdateEuropePrice(stockDrag.Cargo.ProductID);

                stockDrag.Cargo.Quantity = unbought + cargoLeft;
                return;
            }
        }

        int cargoLeftTown = ship.AddCargo(holdId, stockDrag.Cargo);

        if (uiMgr.InEurope)
        {
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlotsEurope);
            uiMgr.UpdateMoneyEuropeText();
            EUMgr.UpdateEuropePrice(stockDrag.Cargo.ProductID);
        }
        else
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlots);

        stockDrag.Cargo.Quantity = cargoLeftTown;
    }
}
