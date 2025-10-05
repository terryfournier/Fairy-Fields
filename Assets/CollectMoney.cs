using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CollectMoney : MonoBehaviour
{
    [SerializeField] string fetchUrl;
    private PlayerManager playerManager;

    void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();
        GetComponent<Button>().onClick.AddListener(() => StartCoroutine(CollectMoneyDatabase()));
    }

    IEnumerator CollectMoneyDatabase()
    {
        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("pid", playerManager.PlayerID.ToString()));

        using (UnityWebRequest request = UnityWebRequest.Post(fetchUrl, form))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Couldn't fetch data");
            }
            else
            {
                Debug.Log(request.downloadHandler.text);
                if (request.downloadHandler.text != "Erreur !")
                    playerManager.AddDragonScale(int.Parse(request.downloadHandler.text));
                else
                    Debug.LogError(request.downloadHandler.text);
            }
        }
    }
}
