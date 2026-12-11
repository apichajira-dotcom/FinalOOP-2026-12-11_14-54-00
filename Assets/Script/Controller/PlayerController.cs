
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Unit Deployment")]
    [SerializeField] private UnitData[] playerUnits;
    [SerializeField] private int maxUnits = 10;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference deployAction;
    [SerializeField] private InputActionReference pointerPositionAction;
    [SerializeField] private InputActionReference[] selectUnitActions;

    private Camera mainCamera;
    private int selectedUnitIndex = 0;
    private int deployedUnits = 0;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        deployAction.action.Enable();
        pointerPositionAction.action.Enable();

        foreach (var action in selectUnitActions)
        {
            if (action != null)
                action.action.Enable();
        }
    }

    private void OnDisable()
    {
        deployAction.action.Disable();
        pointerPositionAction.action.Disable();

        foreach (var action in selectUnitActions)
        {
            if (action != null)
                action.action.Disable();
        }
    }

    private void Update()
    {
        HandleUnitSelection();
        HandleDeployment();
    }

    private void HandleUnitSelection()
    {
        for (int i = 0; i < selectUnitActions.Length; i++)
        {
            if (selectUnitActions[i] != null &&
                selectUnitActions[i].action.WasPressedThisFrame())
            {
                if (i < playerUnits.Length)
                {
                    selectedUnitIndex = i;
                    Debug.Log("Selected: " +
                        playerUnits[i].unitName);
                }
            }
        }
    }

    private void HandleDeployment()
    {
        if (deployAction.action.WasPressedThisFrame())
        {
            DeployUnit();
        }
    }

    private void DeployUnit()
    {
        if (deployedUnits >= maxUnits)
        {
            Debug.Log("Maximum unit limit reached!");
            return;
        }

        if (playerUnits == null ||
            playerUnits.Length == 0)
            return;

        if (selectedUnitIndex >= playerUnits.Length)
            return;

        UnitData selectedUnit = playerUnits[selectedUnitIndex];

        if (selectedUnit == null ||
            selectedUnit.unitPrefab == null)
            return;

        // ตรวจสอบ Energy
        if (!EnergyManager.Instance.HasEnoughEnergy(
            selectedUnit.energyCost))
        {
            Debug.Log("Not enough Energy!");
            return;
        }

        if (mainCamera == null)
            return;

        Vector2 pointerPosition =
            pointerPositionAction.action.ReadValue<Vector2>();

        float distanceToPlane =
            -mainCamera.transform.position.z;

        Vector3 screenPosition = new Vector3(
            pointerPosition.x,
            pointerPosition.y,
            distanceToPlane
        );

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(screenPosition);

        worldPosition.z = 0f;

        // หัก Energy ก่อน Deploy
        if (!EnergyManager.Instance.TryUseEnergy(
            selectedUnit.energyCost))
            return;

        GameObject newUnit = Instantiate(
            selectedUnit.unitPrefab,
            worldPosition,
            Quaternion.identity
        );

        deployedUnits++;

        Debug.Log("Deployed: " +
            selectedUnit.unitName);
    }
}
