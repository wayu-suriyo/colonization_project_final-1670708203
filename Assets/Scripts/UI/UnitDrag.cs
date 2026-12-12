using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private LandUnit landUnit;
    public LandUnit LandUnit { get { return landUnit; } set { landUnit = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TerrainSlot terrainSlot;

    [SerializeField]
    private BuildingSlot buildingSlot;

    [SerializeField]
    private Image statusIcon;

    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (landUnit == null || uiMgr == null)
            return;

        if (landUnit.UnitStatus == UnitStatus.None || landUnit.UnitStatus == UnitStatus.ToBoard
    || landUnit.UnitStatus == UnitStatus.Hidden)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                uiMgr.CurLandUnit = landUnit;
                uiMgr.CurUnitIcon = this;
                uiMgr.ToggleOrderPanel(true);
            }
        }
    }

    public void UnitInit(LandUnit landUnit)
    {
        if (uiMgr == null)
            uiMgr = UIManager.instance;
        unitImage.sprite = landUnit.UnitSprite.sprite;
        this.landUnit = landUnit;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (uiMgr == null)
            uiMgr = UIManager.instance;
        if (uiMgr != null && uiMgr.InEurope)
            return;

        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        if (unitImage != null)
            unitImage.raycastTarget = false;
        if (statusIcon != null)
            statusIcon.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (uiMgr != null && uiMgr.InEurope)
            return;

        if (Mouse.current != null)
            transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (uiMgr != null && uiMgr.InEurope)
            return;

        if (iconParent != null)
        {
            transform.SetParent(iconParent);
            transform.localPosition = Vector3.zero;
        }
        if (unitImage != null)
            unitImage.raycastTarget = true;
        if (statusIcon != null)
            statusIcon.raycastTarget = true;
    }

    public void QuitOldTerrainSlot()
    {
        if (terrainSlot != null)
        {
            terrainSlot.Hex.Labor = null;
            terrainSlot.ReduceTownYield();
            terrainSlot.RemoveYieldIcons();
            terrainSlot.Hex.YieldID = -1;//no yield
            terrainSlot = null;
        }
    }

    public void WorkAtNewTerrainSlot(TerrainSlot terrainSlot)
    {
        this.terrainSlot = terrainSlot;
    }

    public void QuitOldBuildingSlot()
    {
        if (buildingSlot != null)
        {
            if (buildingSlot.State != null && landUnit != null)
                buildingSlot.State.assignedWorkers.Remove(landUnit);
            buildingSlot.RefreshVisuals();
            buildingSlot = null;
        }
    }

    public void WorkAtNewBuildingSlot(BuildingSlot slot)
    {
        this.buildingSlot = slot;
    }

    public void CheckStatusIcon()
    {
        if (statusIcon == null)
            return;

        switch (landUnit.UnitStatus)
        {
            case UnitStatus.ToBoard:
                statusIcon.gameObject.SetActive(true);
                statusIcon.sprite = landUnit.StatusSpritesList[2];
                break;
            default:
                statusIcon.gameObject.SetActive(false);
                break;
        }
    }
}
