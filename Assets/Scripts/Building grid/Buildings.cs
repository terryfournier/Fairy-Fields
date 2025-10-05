using UnityEngine;

public class Buildings : MonoBehaviour
{
    public int level;
    protected int[] cost = new int[3];
    public int buildId = 0;

    public Vector2 posInGrid;


    virtual public void Upgrade()
    {
        Debug.Log("Upgrade Function not override");
    }

}
