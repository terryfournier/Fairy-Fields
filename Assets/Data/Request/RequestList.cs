using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestList", menuName = "Scriptable Objects/RequestList")]
public class RequestList : ScriptableObject
{
    public List<Request> requestList;
}
