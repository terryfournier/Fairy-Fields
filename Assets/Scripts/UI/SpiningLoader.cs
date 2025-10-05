using UnityEngine;

public class SpiningLoader : MonoBehaviour
{
    [SerializeField] private float fullRotateTime = 1f;
    [SerializeField] private int chunks = 8;

    private float rotationAngle;
    private float timePerChunk;

    private float timer;

    private void Start()
    {
        rotationAngle = 360f / chunks;
        timePerChunk = fullRotateTime / chunks;
    }

    void Update()
    {
        timer += Time.deltaTime;

        while(timer > timePerChunk)
        {
            timer -= timePerChunk;
            transform.Rotate(Vector3.forward, -rotationAngle);
        }
    }
}
