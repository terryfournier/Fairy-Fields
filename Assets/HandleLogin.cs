using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HandleLogin : MonoBehaviour
{
    [SerializeField] Button loginButton;
    [SerializeField] Button signupButton;
    [SerializeField] TMP_InputField usernameField;

    [SerializeField] string loginURL;
    [SerializeField] string signupURL;

    PlayerManager playerManager;

    private void Start()
    {
        playerManager = FindFirstObjectByType<PlayerManager>();

        loginButton.onClick.AddListener(() => StartCoroutine(Login(usernameField.text)));
        signupButton.onClick.AddListener(() => StartCoroutine(SignUp(usernameField.text)));
    }

    IEnumerator Login(string username)
    {
        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("username", username));

        using (UnityWebRequest request = UnityWebRequest.Post(loginURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Couldn't login");
            }
            else
            {
                Debug.Log(request.downloadHandler.text);
                PlayerJSONData data = JsonUtility.FromJson<PlayerJSONData>(request.downloadHandler.text);

                if(data.id == 0)
                {
                    Debug.LogError("Data not retrieved");
                    loginButton.GetComponentInChildren<TMP_Text>().color = Color.red;
                }
                else 
                {
                    playerManager.PlayerID = data.id;
                    playerManager.PlayerName = data.username;
                    playerManager.DragonScale = data.dragonscale;
                    playerManager.MagicPowder = data.perlinpinpin;
                    playerManager.PlayerLevel = data.level;
                    playerManager.experienceHandler.m_currentXp = data.currentexp;

                    GetComponent<InterfaceLink>().CloseInterface();
                }
            }
        }
    }

    IEnumerator SignUp(string username)
    {
        List<IMultipartFormSection> form = new();
        form.Add(new MultipartFormDataSection("username", username));

        using (UnityWebRequest request = UnityWebRequest.Post(signupURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Couldn't signup");
            }
            else
            {
                if(request.downloadHandler.text == "E")
                {
                    Debug.LogError("Something went wrong when signing up");
                }
                else
                {
                    int r = int.Parse(request.downloadHandler.text);

                    playerManager.PlayerID = r;

                    yield return Login(username);
                }
            }
        }
    }
}
