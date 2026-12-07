using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapHUDController : MonoBehaviour
{
    [SerializeField]
    private GameObject hudRoot;
    public GameObject HudRoot { get { return hudRoot; } set { hudRoot = value; } }

    [SerializeField]
    private Image factionFlagImage;
    public Image FactionFlagImage { get { return factionFlagImage; } set { factionFlagImage = value; } }

    [SerializeField]
    private TMP_Text headerInfoText;
    public TMP_Text HeaderInfoText { get { return headerInfoText; } set { headerInfoText = value; } }

    [SerializeField]
    private TMP_Text questTrackerText;
    public TMP_Text QuestTrackerText { get { return questTrackerText; } set { questTrackerText = value; } }

    [SerializeField]
    private Image unitIconImage;
    public Image UnitIconImage { get { return unitIconImage; } set { unitIconImage = value; } }

    [SerializeField]
    private TMP_Text unitInfoText;
    public TMP_Text UnitInfoText { get { return unitInfoText; } set { unitInfoText = value; } }

    [SerializeField]
    private Button btnNextUnit;
    public Button BtnNextUnit { get { return btnNextUnit; } set { btnNextUnit = value; } }

    [SerializeField]
    private Button btnClearForest;
    public Button BtnClearForest { get { return btnClearForest; } set { btnClearForest = value; } }

    [SerializeField]
    private Button btnBuildTown;
    public Button BtnBuildTown { get { return btnBuildTown; } set { btnBuildTown = value; } }

    [SerializeField]
    private Button btnOpenTown;
    public Button BtnOpenTown { get { return btnOpenTown; } set { btnOpenTown = value; } }

    [SerializeField]
    private Button btnEurope;
    public Button BtnEurope { get { return btnEurope; } set { btnEurope = value; } }

    [SerializeField]
    private Button btnEndTurn;
    public Button BtnEndTurn { get { return btnEndTurn; } set { btnEndTurn = value; } }

    private void Start()
    {
        if (btnNextUnit != null)
            btnNextUnit.onClick.AddListener(() => GameManager.instance?.SelectNextPlayerUnitPublic());
        if (btnClearForest != null)
            btnClearForest.onClick.AddListener(() => GameManager.instance?.TriggerClearForest());
        if (btnBuildTown != null)
            btnBuildTown.onClick.AddListener(() => GameManager.instance?.TriggerBuildSettlement());
        if (btnOpenTown != null)
            btnOpenTown.onClick.AddListener(() => GameManager.instance?.OpenCurrentHexTown());
        if (btnEurope != null)
            btnEurope.onClick.AddListener(() => GameManager.instance?.EuropePanel());
        if (btnEndTurn != null)
            btnEndTurn.onClick.AddListener(() => GameManager.instance?.Endturn());
    }

    private void Update()
    {
        GameManager gm = GameManager.instance;
        UIManager ui = UIManager.instance;
        if (gm == null || gm.PlayerFaction == null)
            return;

        bool modalOpen = ui != null &&
            ((ui.TownPanel != null && ui.TownPanel.activeInHierarchy) || ui.InEurope);

        if (hudRoot != null && hudRoot.activeSelf == modalOpen)
            hudRoot.SetActive(!modalOpen);

        if (modalOpen)
            return;

        if (factionFlagImage != null && gm.PlayerFaction.FlagIcon != null)
            factionFlagImage.sprite = gm.PlayerFaction.FlagIcon;

        if (headerInfoText != null)
        {
            headerInfoText.text =
                $"{gm.PlayerFaction.Nation}   |   Year {gm.Year} (Turn {gm.GameTurn})   |   Gold: <color=#FFD700>{gm.PlayerFaction.Money}</color>";
        }

        if (questTrackerText != null)
        {
            if (gm.KingQuestCompleted)
            {
                questTrackerText.text = "<color=#7CFC00>King's Quest Complete! (+500G)</color>";
            }
            else
            {
                questTrackerText.text =
                    $"King's Quest (Sell): Sugar {gm.SugarSoldToEurope}/10  |  Tobacco {gm.TobaccoSoldToEurope}/10  |  Cotton {gm.CottonSoldToEurope}/10";
            }
        }

        Unit cur = gm.CurUnit;
        if (cur != null)
        {
            if (unitIconImage != null && cur.UnitSprite != null)
            {
                unitIconImage.enabled = true;
                unitIconImage.sprite = cur.UnitSprite.sprite;
            }

            if (unitInfoText != null)
            {
                string extra = "";
                if (cur is LandUnit lu && lu.LandUnitType == LandUnitType.HardyPioneers)
                    extra = $"  |  Tools: {lu.ToolsNum}";
                else if (cur is NavalUnit ship)
                    extra = $"  |  Cargo: {ship.CargoList.Count + ship.Passengers.Count}/{ship.CargoHoldNum}";

                unitInfoText.text = $"{cur.UnitName}   |   MP: {cur.MovePoint}/{cur.MovePointMax}{extra}";
            }

            bool isPioneer = cur is LandUnit p && p.LandUnitType == LandUnitType.HardyPioneers;
            bool canClear = isPioneer && cur.CurHex != null && cur.CurHex.HasForest &&
                            cur.CurHex.HexType != HexType.Hills && cur.CurHex.HexType != HexType.Mountains;
            bool canBuild = isPioneer && cur.CurHex != null && !cur.CurHex.HasTown && !cur.CurHex.HasForest &&
                            cur.CurHex.HexType != HexType.Ocean && cur.CurHex.HexType != HexType.Mountains;
            bool hasOwnTown = cur.CurHex != null && cur.CurHex.HasTown &&
                              cur.CurHex.Town != null && cur.CurHex.Town.Faction == gm.PlayerFaction;

            if (btnClearForest != null) btnClearForest.interactable = canClear;
            if (btnBuildTown != null) btnBuildTown.interactable = canBuild;
            if (btnOpenTown != null) btnOpenTown.interactable = hasOwnTown;
        }
        else
        {
            if (unitIconImage != null) unitIconImage.enabled = false;
            if (unitInfoText != null) unitInfoText.text = "No Unit Selected";
            if (btnClearForest != null) btnClearForest.interactable = false;
            if (btnBuildTown != null) btnBuildTown.interactable = false;
            if (btnOpenTown != null) btnOpenTown.interactable = false;
        }
    }
}
