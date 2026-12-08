using UnityEditor.Searcher;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Objects")]
    [SerializeField] private GameObject _mainMenuCanvasGO;
    [SerializeField] private GameObject _settingsMenuCanvasGO;
    [SerializeField] private GameObject _keyboardMenuCanvasGO;
    [SerializeField] private GameObject _gamepadMenuCanvasGO;

    [Header("Player Scripts to Deactivate on Pause")]
    [SerializeField] private Player _player;
    [SerializeField] private PlayerAttack _playerAttack;

    [Header("First Selected Options")]
    [SerializeField] private GameObject _mainMenuFirst;
    [SerializeField] private GameObject _settingsMenuFirst;
    [SerializeField] private GameObject _keyboardMenuFirst;
    [SerializeField] private GameObject _gamepadMenuFirst;

    private bool _isPaused;

    private void Start()
    {
        _mainMenuCanvasGO.SetActive(false);
        _settingsMenuCanvasGO.SetActive(false);
    }


    private void Update()
    {
        Debug.Log(InputManager.instance.MenuCloseAction.WasPressedThisFrame());
        Debug.Log(InputManager.PlayerInput.currentActionMap);
        if (InputManager.instance.MenuOpenAction.WasPressedThisFrame() || InputManager.instance.UiMenuOpen)
        {
            if (!PauseManager.instance.IsPaused)
            {
                Pause();
                
            }
        }
        else if (InputManager.instance.MenuCloseAction.WasPressedThisFrame() || InputManager.instance.UiMenuClose)
        {
            if (PauseManager.instance.IsPaused)
            {
                UnPause();
            }
        }

    }

    #region Pause/Unpause Functions

    public void Pause()
    {
        PauseManager.instance.PauseGame();
        OpenMainMenu();
    }

    public void UnPause()
    {
        PauseManager.instance.UnPauseGame();
        CloseAllMenus();
    }

    #endregion

    #region Canvas  Activations/Deactivations

    private void OpenMainMenu()
    {
        _mainMenuCanvasGO.SetActive(true);
        _settingsMenuCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(_mainMenuFirst);
    }

    private void OpenSettingsMenuHandle()
    {
        _settingsMenuCanvasGO.SetActive(true);
        _mainMenuCanvasGO.SetActive(false);
        _keyboardMenuCanvasGO.SetActive(false);
        _gamepadMenuCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(_settingsMenuFirst);
    }

    private void OpenKeyboardMenuHandle()
    {
        _keyboardMenuCanvasGO.SetActive(true);
        _settingsMenuCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(_keyboardMenuFirst);
    }

    private void OpenGamepadMenuHandle()
    {
        _gamepadMenuCanvasGO.SetActive(true);
        _settingsMenuCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(_gamepadMenuFirst);
    }


    private void CloseAllMenus()
    {
        _mainMenuCanvasGO.SetActive(false);
        _settingsMenuCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(null);
    }
    #endregion

    #region Main Menu  Button Actions

    public void OnSettingPress()
    {
        OpenSettingsMenuHandle();
    }
    public void OnKeyboardPress()
    {
        OpenKeyboardMenuHandle();
    }
    public void OnGamepadPress()
    {
        OpenGamepadMenuHandle();
    }
    public void OnResumePress()
    {
        UnPause();
    }

    #endregion

    #region Settings Menu Buttons Actions

    public void OnSettingsBackPress()
    {
        OpenMainMenu();
    }
    public void OnKeyboardBackPress()
    {
        OpenSettingsMenuHandle();
    }
    public void OnGamePadBackPress()
    {
        OpenSettingsMenuHandle();
    }
    #endregion

}