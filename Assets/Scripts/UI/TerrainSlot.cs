using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class TerrainSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private Hex hex;
    public Hex Hex { get { return hex; } }

    [SerializeField]
    private Image terrainImage;

    [SerializeField]
    private Image forestImage;

    [SerializeField]
    private Image townImage;

    [SerializeField]
    private Transform yieldParent;

    [SerializeField]
    private Transform laborParent;
    public Transform LaborParent { get { return laborParent; } }

    //0-food, 1-sugar, 2-tobacco 3-cotton 4-fur 5-lumber 6-ore 7-silver
    [SerializeField]
    private int[] normalYield = new int[8];
    public int[] NormalYield { get { return normalYield; } set { normalYield = value; } }

    [SerializeField]
    private int[] actualYield = new int[8]; //Actual Yield labor is currently working
    public int[] ActualYield { get { return actualYield; } set { actualYield = value; } }

    [SerializeField]
    private bool centerHex;

    [SerializeField]
    private TMP_Text yieldText;

    [SerializeField]
    private List<GameObject> yieldIconList = new List<GameObject>();
    public List<GameObject> YieldIconList { get { return yieldIconList; } set { yieldIconList = value; } }

    [SerializeField]
    private GameManager gameMgr;
    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        gameMgr = GameManager.instance;
        uiMgr = UIManager.instance;

        if (yieldParent != null && yieldParent.TryGetComponent<Image>(out Image yImg))
            yImg.raycastTarget = false;
        if (laborParent != null && laborParent.TryGetComponent<Image>(out Image lImg))
            lImg.raycastTarget = false;
        if (yieldText != null)
            yieldText.raycastTarget = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (centerHex || hex == null || hex.Labor != null)
            return;

        GameObject unitObj = eventData.pointerDrag;
        if (unitObj == null)
            return;
        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();

        if (unitDrag == null)
            return;

        unitDrag.QuitOldTerrainSlot(); //old slot remove this labor
        unitDrag.QuitOldBuildingSlot();
        unitDrag.WorkAtNewTerrainSlot(this); //this slot is remembered in this labor

        if (laborParent != null)
        {
            unitDrag.IconParent = laborParent;
            unitObj.transform.position = laborParent.position;
        }
        if (unitObj.TryGetComponent<LayoutElement>(out LayoutElement le))
        {
            le.preferredWidth = -1f;
            le.preferredHeight = -1f;
        }
        if (unitObj.TryGetComponent<RectTransform>(out RectTransform urt))
            urt.sizeDelta = new Vector2(68f, 68f);

        unitDrag.LandUnit.UnitStatus = UnitStatus.WorkInField;
        hex.Labor = unitDrag.LandUnit;

        uiMgr.SelectProfession(this);
        uiMgr.UpdateTownLedgerUI();
    }

    public void HexSlotInit(Hex hexData)
    {
        forestImage.gameObject.SetActive(false);
        townImage.gameObject.SetActive(false);

        if (hexData != null)
        {
            hex = hexData;
            terrainImage.sprite = hex.TerrainSprite.sprite;
            SetupNormalYield();

            if (hex.HasForest)
            {
                forestImage.sprite = hex.ForestSprite.sprite;
                forestImage.gameObject.SetActive(true);
            }

            if (hex.HasTown)
            {
                townImage.sprite = hex.Town.TownSprite.sprite;
                townImage.gameObject.SetActive(true);
            }
        }
    }

    public GameObject GenerateYieldIcon(int i)
    {
        GameObject yieldObj = Instantiate(uiMgr.YieldIconPrefab, yieldParent);
        Image iconImg = yieldObj.GetComponent<Image>();

        iconImg.sprite = gameMgr.ProductData[i].icons[0];

        if (i == 0)
        {
            if (hex.HexType == HexType.Ocean)
                iconImg.sprite = gameMgr.ProductData[0].icons[1];
            else
                iconImg.sprite = gameMgr.ProductData[0].icons[0];
        }

        iconImg.preserveAspect = true;
        RectTransform rt = yieldObj.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(26f, 26f);
        LayoutElement le = yieldObj.GetComponent<LayoutElement>() ?? yieldObj.AddComponent<LayoutElement>();
        le.preferredWidth = 26f;
        le.preferredHeight = 26f;

        return yieldObj;
    }

    public void GenerateYieldIcons(int id)
    {
        foreach (GameObject obj in yieldIconList)
        {
            if (obj != null) Destroy(obj);
        }
        yieldIconList.Clear();

        if (yieldText != null)
        {
            yieldText.text = actualYield[id].ToString();
            yieldText.gameObject.SetActive(true);
        }

        for (int i = 0; i < actualYield[id]; i++)
        {
            GameObject iconobj = GenerateYieldIcon(id);
            yieldIconList.Add(iconobj);
        }
        uiMgr.SetupParentSpacing(actualYield[id], yieldParent, 26, 80);
    }

    public void AdjustActualYield()
    {
        ConvertNormalToActualYield(hex.YieldID);

        //generate all yield icons in one hex
        GenerateYieldIcons(hex.YieldID);
    }

    private void Accumulate()
    {
        //accumulate actual yield to total production
        gameMgr.CurTown.TotalYieldThisTurn[hex.YieldID] += actualYield[hex.YieldID];
    }

    public void ReduceTownYield()
    {
        if (hex.YieldID != -1)
        {
            gameMgr.CurTown.TotalYieldThisTurn[hex.YieldID] -= actualYield[hex.YieldID];
            actualYield[hex.YieldID] = 0;
        }
    }

    public void RemoveYieldIcons()
    {
        foreach (GameObject obj in yieldIconList)
        {
            if (obj != null) Destroy(obj);
        }
        yieldIconList.Clear();
        if (yieldText != null)
            yieldText.gameObject.SetActive(false);

        if (hex != null && hex.YieldID == 0 && uiMgr != null)
            uiMgr.UpdateTotalFoodIcons();
    }

    private void SetupNormalYield()
    {
        for (int i = 0; i < 8; i++)
        {
            normalYield[i] = hex.ResourceYield[i];

            if (i == 4 || i == 5) //Fur or Lumber
            {
                if (!hex.HasForest)
                    normalYield[i] = 0;
            }
            else //Agriculture
            {
                if (hex.HasForest)
                    normalYield[i] -= 2; //Reduce agriculture
            }

            if (hex.HasTown)
                normalYield[i] = Mathf.CeilToInt(normalYield[i] / 2f);

            if (i == 0 && hex.HexType == HexType.Ocean && gameMgr != null && gameMgr.CurTown != null && gameMgr.CurTown.HasBuilding(BuildingType.Dock))
                normalYield[i] += 2;

            if (normalYield[i] < 0)
                normalYield[i] = 0;
        }
    }

    public void SelectYield(int i)
    {
        hex.YieldID = i;
        AdjustActualYield();
        Accumulate();
    }

    public void ConvertNormalToActualYield(int id)
    {
        if (hex.YieldID == -1)
            return;

        //Formula to Adjust NormalYield *
        int result = gameMgr.GetIfProductIDDoubledFromExpert(hex);

        if (result == id)
            actualYield[id] = normalYield[id] * 2;
        else
            //convert normal Yield to actual yield
            actualYield[id] = normalYield[id];
    }
}
