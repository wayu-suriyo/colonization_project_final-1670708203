using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CargoDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TMP_Text cargoText;

    [SerializeField]
    private NavalUnit ship;
    public NavalUnit Ship { get { return ship; } set { ship = value; } }

    [SerializeField]
    private int cargoListId;

    [SerializeField]
    private UIManager uiMgr;

    private bool isRemoved;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("Begin Drag");
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        if (image != null) image.raycastTarget = false;
        if (cargoText != null) cargoText.raycastTarget = false;

        CargoDragDeductQuantity();
        //Debug.Log("CargoDrag - Begin Drag");
        uiMgr.ToggleStockDragRaycast(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("On Drag");
        if (Mouse.current != null)
            transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (uiMgr != null)
            uiMgr.ToggleStockDragRaycast(true);

        if (isRemoved)
            return;

        //Debug.Log("End Drag");
        if (iconParent != null)
        {
            transform.SetParent(iconParent);
            transform.position = iconParent.transform.position;
        }
        if (image != null) image.raycastTarget = true;
        if (cargoText != null) cargoText.raycastTarget = true;

        //return
        if (ship != null && cargoListId >= 0 && cargoListId < ship.CargoList.Count)
            ship.CargoList[cargoListId].Quantity += cargo.Quantity;

        //Debug.Log("CargoDrag - End Drag - Return");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateCargoText()
    {
        cargoText.text = cargo.Quantity.ToString();
    }

    public void CargoDragDeductQuantity()
    {
        ship.CargoList[cargoListId].Quantity = 0;
    }

    public void CargoDragInit(NavalUnit ship, Sprite sprite, int id)
    {
        this.ship = ship;
        image.sprite = sprite;

        Cargo c = ship.CargoList[id];
        cargo = new Cargo(c.ProductID, c.Quantity);
        cargoListId = id;

        UpdateCargoText();
    }

    public void RemoveCargoListFromShip()
    {
        isRemoved = true;
        ship.CargoList.RemoveAt(cargoListId);
    }
}
