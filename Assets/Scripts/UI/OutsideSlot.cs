using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OutsideSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private Town town;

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
        if (eventData == null)
            return;

        GameObject unitObj = eventData.pointerDrag;
        if (unitObj == null)
            return;

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();

        if (unitDrag == null || unitDrag.LandUnit == null)
            return;

        unitDrag.IconParent = transform;

        unitDrag.QuitOldTerrainSlot(); //old slot remove this labor
        unitDrag.QuitOldBuildingSlot();
        unitDrag.LandUnit.UnitStatus = UnitStatus.None;

        if (unitObj.TryGetComponent<LayoutElement>(out LayoutElement le))
        {
            le.preferredWidth = -1f;
            le.preferredHeight = -1f;
        }
        if (unitObj.TryGetComponent<RectTransform>(out RectTransform rt))
        {
            rt.localScale = Vector3.one;
            rt.sizeDelta = new Vector2(128f, 128f);
        }

        if (UIManager.instance != null)
            UIManager.instance.UpdateTownLedgerUI();
    }
}
