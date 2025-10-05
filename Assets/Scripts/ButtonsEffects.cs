using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonsEffects : MonoBehaviour
{
    [SerializeReference] buildmode buildMode;
    public void GoToBuildings()
    {
        SceneManager.LoadScene("Aurelien_Tests");
    }
    public void GoToGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void GoToLogo()
    {
        SceneManager.LoadScene("Logo");
    }
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void GoToPubScreen()
    {
        SceneManager.LoadScene("PubScreen");
    }
    public void GoToInventory()
    {
        SceneManager.LoadScene("Inventory");
    }
    public void GoToCheat()
    {
        SceneManager.LoadScene("Cheats");
    }

    public void ChangeBuildMode()
    {
        buildMode.isBuilding = !buildMode.isBuilding;
    }
}
