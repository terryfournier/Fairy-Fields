using UnityEngine;

public class SeedPlayer : MonoBehaviour
{
    enum State
    {
        None,
        Seeder,
        Harvest
    }

    [SerializeField] public SO_Seed seedSelected;
    [SerializeField] private State state = State.None;

    private BoxCollider2D boxCollider2D;
    private CameraController cameraController;

    void Start()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();

        Camera camera = Object.FindFirstObjectByType<Camera>();

        if (camera == null)
        {
            Debug.LogError("Camera not found");
            return;
        }

        cameraController = camera.GetComponent<CameraController>();

        if (cameraController == null)
        {
            Debug.LogError("CameraController not found");
            return;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (boxCollider2D.OverlapPoint(mousePos))
            {
                switch (state)
                {
                    case State.None:
                        state = State.Seeder;
                        cameraController.Lock();
                        break;
                    case State.Seeder:
                        state = State.Harvest;
                        cameraController.Lock();
                        break;
                    case State.Harvest:
                        state = State.None;
                        cameraController.Unlock();
                        break;
                    default:
                        break;
                }

                Debug.Log("SeedPlayer mod -> " + state.ToString());
            }
        }
    }

    public bool IsSeederMod()
    {
        return state == State.Seeder;
    }

    public bool IsHarvestMod()
    {
        return state == State.Harvest;
    }

    public SO_Seed GetSeedSelected()
    {
        return seedSelected;
    }
}
