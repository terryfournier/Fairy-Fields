using System.Collections.Generic;
using UnityEngine;

public class RequestPanel : MonoBehaviour
{
    [SerializeField] private RequestList requestResourceList;
    [SerializeField] private RequestList requestVialList;

    [SerializeField] private GameObject requestUIPrefab;

    [SerializeField] private List<Transform> requestUIPos;

    void Start()
    {
        Camera.main.GetComponent<CameraController>().Lock();

        for (int i = 0; i < requestUIPos.Count; i++)
        {
            Request request;
            string requestName = PlayerPrefs.GetString("Request" + i, "");

            if (requestName != "")
            {
                if (i < 2)
                {
                    request = requestResourceList.requestList.Find(x => x.name == requestName);
                }
                else
                {
                    request = requestVialList.requestList.Find(x => x.name == requestName);
                }
            }
            else
            {
                if (i < 2)
                {
                    request = requestResourceList.requestList[Random.Range(0, requestResourceList.requestList.Count)];
                }
                else
                {
                    request = requestVialList.requestList[Random.Range(0, requestVialList.requestList.Count)];
                }
            }

            GameObject gameObject = Instantiate(requestUIPrefab);

            RequestUI requestUI = gameObject.GetComponent<RequestUI>();
            requestUI.request = request;
            requestUI.requestPanel = this;
            requestUI.id = i;

            gameObject.transform.SetParent(transform);
            gameObject.transform.position = requestUIPos[i].position;

            PlayerPrefs.SetString("Request" + i, request.name);
        }
    }

    private void OnDestroy()
    {
        Camera.main.GetComponent<CameraController>().Unlock();
    }

    public void RequestFinish(int id)
    {
        Request request;

        if (id < 2)
        {
            request = requestResourceList.requestList[Random.Range(0, requestResourceList.requestList.Count)];
        }
        else
        {
            request = requestVialList.requestList[Random.Range(0, requestVialList.requestList.Count)];
        }

        GameObject gameObject = Instantiate(requestUIPrefab);

        RequestUI requestUI = gameObject.GetComponent<RequestUI>();
        requestUI.request = request;
        requestUI.requestPanel = this;
        requestUI.id = id;

        gameObject.transform.SetParent(transform);
        gameObject.transform.position = requestUIPos[id].position;

        PlayerPrefs.SetString("Request" + id, request.name);
    }
}
