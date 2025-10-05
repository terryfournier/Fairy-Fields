using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Networking;

class PlayerJSONData
{
    public int id;
    public string username;
    public int dragonscale;
    public int perlinpinpin;
    public int level;
    public float currentexp;

    public override string ToString()
    {
        return $"{username}({id}) level {level} ({currentexp} xp) > {dragonscale}|{perlinpinpin}";
    }
}

public class FetchPlayerData : MonoBehaviour
{
    PlayerManager playerManager;

    [SerializeField] string fetchUrl;
    [SerializeField] string saveUrl;

    public void FetchData(PlayerManager pm)
    {
        playerManager = pm;

        if(playerManager == null)
        {
            Debug.LogError("Player is null and therefore we can't fetch any data");
            return;
        }

        if (playerManager.PlayerID == 0)
        {
            GetComponent<InterfaceLink>().OpenInterface();
            return;
        }

        StartCoroutine(FetchDataCoroutine());
    }

    IEnumerator FetchDataCoroutine()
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
                PlayerJSONData data = JsonUtility.FromJson<PlayerJSONData>(request.downloadHandler.text);

                playerManager.PlayerID = data.id;
                playerManager.PlayerName = data.username;
                playerManager.DragonScale = data.dragonscale;
                playerManager.MagicPowder = data.perlinpinpin;
                playerManager.PlayerLevel = data.level;
                playerManager.experienceHandler.m_currentXp = data.currentexp;
            }
        }
    }

    public void SaveData(PlayerManager pm)
    {
        playerManager = pm;

        if (playerManager == null)
        {
            Debug.LogError("Player manager is null and therefore we can't save it");
            return;
        }

        if (playerManager.PlayerID == 0)
        {
            Debug.LogError("Oops, that shouldn't be the case, something went wrong before, we won't save anything");
            return;
        }

        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("ds", playerManager.DragonScale.ToString()));
        form.Add(new MultipartFormDataSection("ppp", playerManager.MagicPowder.ToString()));
        form.Add(new MultipartFormDataSection("level", playerManager.PlayerLevel.ToString()));
        form.Add(new MultipartFormDataSection("exp", playerManager.experienceHandler.m_currentXp.ToString()));
        form.Add(new MultipartFormDataSection("pid", playerManager.PlayerID.ToString()));

        using (UnityWebRequest request = UnityWebRequest.Post(saveUrl, form))
        {
            request.SendWebRequest();

            while (!request.isDone) { }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Couldn't save data");
            }
        }
    }
}
