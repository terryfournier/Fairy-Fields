using UnityEngine;

[CreateAssetMenu(fileName = "Request", menuName = "Scriptable Objects/Request")]
public class Request : ScriptableObject
{
    public Sprite background;
    public Item itemRequest;
    public int amount;
    public int reward;
    public float xpWon;
}
