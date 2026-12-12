using System.Collections;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public static AIManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SyncUnitVisibility(Unit unit)
    {
        if (unit == null)
            return;

        bool isVisible = unit.CurHex != null && unit.CurHex.Visible;
        unit.Visible = isVisible;
        unit.ShowHideSprite(isVisible);
    }

    private void AutoMoveToHex(Unit unit)
    {
        if (unit == null || unit.CurHex == null)
            return;

        SyncUnitVisibility(unit);

        if (unit.DestinationHex != null)
        {
            if (unit.gameObject.activeInHierarchy && unit.CurHex.Visible)
                unit.CheckMoveToDestination();
            else
                unit.CheckMoveToDestinationInstant();
        }
        else if (unit.Faction.AtPeaceWithPlayer == false)
        {
            Unit playerUnit = TryToFindPlayerUnit(unit);

            if (playerUnit != null)
                unit.AttackUnit(playerUnit.CurHex, playerUnit);
            else
                RandomMoveOneHex(unit);
        }
        else
            RandomMoveOneHex(unit);
    }

    private IEnumerator EnemyUnitMoves()
    {
        try
        {
            foreach (Faction faction in GameManager.instance.Factions)
            {
                if (faction == null)
                    continue;

                GameManager.instance.ResetAllUnits(faction);

                if (faction == GameManager.instance.PlayerFaction)
                    continue;

                var unitsSnapshot = new System.Collections.Generic.List<Unit>(faction.Units);
                for (int i = 0; i < unitsSnapshot.Count; i++)
                {
                    Unit unit = unitsSnapshot[i];
                    if (unit == null || !faction.Units.Contains(unit))
                        continue;

                    SyncUnitVisibility(unit);
                    GameManager.instance.SelectAiUnit(unit);

                    if (unit.Visible && unit.gameObject.activeInHierarchy)
                        CameraController.instance.MoveCamera(unit.CurPos);

                    if (unit.UnitStatus == UnitStatus.OnBoard)
                        continue;

                    AutoMoveToHex(unit);

                    if (unit.IsMoving)
                    {
                        float elapsed = 0f;
                        while (unit != null && unit.IsMoving && elapsed < 1.5f)
                        {
                            elapsed += Time.unscaledDeltaTime;
                            yield return null;
                        }
                        if (unit != null && unit.IsMoving)
                            unit.ForceFinishMove();
                    }

                    if (unit != null && unit.Visible && unit.gameObject.activeInHierarchy)
                        yield return new WaitForSeconds(0.1f);
                }
            }
        }
        finally
        {
            if (GameManager.instance != null)
            {
                if (GameManager.instance.CurAiUnit != null)
                {
                    GameManager.instance.ClearToggleBorder(GameManager.instance.CurAiUnit);
                    GameManager.instance.CurAiUnit = null;
                }

                GameManager.instance.GameTurn++;
            }

            //New Turn Dialog and Focus on Player's unit
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (GameManager.instance != null)
                GameManager.instance.StartNewTurn();
        }
    }

    public void StartAITurn()
    {
        StartCoroutine(EnemyUnitMoves());
    }

    public void RandomMoveOneHex(Unit unit)
    {
        if (unit == null || unit.CurHex == null)
            return;

        Hex anyHex = null;

        int n = Random.Range(0, 6);

        //Move
        anyHex = HexCalculator.FindHexByDir(unit.CurHex, (HexDirection)n, GameManager.instance.AllHexes);

        if (anyHex == null)
            return;

        Unit otherUnit = HexCalculator.CheckIfThisHexHasOtherFactionUnit(anyHex, unit.Faction);

        if (otherUnit == null) //No other faction's unit in that hex
        {
            AIUnitPrepareToMove(unit, anyHex);
        }
        else if (otherUnit.Faction == GameManager.instance.PlayerFaction)//that other unit is player
        {
            if (unit.Faction.AtPeaceWithPlayer)
                AIUnitStayOnHex(unit);
            else
                unit.AttackUnit(anyHex, otherUnit);
        }
        else //other AI faction's unit in that hex
        {
            unit.AttackUnit(anyHex, otherUnit);//attack other AI
        }
    }

    private void AIUnitPrepareToMove(Unit unit, Hex targetHex)
    {
        if (unit == null || targetHex == null)
            return;

        bool canAnimate = unit.gameObject.activeInHierarchy &&
            ((unit.CurHex != null && unit.CurHex.Visible) || targetHex.Visible);

        if (canAnimate)
        {
            if (!unit.Visible)
            {
                unit.Visible = true;
                unit.ShowHideSprite(true);
            }
            unit.PrepareMoveToHex(targetHex);
        }
        else
        {
            unit.TryMoveInstantToHex(targetHex);
        }
    }

    private void AIUnitStayOnHex(Unit unit)
    {
        switch (unit.UnitType)
        {
            case UnitType.Land:
                LandUnit landUnit = (LandUnit)unit;
                landUnit.StayOnHex(landUnit.CurHex);
                break;
            case UnitType.Naval:
                NavalUnit navalUnit = (NavalUnit)unit;
                navalUnit.StayOnHex(navalUnit.CurHex);
                break;
        }
    }

    private Unit TryToFindPlayerUnit(Unit unit)
    {
        Unit otherUnit = HexCalculator.CheckIfThisHexHasOtherFactionUnit(unit.CurHex, unit.Faction);

        if (otherUnit == null)
            return null;

        if (otherUnit.Faction == GameManager.instance.PlayerFaction)
            return otherUnit;
        else
            return null;
    }
}
