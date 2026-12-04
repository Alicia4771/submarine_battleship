using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    [Header("Sensor")]
    [SerializeField, Tooltip("センサ値を受信するSensorRead")]
    private SensorRead sensorRead;

    [Header("Scene")]
    [SerializeField, Tooltip("チュートリアル選択シーン名")]
    private string tutorialChooseSceneName = "Tuto_choose";

    private int previousButton1;
    private bool isChangingScene;
    private GameObject administratorMenuInstance;

    private void Start()
    {
        Time.timeScale = 1f;
        MenuPanelManager.SetAdministratorMenuOpenForStartScene(false);
        InitializeAdministratorMenu();

        if (sensorRead == null)
            sensorRead = FindFirstObjectByType<SensorRead>();

        if (sensorRead != null)
            previousButton1 = sensorRead.GetButton1();
        else
            Debug.LogWarning("StartSceneManager: SensorReadが見つかりません。");
    }

    private void Update()
    {
        if (isChangingScene)
            return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleAdministratorMenu();
            return;
        }

        if (administratorMenuInstance != null && administratorMenuInstance.activeSelf)
            return;

        CheckButton1();
        CheckKeyboardAndGamepad();
    }

    private void InitializeAdministratorMenu()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        GameObject prefab = Resources.Load<GameObject>("AdministratorMenu");
        if (canvas == null || prefab == null)
        {
            Debug.LogWarning("StartSceneManager: 管理者メニューまたはCanvasが見つかりません。");
            return;
        }

        administratorMenuInstance = Instantiate(prefab, canvas.transform, false);
        administratorMenuInstance.SetActive(false);
    }

    private void ToggleAdministratorMenu()
    {
        if (administratorMenuInstance == null)
            return;

        bool shouldOpen = !administratorMenuInstance.activeSelf;
        if (!shouldOpen)
        {
            AdministratorMenuManager manager =
                administratorMenuInstance.GetComponent<AdministratorMenuManager>();
            if (manager != null)
                manager.CloseMenu();
        }

        administratorMenuInstance.SetActive(shouldOpen);
        if (shouldOpen)
            administratorMenuInstance.transform.SetAsLastSibling();

        MenuPanelManager.SetAdministratorMenuOpenForStartScene(shouldOpen);
    }

    private void CheckButton1()
    {
        if (sensorRead == null)
            return;

        int currentButton1 = sensorRead.GetButton1();
        if (currentButton1 == 1 && previousButton1 != 1)
            ChangeToTutorialChooseScene();

        previousButton1 = currentButton1;
    }

    private void CheckKeyboardAndGamepad()
    {
        bool enterPressed = Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame);
        Gamepad gamepad = Gamepad.current;
        bool gamepadPressed = gamepad != null && gamepad.buttonEast.wasPressedThisFrame;

        if (enterPressed || gamepadPressed)
            ChangeToTutorialChooseScene();
    }

    private void ChangeToTutorialChooseScene()
    {
        if (isChangingScene)
            return;

        isChangingScene = true;
        MenuPanelManager.SetAdministratorMenuOpenForStartScene(false);
        Time.timeScale = 1f;
        ColorMemorySessionFlow.Reset();
        SceneManager.LoadScene(tutorialChooseSceneName);
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(tutorialChooseSceneName))
            tutorialChooseSceneName = "Tuto_choose";
    }
}
