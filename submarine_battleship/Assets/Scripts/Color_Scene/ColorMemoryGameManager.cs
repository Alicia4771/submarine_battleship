using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class ColorMemoryGameManager : MonoBehaviour
{
    // ============================================================
    // Session Phase
    // ============================================================

    public enum SessionPhase
    {
        Practice = 0,
        WaitingToStart = 1,
        Countdown = 2,
        MainGame = 3
    }


    // ============================================================
    // Constants
    // ============================================================

    private const float MinimumValue =
        0.0f;


    private const int UnlimitedEnemyCount =
        0;


    // ============================================================
    // Sensor
    // ============================================================

    [Header("Sensor")]

    [SerializeField]
    private SensorRead sensor;


    // ============================================================
    // Mission
    // ============================================================

    [Header("Mission")]

    [SerializeField]
    private ColorMemoryMissionManager
        colorMemoryMissionManager;


    // ============================================================
    // Ambient Contacts
    // ============================================================

    [Header("Surface Contacts")]

    [SerializeField]
    private AmbientContactSpawner
        ambientContactSpawner;


    [SerializeField]
    private bool resetAllContactsAfterMission =
        true;


    // ============================================================
    // Game Time
    // ============================================================

    [Header("Game Time")]

    [SerializeField, Tooltip(
        "本番ゲームの制限時間（秒）。標準は120秒（2分間）")]
    private float timeLimit =
        120.0f;


    [SerializeField]
    private string resultSceneName =
        "ResultScene";


    // ============================================================
    // Practice & Start Countdown
    // ============================================================

    [Header("Practice & Start Countdown")]

    [SerializeField, Tooltip(
        "ONなら、本番前に1分（60秒）の実戦練習フェーズを行う")]
    private bool enablePracticePhase =
        true;


    [SerializeField, Min(0.0f), Tooltip(
        "実戦練習フェーズの制限時間（秒）。標準は60秒（1分間）")]
    private float practiceTimeLimit =
        60.0f;


    [SerializeField, Tooltip(
        "ONなら、黒ボタン押下後に3,2,1カウントダウンしてから本番を開始する")]
    private bool enableStartCountdown =
        true;


    [SerializeField, Min(1), Tooltip(
        "本番開始前のカウントダウン秒数")]
    private int countdownSeconds =
        3;


    [SerializeField, Min(0.0f), Tooltip(
        "START! 表示を残す秒数")]
    private float startBannerDuration =
        0.7f;


    [SerializeField, Tooltip(
        "本番開始待機中に画面中央へ表示するメッセージ")]
    private string readyToStartMessage =
        "黒いボタンを押して\nスタート！";


    [SerializeField, Tooltip(
        "カウントダウン終了時に画面中央へ表示する文字")]
    private string countdownStartMessage =
        "START!";


    [SerializeField, Tooltip(
        "本番開始待機中にEnterキーでもスタートできるようにする")]
    private bool allowEnterKeyToStart =
        true;


    [SerializeField, Tooltip(
        "画面中央のスタート案内・カウントダウン表示用TMP_Text。" +
        "未設定の場合は実行時にCanvas中央へ自動生成する")]
    private TMP_Text centerBannerText;


    // ============================================================
    // Button5 Skip (Practice)
    // ============================================================

    [Header("Button5 Long Press Skip (Practice)")]

    [SerializeField, Tooltip(
        "ONなら、1分間の実戦練習中に緑ボタン（Button5）を長押しすることで" +
        "本番スタート待機（黒ボタン→3,2,1前）へ移動できる")]
    private bool enableButton5LongPressSkipInPractice =
        true;


    [SerializeField, Min(0.1f), Tooltip(
        "緑ボタン（Button5）の長押し判定秒数（約3秒）")]
    private float button5LongPressDuration =
        3.0f;


    [SerializeField, Tooltip(
        "練習開始時にButton5が押しっぱなしだった場合、" +
        "一度離された後の押下だけを受け付ける")]
    private bool requireButton5ReleaseBeforeSkip =
        true;


    private float timeCount =
        0.0f;


    // ============================================================
    // Enemy
    // ============================================================

    [Header("Color Memory Enemy")]

    [SerializeField]
    private GameObject colorMemoryEnemyPrefab;


    [SerializeField]
    private bool spawnFirstEnemyOnStart =
        true;


    [SerializeField]
    private float initialSpawnDelay =
        1.0f;


    [SerializeField]
    private float nextSpawnDelay =
        2.0f;


    [SerializeField]
    private int maximumEnemySpawnCount =
        UnlimitedEnemyCount;


    // ============================================================
    // Spawn position
    // ============================================================

    [Header("Enemy Spawn Position")]

    [SerializeField]
    private float enemyShipSpawnDistanceMagnification =
        2.0f;


    [SerializeField]
    private float enemyShipSpawnAngleMin =
        100.0f;


    [SerializeField]
    private float enemyShipSpawnAngleMax =
        270.0f;


    [SerializeField]
    private float enemyShipWorldY =
        0.0f;


    // ============================================================
    // Debug
    // ============================================================

    [Header("Debug")]

    [SerializeField]
    private bool debugLog =
        true;


    // ============================================================
    // Internal
    // ============================================================

    private SessionPhase currentPhase =
        SessionPhase.MainGame;


    private int enemyShipCount =
        0;


    private readonly List<GameObject>
        spawnedEnemyShips =
            new List<GameObject>();


    private bool waitingForRoundReset =
        false;


    private bool roundResetInProgress =
        false;


    // 制限時間に到達したか
    private bool timeLimitReached =
        false;


    // 制限時間到達時に通信送信中 / 判定中だったため、
    // MissionEvaluatedを待っているか
    private bool waitingForMissionEvaluationAfterTimeLimit =
        false;


    // ResultSceneへの重複遷移防止
    private bool resultSceneLoading =
        false;


    private Coroutine initialSpawnCoroutine;


    private Coroutine roundResetCoroutine;


    private Coroutine countdownCoroutine;


    private Coroutine startBannerHideCoroutine;


    private PeriscopeController periscopeController;


    private ExposureRiskManager exposureRiskManager;


    private ScoreManager scoreManager;


    private MenuPanelManager menuPanelManager;


    private ColorMemoryResultUIController
        colorMemoryResultUIController;


    private bool waitingStartButton1Released =
        false;


    private int previousWaitingStartButton1 =
        0;


    private bool button5ReleasedInPractice =
        false;


    private int previousRawButton5 =
        0;


    private bool isButton5Held =
        false;


    private float button5HoldTime =
        0.0f;


    private bool button5LongPressTriggered =
        false;


    // ============================================================
    // Start
    // ============================================================

    private void Start()
    {
        Time.timeScale =
            1.0f;


        ResolveReferences();


        EnsureCenterBannerText();


        HideCenterBanner();


        DataManager.Initialize();


        timeCount =
            MinimumValue;

        timeLimitReached =
            false;

        waitingForMissionEvaluationAfterTimeLimit =
            false;

        resultSceneLoading =
            false;


        SubscribeMissionEvents();


        bool hasEntryMode =
            ColorMemorySessionFlow
                .TryConsumeNextEntryMode(
                    out ColorMemorySessionFlow
                        .MainColorEntryMode entryMode
                );


        if (
            hasEntryMode &&
            entryMode ==
                ColorMemorySessionFlow
                    .MainColorEntryMode
                    .ReadyToStartMain
        )
        {
            AdministratorMenuManager administratorMenu =
                FindFirstObjectByType<AdministratorMenuManager>();

            if (administratorMenu != null)
            {
                administratorMenu.CloseMenu();
            }


            if (ambientContactSpawner != null)
            {
                ambientContactSpawner
                    .CancelAutoSpawnOnStart();
            }


            EnterWaitingToStartPhase();

            return;
        }


        if (
            enablePracticePhase &&
            practiceTimeLimit > MinimumValue
        )
        {
            EnterPracticePhase();

            return;
        }


        if (enableStartCountdown)
        {
            if (ambientContactSpawner != null)
            {
                ambientContactSpawner
                    .CancelAutoSpawnOnStart();
            }


            EnterWaitingToStartPhase();

            return;
        }


        EnterMainGamePhase(
            false
        );
    }


    // ============================================================
    // Update
    // ============================================================

    private void Update()
    {
        switch (currentPhase)
        {
            case SessionPhase.Practice:

                if (CheckButton5LongPressInPractice())
                {
                    return;
                }


                UpdateSensorData();

                UpdateGameTime();

                break;


            case SessionPhase.WaitingToStart:

                ClearGameplayInputsInDataManager();

                CheckWaitingToStartInput();

                break;


            case SessionPhase.Countdown:

                ClearGameplayInputsInDataManager();

                break;


            case SessionPhase.MainGame:
            default:

                UpdateSensorData();

                UpdateGameTime();

                break;
        }
    }


    // ============================================================
    // Destroy
    // ============================================================

    private void OnDestroy()
    {
        UnsubscribeMissionEvents();
    }


    // ============================================================
    // References
    // ============================================================

    private void ResolveReferences()
    {
        if (sensor == null)
        {
            sensor =
                FindFirstObjectByType<
                    SensorRead
                >();
        }


        if (
            colorMemoryMissionManager ==
            null
        )
        {
            colorMemoryMissionManager =
                FindFirstObjectByType<
                    ColorMemoryMissionManager
                >();
        }


        if (
            ambientContactSpawner ==
            null
        )
        {
            ambientContactSpawner =
                FindFirstObjectByType<
                    AmbientContactSpawner
                >();
        }


        if (periscopeController == null)
        {
            periscopeController =
                FindFirstObjectByType<
                    PeriscopeController
                >();
        }


        if (exposureRiskManager == null)
        {
            exposureRiskManager =
                FindFirstObjectByType<
                    ExposureRiskManager
                >();
        }


        if (scoreManager == null)
        {
            scoreManager =
                FindFirstObjectByType<
                    ScoreManager
                >();
        }


        if (menuPanelManager == null)
        {
            menuPanelManager =
                FindFirstObjectByType<
                    MenuPanelManager
                >();
        }


        if (colorMemoryResultUIController == null)
        {
            colorMemoryResultUIController =
                FindFirstObjectByType<
                    ColorMemoryResultUIController
                >();
        }
    }


    // ============================================================
    // Session Phases
    // ============================================================

    private void EnterPracticePhase()
    {
        currentPhase =
            SessionPhase.Practice;


        timeCount =
            MinimumValue;

        timeLimitReached =
            false;

        waitingForMissionEvaluationAfterTimeLimit =
            false;

        waitingForRoundReset =
            false;

        roundResetInProgress =
            false;


        HideCenterBanner();


        InitializeButton5PracticeSkip();


        if (periscopeController != null)
        {
            periscopeController.enabled =
                true;
        }


        if (menuPanelManager != null)
        {
            menuPanelManager.enabled =
                true;
        }


        if (exposureRiskManager != null)
        {
            exposureRiskManager.ResetRisk();

            exposureRiskManager
                .SetRiskSystemEnabled(
                    true
                );
        }


        if (scoreManager != null)
        {
            scoreManager
                .ResetTimeScoreAccumulator();

            scoreManager
                .SetTimeScoreEnabled(
                    true
                );
        }


        if (spawnFirstEnemyOnStart)
        {
            initialSpawnCoroutine =
                StartCoroutine(
                    SpawnFirstEnemyRoutine()
                );
        }


        if (debugLog)
        {
            Debug.Log(
                "1分間の実戦練習フェーズを開始しました（" +
                practiceTimeLimit +
                "秒）。"
            );
        }
    }


    private void EnterWaitingToStartPhase()
    {
        StopActivePhaseCoroutines();


        currentPhase =
            SessionPhase.WaitingToStart;


        timeCount =
            MinimumValue;

        timeLimitReached =
            false;

        waitingForMissionEvaluationAfterTimeLimit =
            false;

        waitingForRoundReset =
            false;

        roundResetInProgress =
            false;


        if (colorMemoryMissionManager != null)
        {
            colorMemoryMissionManager
                .CancelCurrentMission();
        }


        if (colorMemoryResultUIController != null)
        {
            colorMemoryResultUIController
                .HideImmediately();
        }


        ClearEnemies();


        if (ambientContactSpawner != null)
        {
            ambientContactSpawner
                .ClearSpawnedContacts();
        }


        if (menuPanelManager != null)
        {
            menuPanelManager.CloseSonarPanel();

            menuPanelManager.enabled =
                false;
        }


        if (exposureRiskManager != null)
        {
            exposureRiskManager
                .SetRiskSystemEnabled(
                    false
                );

            exposureRiskManager.ResetRisk();
        }


        if (scoreManager != null)
        {
            scoreManager
                .SetTimeScoreEnabled(
                    false
                );

            scoreManager
                .ResetTimeScoreAccumulator();
        }


        DataManager.Initialize();


        if (periscopeController != null)
        {
            periscopeController.SetLocalHeight(
                periscopeController
                    .GetInitialLocalY()
            );

            periscopeController
                .ResetYawToInitial();

            periscopeController.enabled =
                false;
        }


        ClearGameplayInputsInDataManager();


        int rawButton1 =
            ReadRawButton1();

        previousWaitingStartButton1 =
            rawButton1;

        waitingStartButton1Released =
            rawButton1 == 0;


        ShowCenterBanner(
            readyToStartMessage,
            78.0f,
            Color.white
        );


        if (debugLog)
        {
            Debug.Log(
                "本番スタート待機状態に入りました。黒いボタンで3,2,1カウントダウンを開始します。"
            );
        }
    }


    private void EnterCountdownPhase()
    {
        StopActivePhaseCoroutines();


        currentPhase =
            SessionPhase.Countdown;


        ClearGameplayInputsInDataManager();


        countdownCoroutine =
            StartCoroutine(
                StartCountdownRoutine()
            );
    }


    private IEnumerator StartCountdownRoutine()
    {
        int seconds =
            Mathf.Max(
                1,
                countdownSeconds
            );


        for (
            int remaining = seconds;
            remaining >= 1;
            remaining--
        )
        {
            ShowCenterBanner(
                remaining.ToString(),
                180.0f,
                Color.white
            );


            yield return
                new WaitForSecondsRealtime(
                    1.0f
                );
        }


        countdownCoroutine =
            null;


        EnterMainGamePhase(
            true
        );


        if (
            !string.IsNullOrEmpty(
                countdownStartMessage
            ) &&
            startBannerDuration >
            MinimumValue
        )
        {
            ShowCenterBanner(
                countdownStartMessage,
                140.0f,
                Color.yellow
            );


            startBannerHideCoroutine =
                StartCoroutine(
                    HideStartBannerAfterDelay()
                );
        }
        else
        {
            HideCenterBanner();
        }
    }


    private IEnumerator HideStartBannerAfterDelay()
    {
        yield return
            new WaitForSecondsRealtime(
                startBannerDuration
            );


        startBannerHideCoroutine =
            null;


        if (currentPhase == SessionPhase.MainGame)
        {
            HideCenterBanner();
        }
    }


    private void EnterMainGamePhase(
        bool spawnAmbientContactsNow
    )
    {
        StopActivePhaseCoroutines();


        currentPhase =
            SessionPhase.MainGame;


        Time.timeScale =
            1.0f;


        DataManager.Initialize();


        enemyShipCount =
            0;

        timeCount =
            MinimumValue;

        timeLimitReached =
            false;

        waitingForMissionEvaluationAfterTimeLimit =
            false;

        waitingForRoundReset =
            false;

        roundResetInProgress =
            false;


        UpdateSensorData();


        if (periscopeController != null)
        {
            periscopeController.enabled =
                true;

            periscopeController.RecenterYaw();
        }


        if (menuPanelManager != null)
        {
            menuPanelManager.CloseSonarPanel();

            menuPanelManager.enabled =
                true;
        }


        if (exposureRiskManager != null)
        {
            exposureRiskManager.ResetRisk();

            exposureRiskManager
                .SetRiskSystemEnabled(
                    true
                );
        }


        if (scoreManager != null)
        {
            scoreManager
                .ResetTimeScoreAccumulator();

            scoreManager
                .SetTimeScoreEnabled(
                    true
                );
        }


        if (
            spawnAmbientContactsNow &&
            ambientContactSpawner != null
        )
        {
            ambientContactSpawner
                .ClearSpawnedContacts();

            ambientContactSpawner
                .SpawnInitialContacts();
        }


        if (spawnFirstEnemyOnStart)
        {
            initialSpawnCoroutine =
                StartCoroutine(
                    SpawnFirstEnemyRoutine()
                );
        }


        if (debugLog)
        {
            Debug.Log(
                "色記憶ゲーム本番を開始しました（" +
                timeLimit +
                "秒）。"
            );
        }
    }


    private void StopActivePhaseCoroutines()
    {
        if (initialSpawnCoroutine != null)
        {
            StopCoroutine(
                initialSpawnCoroutine
            );

            initialSpawnCoroutine =
                null;
        }


        if (roundResetCoroutine != null)
        {
            StopCoroutine(
                roundResetCoroutine
            );

            roundResetCoroutine =
                null;
        }


        if (countdownCoroutine != null)
        {
            StopCoroutine(
                countdownCoroutine
            );

            countdownCoroutine =
                null;
        }


        if (startBannerHideCoroutine != null)
        {
            StopCoroutine(
                startBannerHideCoroutine
            );

            startBannerHideCoroutine =
                null;
        }
    }


    // ============================================================
    // Waiting To Start Input
    // ============================================================

    private void CheckWaitingToStartInput()
    {
        int currentButton1 =
            ReadRawButton1();


        bool button1Pressed =
            false;


        if (!waitingStartButton1Released)
        {
            if (currentButton1 == 0)
            {
                waitingStartButton1Released =
                    true;
            }
        }
        else if (
            currentButton1 == 1 &&
            previousWaitingStartButton1 != 1
        )
        {
            button1Pressed =
                true;
        }


        previousWaitingStartButton1 =
            currentButton1;


        bool enterPressed =
            allowEnterKeyToStart &&
            Keyboard.current != null &&
            (
                Keyboard.current
                    .enterKey
                    .wasPressedThisFrame
                ||
                Keyboard.current
                    .numpadEnterKey
                    .wasPressedThisFrame
            );


        if (!button1Pressed && !enterPressed)
        {
            return;
        }


        if (
            enableStartCountdown &&
            countdownSeconds > 0
        )
        {
            EnterCountdownPhase();
        }
        else
        {
            HideCenterBanner();

            EnterMainGamePhase(
                true
            );
        }
    }


    // ============================================================
    // Button5 Long Press Skip During Practice
    // ============================================================

    private void InitializeButton5PracticeSkip()
    {
        int rawButton5 =
            ReadRawButton5();


        previousRawButton5 =
            rawButton5;

        isButton5Held =
            false;

        button5HoldTime =
            0.0f;

        button5LongPressTriggered =
            false;


        if (requireButton5ReleaseBeforeSkip)
        {
            button5ReleasedInPractice =
                rawButton5 == 0;
        }
        else
        {
            button5ReleasedInPractice =
                true;
        }
    }


    private bool CheckButton5LongPressInPractice()
    {
        if (
            !enableButton5LongPressSkipInPractice ||
            sensor == null
        )
        {
            return false;
        }


        int currentButton5 =
            ReadRawButton5();


        if (!button5ReleasedInPractice)
        {
            previousRawButton5 =
                currentButton5;


            if (currentButton5 == 0)
            {
                button5ReleasedInPractice =
                    true;
            }


            return false;
        }


        bool pressedThisFrame =
            currentButton5 == 1 &&
            previousRawButton5 != 1;


        bool releasedThisFrame =
            currentButton5 == 0 &&
            previousRawButton5 == 1;


        previousRawButton5 =
            currentButton5;


        if (pressedThisFrame)
        {
            isButton5Held =
                true;

            button5HoldTime =
                0.0f;

            button5LongPressTriggered =
                false;
        }


        if (currentButton5 == 1 && isButton5Held)
        {
            button5HoldTime +=
                Time.unscaledDeltaTime;


            if (
                !button5LongPressTriggered &&
                button5HoldTime >=
                button5LongPressDuration
            )
            {
                button5LongPressTriggered =
                    true;


                if (debugLog)
                {
                    Debug.Log(
                        "練習中にButton5（緑）の長押しを検出したため、本番スタート待機へ移動します。"
                    );
                }


                EnterWaitingToStartPhase();

                return true;
            }
        }


        if (releasedThisFrame && isButton5Held)
        {
            // 実戦練習中の短押しは無効
            isButton5Held =
                false;

            button5HoldTime =
                0.0f;

            button5LongPressTriggered =
                false;
        }


        return false;
    }


    private int ReadRawButton1()
    {
        if (sensor == null)
        {
            return 0;
        }


        sensor.GetSensorData(
            out _,
            out _,
            out int button1,
            out _,
            out _,
            out _,
            out _,
            out _
        );

        return button1;
    }


    private int ReadRawButton5()
    {
        if (sensor == null)
        {
            return 0;
        }


        sensor.GetSensorData(
            out _,
            out _,
            out _,
            out _,
            out _,
            out _,
            out int button5,
            out _
        );

        return button5;
    }


    private void ClearGameplayInputsInDataManager()
    {
        DataManager.SetSensorButton1(0);
        DataManager.SetSensorButton2(0);
        DataManager.SetSensorButton3(0);
        DataManager.SetSensorButton4(0);
        DataManager.SetSensorButton5(0);
        DataManager.SetSensorButton6(0);
    }


    // ============================================================
    // Center Banner UI
    // ============================================================

    private TMP_FontAsset FindPreferredJapaneseFontAsset()
    {
        TMP_Text[] allTexts =
            FindObjectsByType<TMP_Text>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        for (
            int index = 0;
            index < allTexts.Length;
            index++
        )
        {
            TMP_Text candidate =
                allTexts[index];


            if (
                candidate != null &&
                candidate.font != null &&
                candidate.font.name.Contains(
                    "NotoSansJP"
                )
            )
            {
                return candidate.font;
            }
        }


        GameTimerUIController timerUI =
            FindFirstObjectByType<
                GameTimerUIController
            >();


        if (timerUI != null)
        {
            TMP_Text timerTmp =
                timerUI
                    .GetComponentInChildren<
                        TMP_Text
                    >(
                        true
                    );


            if (
                timerTmp != null &&
                timerTmp.font != null
            )
            {
                return timerTmp.font;
            }
        }


        for (
            int index = 0;
            index < allTexts.Length;
            index++
        )
        {
            if (
                allTexts[index] != null &&
                allTexts[index].font != null
            )
            {
                return allTexts[index].font;
            }
        }


        return null;
    }


    private void EnsureCenterBannerText()
    {
        if (centerBannerText != null)
        {
            return;
        }


        Canvas canvas =
            FindFirstObjectByType<Canvas>();


        if (canvas == null)
        {
            return;
        }


        TMP_FontAsset sharedFont =
            FindPreferredJapaneseFontAsset();


        GameObject bannerObject =
            new GameObject(
                "StartCountdownBannerText",
                typeof(RectTransform)
            );


        bannerObject.transform.SetParent(
            canvas.transform,
            false
        );

        bannerObject.transform.SetAsLastSibling();


        RectTransform rectTransform =
            bannerObject
                .GetComponent<RectTransform>();

        rectTransform.anchorMin =
            new Vector2(0.5f, 0.5f);

        rectTransform.anchorMax =
            new Vector2(0.5f, 0.5f);

        rectTransform.pivot =
            new Vector2(0.5f, 0.5f);

        rectTransform.anchoredPosition =
            new Vector2(0.0f, 20.0f);

        rectTransform.sizeDelta =
            new Vector2(1400.0f, 380.0f);


        TextMeshProUGUI tmp =
            bannerObject
                .AddComponent<TextMeshProUGUI>();


        if (sharedFont != null)
        {
            tmp.font =
                sharedFont;
        }


        tmp.alignment =
            TextAlignmentOptions.Center;

        tmp.fontStyle =
            FontStyles.Bold;

        tmp.fontSize =
            78.0f;

        tmp.color =
            Color.white;

        tmp.raycastTarget =
            false;

        tmp.extraPadding =
            true;

        tmp.textWrappingMode =
            TextWrappingModes.Normal;


        Material bannerMaterial =
            tmp.fontMaterial;

        if (bannerMaterial != null)
        {
            if (
                bannerMaterial.HasProperty(
                    ShaderUtilities.ID_OutlineWidth
                )
            )
            {
                bannerMaterial.EnableKeyword(
                    "OUTLINE_ON"
                );

                bannerMaterial.SetFloat(
                    ShaderUtilities.ID_OutlineWidth,
                    0.06f
                );

                bannerMaterial.SetColor(
                    ShaderUtilities.ID_OutlineColor,
                    new Color(0.0f, 0.0f, 0.0f, 0.85f)
                );

                if (
                    bannerMaterial.HasProperty(
                        ShaderUtilities.ID_OutlineSoftness
                    )
                )
                {
                    bannerMaterial.SetFloat(
                        ShaderUtilities.ID_OutlineSoftness,
                        0.02f
                    );
                }
            }


            if (
                bannerMaterial.HasProperty(
                    ShaderUtilities.ID_UnderlayColor
                )
            )
            {
                bannerMaterial.EnableKeyword(
                    "UNDERLAY_ON"
                );

                bannerMaterial.SetColor(
                    ShaderUtilities.ID_UnderlayColor,
                    new Color(0.0f, 0.0f, 0.0f, 0.45f)
                );

                bannerMaterial.SetFloat(
                    ShaderUtilities.ID_UnderlayOffsetX,
                    0.0f
                );

                bannerMaterial.SetFloat(
                    ShaderUtilities.ID_UnderlayOffsetY,
                    -0.35f
                );

                bannerMaterial.SetFloat(
                    ShaderUtilities.ID_UnderlayDilate,
                    0.05f
                );

                bannerMaterial.SetFloat(
                    ShaderUtilities.ID_UnderlaySoftness,
                    0.45f
                );
            }
        }


        centerBannerText =
            tmp;
    }


    private void ShowCenterBanner(
        string message,
        float fontSize,
        Color color
    )
    {
        EnsureCenterBannerText();


        if (centerBannerText == null)
        {
            return;
        }


        centerBannerText.text =
            message;

        centerBannerText.fontSize =
            fontSize;

        centerBannerText.color =
            color;

        centerBannerText
            .gameObject
            .SetActive(
                true
            );
    }


    private void HideCenterBanner()
    {
        if (centerBannerText == null)
        {
            return;
        }


        centerBannerText
            .gameObject
            .SetActive(
                false
            );
    }


    // ============================================================
    // Events
    // ============================================================

    private void SubscribeMissionEvents()
    {
        if (
            colorMemoryMissionManager ==
            null
        )
        {
            return;
        }


        colorMemoryMissionManager
            .MissionEvaluated +=
                HandleMissionEvaluated;


        colorMemoryMissionManager
            .MissionStateChanged +=
                HandleMissionStateChanged;
    }


    private void UnsubscribeMissionEvents()
    {
        if (
            colorMemoryMissionManager ==
            null
        )
        {
            return;
        }


        colorMemoryMissionManager
            .MissionEvaluated -=
                HandleMissionEvaluated;


        colorMemoryMissionManager
            .MissionStateChanged -=
                HandleMissionStateChanged;
    }


    // ============================================================
    // Result
    // ============================================================

    private void HandleMissionEvaluated(
        bool success
    )
    {
        if (
            currentPhase != SessionPhase.Practice &&
            currentPhase != SessionPhase.MainGame
        )
        {
            return;
        }


        // ========================================================
        // 制限時間後の最後の通信結果（本番のみ）
        // ========================================================

        if (
            currentPhase == SessionPhase.MainGame &&
            timeLimitReached &&
            waitingForMissionEvaluationAfterTimeLimit
        )
        {
            waitingForMissionEvaluationAfterTimeLimit =
                false;


            if (debugLog)
            {
                Debug.Log(
                    "制限時間後の最終色記憶通信判定が完了しました: " +
                    (
                        success
                            ? "成功"
                            : "失敗"
                    ) +
                    " / ResultSceneへ遷移します。"
                );
            }


            LoadResultScene();

            return;
        }


        if (!resetAllContactsAfterMission)
        {
            return;
        }


        waitingForRoundReset =
            true;
    }


    private void HandleMissionStateChanged(
        ColorMemoryMissionManager
            .MissionState state
    )
    {
        if (
            currentPhase != SessionPhase.Practice &&
            currentPhase != SessionPhase.MainGame
        )
        {
            return;
        }


        if (
            state !=
            ColorMemoryMissionManager
                .MissionState
                .Searching
        )
        {
            return;
        }


        if (
            !waitingForRoundReset ||
            roundResetInProgress
        )
        {
            return;
        }


        roundResetCoroutine =
            StartCoroutine(
                ResetRoundRoutine()
            );
    }


    // ============================================================
    // Round
    // ============================================================

    private IEnumerator ResetRoundRoutine()
    {
        waitingForRoundReset =
            false;


        roundResetInProgress =
            true;


        ClearEnemies();


        if (
            ambientContactSpawner !=
            null
        )
        {
            ambientContactSpawner
                .ClearSpawnedContacts();
        }


        yield return null;


        if (
            nextSpawnDelay >
            0.0f
        )
        {
            yield return
                new WaitForSeconds(
                    nextSpawnDelay
                );
        }


        if (
            currentPhase != SessionPhase.Practice &&
            currentPhase != SessionPhase.MainGame
        )
        {
            roundResetInProgress =
                false;

            roundResetCoroutine =
                null;

            yield break;
        }


        SpawnEnemy();


        if (
            ambientContactSpawner !=
            null
        )
        {
            ambientContactSpawner
                .SpawnInitialContacts();
        }


        roundResetInProgress =
            false;

        roundResetCoroutine =
            null;
    }


    // ============================================================
    // Initial spawn
    // ============================================================

    private IEnumerator SpawnFirstEnemyRoutine()
    {
        if (
            initialSpawnDelay >
            0.0f
        )
        {
            yield return
                new WaitForSeconds(
                    initialSpawnDelay
                );
        }


        if (
            currentPhase == SessionPhase.Practice ||
            currentPhase == SessionPhase.MainGame
        )
        {
            SpawnEnemy();
        }


        initialSpawnCoroutine =
            null;
    }


    // ============================================================
    // Spawn
    // ============================================================

    private bool SpawnEnemy()
    {
        if (
            colorMemoryEnemyPrefab ==
            null
        )
        {
            Debug.LogError(
                "ColorMemoryEnemyPrefabが設定されていません。"
            );


            return false;
        }


        if (
            maximumEnemySpawnCount !=
                UnlimitedEnemyCount
            &&
            enemyShipCount >=
                maximumEnemySpawnCount
        )
        {
            return false;
        }


        float submarineRotation =
            DataManager
                .GetSubmarineRotation();


        float angle =
            Random.Range(
                submarineRotation +
                enemyShipSpawnAngleMin,

                submarineRotation +
                enemyShipSpawnAngleMax
            );


        float distance =
            DataManager
                .GetEnemyShipRotateRadius()
            *
            enemyShipSpawnDistanceMagnification;


        Vector3 direction =
            Quaternion.Euler(
                0.0f,
                angle,
                0.0f
            )
            *
            Vector3.forward;


        Vector3 position =
            DataManager
                .GetSubmarinePosition()
            +
            direction *
            distance;


        position.y =
            enemyShipWorldY;


        GameObject enemy =
            Instantiate(
                colorMemoryEnemyPrefab,
                position,
                Quaternion.Euler(
                    0.0f,
                    angle,
                    0.0f
                )
            );


        if (
            enemy.GetComponent<
                ColorMemoryEnemyShip
            >() ==
            null
        )
        {
            Debug.LogError(
                "PrefabにColorMemoryEnemyShipがありません。"
            );


            Destroy(
                enemy
            );


            return false;
        }


        enemyShipCount++;


        string enemyName =
            "EnemyShip_" +
            enemyShipCount;


        enemy.name =
            enemyName;


        DataManager.AddEnemyShip(
            enemyName
        );


        spawnedEnemyShips.Add(
            enemy
        );


        if (debugLog)
        {
            Debug.Log(
                "ColorMemory Enemy生成: " +
                enemyName
            );
        }


        return true;
    }


    // ============================================================
    // Clear
    // ============================================================

    private void ClearEnemies()
    {
        for (
            int i =
                spawnedEnemyShips.Count - 1;

            i >= 0;

            i--
        )
        {
            GameObject enemy =
                spawnedEnemyShips[i];


            if (enemy == null)
            {
                continue;
            }


            DataManager.DeleteEnemyShip(
                enemy.name
            );


            enemy.SetActive(
                false
            );


            Destroy(
                enemy
            );
        }


        spawnedEnemyShips.Clear();
    }


    // ============================================================
    // Sensor
    // ============================================================

    private void UpdateSensorData()
    {
        if (sensor == null)
        {
            return;
        }


        sensor.GetSensorData(
            out float yaw,
            out float speed,
            out int button1,
            out int button2,
            out int button3,
            out int button4,
            out int button5,
            out int button6
        );


        DataManager.SetSensorYaw(
            yaw
        );


        DataManager.SetSensorSpeed(
            speed
        );


        DataManager.SetSensorButton1(
            button1
        );


        DataManager.SetSensorButton2(
            button2
        );


        DataManager.SetSensorButton3(
            button3
        );


        DataManager.SetSensorButton4(
            button4
        );


        DataManager.SetSensorButton5(
            button5
        );


        DataManager.SetSensorButton6(
            button6
        );
    }


    // ============================================================
    // Time
    // ============================================================

    private void UpdateGameTime()
    {
        float activeLimit =
            GetActivePhaseTimeLimit();


        if (
            activeLimit <=
            MinimumValue
        )
        {
            return;
        }


        // 制限時間到達後は、
        // 最終通信判定待ちまたはScene遷移待ちなので
        // 時間をそれ以上進めない。
        if (
            timeLimitReached ||
            resultSceneLoading
        )
        {
            return;
        }


        timeCount +=
            Time.deltaTime;


        if (
            timeCount <
            activeLimit
        )
        {
            return;
        }


        // UIも00:00で止まるようにする
        timeCount =
            activeLimit;


        if (currentPhase == SessionPhase.Practice)
        {
            if (debugLog)
            {
                Debug.Log(
                    "1分間の実戦練習が終了しました。本番スタート待機へ移行します。"
                );
            }


            EnterWaitingToStartPhase();

            return;
        }


        timeLimitReached =
            true;


        // 制限時間を超えた待機時間では
        // 時間スコアを増やさない。
        StopTimeScore();


        // 送信中 / 判定中なら、
        // 成功・失敗が確定してから終了する。
        if (
            ShouldWaitForMissionEvaluation()
        )
        {
            waitingForMissionEvaluationAfterTimeLimit =
                true;


            if (debugLog)
            {
                Debug.Log(
                    "制限時間に到達しましたが、" +
                    "色記憶通信の送信中または判定中のため、" +
                    "最終判定を待ちます。"
                );
            }


            return;
        }


        LoadResultScene();
    }


    private float GetActivePhaseTimeLimit()
    {
        if (currentPhase == SessionPhase.Practice)
        {
            return practiceTimeLimit;
        }


        return timeLimit;
    }


    // ============================================================
    // 制限時間到達時に通信判定を待つべきか
    // ============================================================

    private bool ShouldWaitForMissionEvaluation()
    {
        if (
            colorMemoryMissionManager ==
            null
        )
        {
            return false;
        }


        ColorMemoryMissionManager.MissionState
            state =
                colorMemoryMissionManager
                    .GetCurrentState();


        return
            state ==
                ColorMemoryMissionManager
                    .MissionState
                    .Transmitting
            ||
            state ==
                ColorMemoryMissionManager
                    .MissionState
                    .Evaluating;
    }


    // ============================================================
    // 時間スコア停止
    // ============================================================

    private void StopTimeScore()
    {
        if (scoreManager == null)
        {
            scoreManager =
                FindFirstObjectByType<
                    ScoreManager
                >();
        }


        if (scoreManager == null)
        {
            return;
        }


        scoreManager
            .SetTimeScoreEnabled(
                false
            );
    }


    // ============================================================
    // ResultScene
    // ============================================================

    private void LoadResultScene()
    {
        if (resultSceneLoading)
        {
            return;
        }


        resultSceneLoading =
            true;


        SceneManager.LoadScene(
            resultSceneName
        );
    }


    // ============================================================
    // Game Time Public API
    // ============================================================

    public SessionPhase GetCurrentPhase()
    {
        return currentPhase;
    }


    public float GetTimeLimit()
    {
        return GetActivePhaseTimeLimit();
    }


    public float GetElapsedTime()
    {
        return timeCount;
    }


    public float GetRemainingTime()
    {
        float activeLimit =
            GetActivePhaseTimeLimit();


        if (activeLimit <= MinimumValue)
        {
            return 0.0f;
        }


        if (
            currentPhase == SessionPhase.WaitingToStart ||
            currentPhase == SessionPhase.Countdown
        )
        {
            return activeLimit;
        }


        return Mathf.Max(
            MinimumValue,
            activeLimit - timeCount
        );
    }


    public bool GetIsUnlimitedTime()
    {
        return
            GetActivePhaseTimeLimit() <=
            MinimumValue;
    }


    public bool GetHasTimeLimitReached()
    {
        return
            timeLimitReached;
    }


    public bool GetIsWaitingForFinalMissionEvaluation()
    {
        return
            waitingForMissionEvaluationAfterTimeLimit;
    }


    // ============================================================
    // Inspector
    // ============================================================

    private void OnValidate()
    {
        timeLimit =
            Mathf.Max(
                MinimumValue,
                timeLimit
            );


        practiceTimeLimit =
            Mathf.Max(
                MinimumValue,
                practiceTimeLimit
            );


        countdownSeconds =
            Mathf.Max(
                1,
                countdownSeconds
            );


        startBannerDuration =
            Mathf.Max(
                MinimumValue,
                startBannerDuration
            );


        button5LongPressDuration =
            Mathf.Max(
                0.1f,
                button5LongPressDuration
            );


        initialSpawnDelay =
            Mathf.Max(
                MinimumValue,
                initialSpawnDelay
            );


        nextSpawnDelay =
            Mathf.Max(
                MinimumValue,
                nextSpawnDelay
            );


        enemyShipSpawnDistanceMagnification =
            Mathf.Max(
                MinimumValue,
                enemyShipSpawnDistanceMagnification
            );


        maximumEnemySpawnCount =
            Mathf.Max(
                0,
                maximumEnemySpawnCount
            );
    }
}
