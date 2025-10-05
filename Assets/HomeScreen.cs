using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreen : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(GoToGame());
    }

    IEnumerator GoToGame()
    {
        AsyncOperation game = SceneManager.LoadSceneAsync("Game");
        game.allowSceneActivation = false;
        yield return new WaitUntil(() => game.progress >= 0.9f);
        yield return new WaitUntil(() => Input.touchCount > 0);
        AudioManager.instance.PlaySound("QOL_UI_Click");
        yield return new WaitForSeconds(0.5f);
        game.allowSceneActivation = true;
        yield return game;
    }
}
