using UnityEngine;
using UnityEngine.UI;

public class Hamburger : MonoBehaviour
{
    [SerializeField] private GameObject hamburger;

    private bool hamburgerActive = false;

    private void Start()
    {
        CloseMenu();
    }

    public void ToggleHamburger()
    {
        hamburgerActive = !hamburgerActive;
        ChangeHamburgerState(hamburgerActive);
    }

    private void ChangeHamburgerState(bool state)
    {
        hamburger.SetActive(state);
    }

    public void OpenMenu() 
    {
        ChangeHamburgerState(true);
        hamburgerActive = true;
    }

    public void CloseMenu()
    {
        ChangeHamburgerState(false);
        hamburgerActive = false;
    }
}
