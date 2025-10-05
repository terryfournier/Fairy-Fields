using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FarmlandPlayerController : MonoBehaviour
{
    // Defines an enumeration to represent the different states of the player.
    // These states are used to manage interactions with the player and UI elements.
    public enum State
    {
        None,
        Seeder,
        Harvest
    }

    static public Dictionary<Vector2, Farmland> FarmlandPosition = new Dictionary<Vector2, Farmland>();

    [SerializeField] public Sprite harvestSprite;
    [SerializeField] private CameraController cameraController;

    public State state = State.None;

    public SO_Seed seedSelected;

    private GameObject uiElement;

    private Land land;
    private UIHook landUI;
    private GameObject landUiGameObject;

    private bool haveDisplayUiElement = false;
    private bool maskUiElement = false;

    // Called when the script instance is being loaded.
    // Initializes the camera controller.
    void Start()
    {
        cameraController = Camera.main.GetComponent<CameraController>();
    }

    // Called every frame.
    // Updates the game state based on user input.
    void Update()
    {
        if (uiElement)
        {
            if (Input.GetMouseButtonUp(0))
            {
                state = State.None;

                cameraController.Unlock();

                UIHook uiHook = GetComponents<UIHook>()[2];
                uiHook.UnhookUIElement();

                uiElement = null;
            }
            else
            {
                uiElement.transform.position = Input.mousePosition;
            }
        }

        if (landUiGameObject)
        {
            landUiGameObject.transform.position = Camera.main.WorldToScreenPoint(land.transform.position);
            landUiGameObject.transform.position += Vector3.down * 250;
        }
    }

    private void LateUpdate()
    {
        if (landUI && !haveDisplayUiElement && maskUiElement)
        {
            DisableUiLandElement();
            cameraController.Unlock();
        }
        else if (landUI && haveDisplayUiElement)
        {
            haveDisplayUiElement = false;
            maskUiElement = false;
        }
    }

    public void SetLand(Land newLand, bool isSeedSelected)
    {
        haveDisplayUiElement = true;

        if (land != newLand)
        {
            land = newLand;

            landUI?.UnhookUIElement();

            if (isSeedSelected)
            {
                landUI = GetComponents<UIHook>()[0];
                landUiGameObject = landUI.HookUIElement();
                landUiGameObject.GetComponent<SeedSelection>().farmlandPlayerController = this;
            }
            else
            {
                landUI = GetComponents<UIHook>()[1];
                landUiGameObject = landUI.HookUIElement();
                landUiGameObject.GetComponent<Sickle>().farmlandPlayerController = this;
            }

            landUiGameObject.transform.position = Camera.main.WorldToScreenPoint(land.transform.position);
            landUiGameObject.transform.position += Vector3.down * 250;
        }
    }

    public void MaskUiLandElement()
    {
        maskUiElement = true;
    }

    // Sets the selected seed and updates the game state accordingly.
    public void SetSeedSelected(SO_Seed seed)
    {
        cameraController.Lock();

        seedSelected = seed;
        state = State.Seeder;

        UIHook uiHook = GetComponents<UIHook>()[2];

        uiElement = uiHook.HookUIElement();
        uiElement.transform.position = Input.mousePosition;
        uiElement.GetComponent<Image>().sprite = seedSelected.sprite;

        DisableUiLandElement();
    }

    // Sets the player state to Harvest and updates the UI element to display the harvest sprite.
    public void SetHarvest()
    {
        cameraController.Lock();

        state = State.Harvest;

        UIHook uiHook = GetComponents<UIHook>()[2];

        uiElement = uiHook.HookUIElement();
        uiElement.transform.position = Input.mousePosition;
        uiElement.GetComponent<Image>().sprite = harvestSprite;

        DisableUiLandElement();
    }

    private void DisableUiLandElement()
    {
        land = null;
        landUI.UnhookUIElement();
        landUI = null;
        maskUiElement = false;
        landUiGameObject = null;
    }
}
