using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildingSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [SerializeField]
    private BuildingData buildingData;
    public BuildingData BuildingData { get { return buildingData; } set { buildingData = value; } }

    [SerializeField]
    private Image buildingImage;
    public Image BuildingImage { get { return buildingImage; } set { buildingImage = value; } }

    [SerializeField]
    private Image frameHighlight;
    public Image FrameHighlight { get { return frameHighlight; } set { frameHighlight = value; } }

    [SerializeField]
    private TMP_Text nameText;
    public TMP_Text NameText { get { return nameText; } set { nameText = value; } }

    [SerializeField]
    private TMP_Text statusText;
    public TMP_Text StatusText { get { return statusText; } set { statusText = value; } }

    [SerializeField]
    private Transform workerParent;
    public Transform WorkerParent { get { return workerParent; } set { workerParent = value; } }

    private Town town;
    private TownBuildingState state;
    public TownBuildingState State { get { return state; } }

    public void Init(Town t, BuildingData data)
    {
        town = t;
        buildingData = data;
        state = town != null && data != null ? town.GetBuildingState(data.buildingType) : null;
        RefreshVisuals();
    }

    public void RefreshVisuals()
    {
        if (buildingData == null || town == null)
            return;

        if (state == null)
            state = town.GetBuildingState(buildingData.buildingType);

        if (buildingImage != null && buildingData.icon != null)
            buildingImage.sprite = buildingData.icon;

        if (nameText != null)
            nameText.text = buildingData.buildingName;

        if (state == null)
            return;

        if (state.isBuilt)
        {
            if (buildingImage != null)
                buildingImage.color = Color.white;

            if (frameHighlight != null)
                frameHighlight.color = new Color(0f, 0f, 0f, 0f);

            Outline slotOutline = GetComponent<Outline>();
            if (slotOutline != null)
                slotOutline.enabled = false;

            if (statusText != null)
                statusText.text = BuildActiveStatusLabel();
        }
        else
        {
            if (buildingImage != null)
                buildingImage.color = new Color(0.72f, 0.88f, 1f, 0.60f);

            bool isTarget = town.CurrentBuildTarget == buildingData.buildingType;
            if (frameHighlight != null)
            {
                frameHighlight.color = isTarget
                    ? new Color(0.95f, 0.78f, 0.22f, 0.30f)
                    : new Color(0.08f, 0.14f, 0.24f, 0.20f);
            }

            Outline slotOutline = GetComponent<Outline>();
            if (slotOutline != null)
            {
                slotOutline.enabled = true;
                slotOutline.effectColor = isTarget
                    ? new Color(1f, 0.84f, 0.28f, 0.90f)
                    : new Color(0.55f, 0.78f, 1f, 0.55f);
            }

            if (statusText != null)
            {
                statusText.text = isTarget
                    ? $"<color=#FFD700>BUILD {town.HammersStored}/{buildingData.hammerCost}H</color>"
                    : $"<color=#A8D0F0>Plan {buildingData.hammerCost}H | {buildingData.goldRushCost}G</color>";
            }
        }
    }

    private string BuildActiveStatusLabel()
    {
        int rate = town.GetBuildingOutputPerTurn(buildingData);
        bool hasExpertWorking = false;
        if (buildingData.hasExpert)
        {
            foreach (LandUnit w in state.assignedWorkers)
            {
                if (w != null && w.LandUnitType == buildingData.expertUnitType)
                {
                    hasExpertWorking = true;
                    break;
                }
            }
        }

        if (buildingData.inputProductId >= 0 && buildingData.outputProductId >= 0)
        {
            string outName = GameManager.instance.ProductData[buildingData.outputProductId].productName;
            if (rate > 0)
            {
                return hasExpertWorking
                    ? $"<color=#FFD700>{outName} +{rate}/t (x2)</color>"
                    : $"<color=#A6F7A6>{outName} +{rate}/t</color>";
            }
            return $"<color=#C0C0C0>Drop Worker ({state.assignedWorkers.Count}/{buildingData.maxWorkers})</color>";
        }

        switch (buildingData.buildingType)
        {
            case BuildingType.CarpentersShop:
                return rate > 0
                    ? (hasExpertWorking ? $"<color=#FFD700>Hammers +{rate}/t (x2)</color>" : $"<color=#A6F7A6>Hammers +{rate}/t</color>")
                    : $"<color=#C0C0C0>Drop Worker ({state.assignedWorkers.Count}/{buildingData.maxWorkers})</color>";
            case BuildingType.TownHall:
                int bells = 1 + rate;
                if (town.HasBuilding(BuildingType.PrintingPress))
                    bells = Mathf.CeilToInt(bells * 1.5f);
                return $"<color=#FDE28A>Bells +{bells}/t</color>";
            case BuildingType.Church:
                int crosses = 2 + rate;
                return $"<color=#B4E7FF>Crosses +{crosses}/t</color>";
            case BuildingType.Schoolhouse:
                return state.assignedWorkers.Count > 0
                    ? $"<color=#FFD700>Train {state.trainingProgress}/3</color>"
                    : "<color=#C0C0C0>Drop Colonist (0/1)</color>";
            case BuildingType.Warehouse:
                return "<color=#A6F7A6>Cap 300</color>";
            case BuildingType.Dock:
                return "<color=#A6F7A6>Ocean +2 Food</color>";
            case BuildingType.Stable:
                return "<color=#A6F7A6>+2 Horses/t</color>";
            case BuildingType.Stockade:
                return "<color=#A6F7A6>+2 Defense</color>";
            case BuildingType.PrintingPress:
                return "<color=#A6F7A6>+50% Bells</color>";
            case BuildingType.CustomHouse:
                return "<color=#A6F7A6>Auto-Sell >20</color>";
            default:
                return "<color=#A6F7A6>Built</color>";
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (town == null || buildingData == null || state == null)
            return;

        if (!state.isBuilt || buildingData.maxWorkers <= 0)
            return;

        if (state.assignedWorkers.Count >= buildingData.maxWorkers)
            return;

        GameObject unitObj = eventData.pointerDrag;
        if (unitObj == null)
            return;

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        if (unitDrag == null || unitDrag.LandUnit == null)
            return;

        if (buildingData.buildingType == BuildingType.Schoolhouse &&
            unitDrag.LandUnit.LandUnitType != LandUnitType.FreeColonists &&
            unitDrag.LandUnit.LandUnitType != LandUnitType.PettyCriminals)
        {
            return;
        }

        unitDrag.QuitOldTerrainSlot();
        unitDrag.QuitOldBuildingSlot();
        unitDrag.WorkAtNewBuildingSlot(this);

        if (workerParent != null)
        {
            unitDrag.IconParent = workerParent;
            unitObj.transform.position = workerParent.position;
            LayoutElement le = unitObj.GetComponent<LayoutElement>() ?? unitObj.AddComponent<LayoutElement>();
            le.preferredWidth = 38f;
            le.preferredHeight = 38f;
            unitObj.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
        }

        unitDrag.LandUnit.UnitStatus = UnitStatus.WorkInTown;
        if (!state.assignedWorkers.Contains(unitDrag.LandUnit))
            state.assignedWorkers.Add(unitDrag.LandUnit);

        RefreshVisuals();
        if (UIManager.instance != null)
            UIManager.instance.UpdateTownLedgerUI();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (town == null || buildingData == null || state == null)
            return;

        if (!state.isBuilt)
        {
            town.SelectBuildTarget(buildingData.buildingType);
            if (UIManager.instance != null)
            {
                UIManager.instance.RefreshAllBuildingSlots();
                UIManager.instance.UpdateTownLedgerUI();
            }
        }
    }
}
