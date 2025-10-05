using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Land : MonoBehaviour
{
    [SerializeField] private Sprout sprout;
    [SerializeField] private float uiDelta;

    [NonSerialized] public Farmland farmland;

    private FarmlandPlayerController farmlandPlayerController;
    private BoxCollider2D boxCollider2D;
    private CameraController cameraController;

    // This function is called when the script instance is being loaded.
    // It is used to initialize any necessary variables or components.
    private void Start()
    {
        farmlandPlayerController = UnityEngine.Object.FindFirstObjectByType<FarmlandPlayerController>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        Camera cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
        cameraController = cam.GetComponent<CameraController>();
    }

    // This function is called every frame.
    // It is used to update the state of the game based on user input.
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseButtonDown();
        }

        if (Input.GetMouseButton(0))
        {
            MouseButton();
        }
    }

    // Called when the mouse button is pressed.
    private void MouseButtonDown()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (FindFirstObjectByType<buildmode>().isBuilding)
        {
            return;
        }

        if (boxCollider2D.OverlapPoint(mousePos) && !EventSystem.current.IsPointerOverGameObject())
        {
            AudioManager.instance.PlayRandomFromGategory("Interact_Farmland");

            if (!sprout.isSeeded)
            {
                farmlandPlayerController.SetLand(this, true);
            }
            else if (sprout.isSeeded
                && !sprout.isGrowthFinished
                && !sprout.isDrowProgressBar)
            {
                sprout.EnableDisplayProgressBar();
            }
            else if (sprout.isGrowthFinished)
            {
                farmlandPlayerController.SetLand(this, false);
            }
        }
        else
        {
            farmlandPlayerController.MaskUiLandElement();

            if (sprout.isDrowProgressBar && !sprout.ProgressBarCollider.OverlapPoint(Input.mousePosition))
            {
                sprout.DisableDisplayProgressBar();
            }
        }
    }

    // This function is called every frame while the left mouse button is held down.
    // It is used to handle the logic for planting a seed or harvesting a crop based on the user's input.
    private void MouseButton()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (boxCollider2D.OverlapPoint(mousePos))
        {
            switch (farmlandPlayerController.state)
            {
                case FarmlandPlayerController.State.Seeder:
                    sprout.PlantSeed(farmlandPlayerController.seedSelected);
                    break;
                case FarmlandPlayerController.State.Harvest:
                    sprout.HarvestPlante();
                    break;
            }
        }
    }
}
