using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdministratorMenuManager : MonoBehaviour
{
    [SerializeField, Tooltip("管理者メニューの最初の一覧画面")]
    private GameObject mainPanel;

    [SerializeField, Tooltip("シーン設定の詳細画面")]
    private GameObject sceneSettingPanel;

    [SerializeField, Tooltip("ゲーム設定の詳細画面")]
    private GameObject gameSettingPanel;

    [SerializeField, Tooltip("デバッグ情報の詳細画面")]
    private GameObject debugInfoDetailPanel;

    private Button scoreInfoButton;
    private GameObject scoreInfoPanel;
    private GameObject scoreListPanel;
    private TextMeshProUGUI scoreListText;
    private GameObject scoreHistoryConfirmPanel;


    void OnEnable()
    {
        // 管理者メニューを開いたときは、必ず一覧画面から表示する
        ShowMainPanel();
    }

    private void Start()
    {
        CreateScoreInfoButton();
    }

    public void ShowMainPanel()
    {
        HideScoreOverlays();
        SetAllPanelsInactive();
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void ShowSceneSettingPanel()
    {
        SetAllPanelsInactive();
        if (sceneSettingPanel != null) sceneSettingPanel.SetActive(true);
    }

    public void ShowGameSettingPanel()
    {
        SetAllPanelsInactive();
        if (gameSettingPanel != null) gameSettingPanel.SetActive(true);
    }

    public void ShowDebugInfoPanel()
    {
        HideScoreOverlays();
        SetAllPanelsInactive();
        if (debugInfoDetailPanel != null) debugInfoDetailPanel.SetActive(true);
    }

    public void CloseMenu()
    {
        HideScoreOverlays();
        SetAllPanelsInactive();
    }

    private void CreateScoreInfoButton()
    {
        if (mainPanel == null || scoreInfoButton != null)
        {
            return;
        }

        RectTransform gameSettingsRect =
            FindPanelItem("GameSettingButton") as RectTransform;
        RectTransform debugInfoRect =
            FindPanelItem("DebugInfoButton") as RectTransform;
        RectTransform forcedTerminationRect =
            FindPanelItem("ForcedTerminationButton") as RectTransform;

        float rowStep = 140f;
        if (gameSettingsRect != null && debugInfoRect != null)
        {
            float existingGap =
                gameSettingsRect.anchoredPosition.y -
                debugInfoRect.anchoredPosition.y;
            if (existingGap > 0f)
            {
                rowStep = Mathf.Min(rowStep, existingGap);
            }
        }

        GameObject buttonObject = new GameObject(
            "ScoreInfoButton",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        buttonObject.transform.SetParent(mainPanel.transform, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        if (gameSettingsRect != null)
        {
            buttonRect.anchoredPosition =
                gameSettingsRect.anchoredPosition - new Vector2(0f, rowStep);
            buttonRect.sizeDelta = gameSettingsRect.sizeDelta;
        }
        else
        {
            buttonRect.anchoredPosition = new Vector2(0f, -170f);
            buttonRect.sizeDelta = new Vector2(800f, 100f);
        }

        // 新しい項目をゲーム設定の直下に挿入し、後続項目を1行分下げる。
        if (debugInfoRect != null)
        {
            debugInfoRect.anchoredPosition -= new Vector2(0f, rowStep);
        }
        if (forcedTerminationRect != null)
        {
            forcedTerminationRect.anchoredPosition -= new Vector2(0f, rowStep);
        }

        Image buttonImage = buttonObject.GetComponent<Image>();
        Image gameSettingsImage =
            gameSettingsRect != null
                ? gameSettingsRect.GetComponent<Image>()
                : null;
        if (gameSettingsImage != null)
        {
            buttonImage.sprite = gameSettingsImage.sprite;
            buttonImage.color = gameSettingsImage.color;
            buttonImage.type = gameSettingsImage.type;
            buttonImage.material = gameSettingsImage.material;
        }

        scoreInfoButton = buttonObject.GetComponent<Button>();
        scoreInfoButton.targetGraphic = buttonImage;
        Button gameSettingsButton =
            gameSettingsRect != null
                ? gameSettingsRect.GetComponent<Button>()
                : null;
        if (gameSettingsButton != null)
        {
            scoreInfoButton.transition = gameSettingsButton.transition;
            scoreInfoButton.colors = gameSettingsButton.colors;
            scoreInfoButton.spriteState = gameSettingsButton.spriteState;
        }
        scoreInfoButton.onClick.AddListener(ShowScoreInfoPanel);

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);

        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI scoreHistoryButtonText =
            labelObject.GetComponent<TextMeshProUGUI>();
        scoreHistoryButtonText.text = "スコア情報";
        TextMeshProUGUI gameSettingsLabel =
            gameSettingsRect != null
                ? gameSettingsRect.GetComponentInChildren<TextMeshProUGUI>()
                : null;
        if (gameSettingsLabel != null)
        {
            scoreHistoryButtonText.font = gameSettingsLabel.font;
            scoreHistoryButtonText.fontSharedMaterial = gameSettingsLabel.fontSharedMaterial;
            scoreHistoryButtonText.fontSize = gameSettingsLabel.fontSize;
            scoreHistoryButtonText.fontStyle = gameSettingsLabel.fontStyle;
            scoreHistoryButtonText.fontWeight = gameSettingsLabel.fontWeight;
            scoreHistoryButtonText.alignment = gameSettingsLabel.alignment;
            scoreHistoryButtonText.color = gameSettingsLabel.color;
            scoreHistoryButtonText.enableAutoSizing = gameSettingsLabel.enableAutoSizing;
        }
        else
        {
            scoreHistoryButtonText.font = TMP_Settings.defaultFontAsset;
            scoreHistoryButtonText.fontSize = 30f;
            scoreHistoryButtonText.alignment = TextAlignmentOptions.Center;
            scoreHistoryButtonText.color = Color.black;
        }
        scoreHistoryButtonText.raycastTarget = false;
    }

    private Transform FindPanelItem(string itemName)
    {
        if (mainPanel == null)
        {
            return null;
        }

        Transform[] descendants = mainPanel.GetComponentsInChildren<Transform>(true);
        foreach (Transform descendant in descendants)
        {
            if (descendant.name == itemName)
            {
                return descendant;
            }
        }

        return null;
    }

    private void ShowScoreInfoPanel()
    {
        if (scoreInfoPanel == null)
        {
            CreateScoreInfoPanel();
        }

        HideScoreOverlays();
        scoreInfoPanel.SetActive(true);
        scoreInfoPanel.transform.SetAsLastSibling();
    }

    private void CreateScoreInfoPanel()
    {
        scoreInfoPanel = CreateOverlayPanel("ScoreInfoPanel");
        GameObject dialog = CreateDialog("ScoreInfoDialog", scoreInfoPanel.transform, new Vector2(1000f, 620f));
        TextMeshProUGUI templateLabel = GetTemplateLabel();

        TextMeshProUGUI title = CreateDialogText("Title", dialog.transform, templateLabel);
        title.text = "スコア情報";
        title.fontSize = 42f;
        title.rectTransform.anchoredPosition = new Vector2(0f, 220f);
        title.rectTransform.sizeDelta = new Vector2(900f, 90f);

        CreateDialogButton(
            "DeleteScoreHistoryButton",
            "スコア履歴を削除",
            dialog.transform,
            new Vector2(0f, 75f),
            templateLabel,
            ShowScoreHistoryConfirmation);
        CreateDialogButton(
            "ScoreListButton",
            "スコア一覧",
            dialog.transform,
            new Vector2(0f, -65f),
            templateLabel,
            ShowScoreListPanel);
        CreateDialogButton(
            "BackButton",
            "戻る",
            dialog.transform,
            new Vector2(0f, -205f),
            templateLabel,
            ShowMainPanel);

        scoreInfoPanel.SetActive(false);
    }

    private void ShowScoreHistoryConfirmation()
    {
        if (scoreHistoryConfirmPanel == null)
            CreateScoreHistoryConfirmation();

        HideScoreOverlays();
        scoreHistoryConfirmPanel.SetActive(true);
        scoreHistoryConfirmPanel.transform.SetAsLastSibling();
    }

    private void ShowScoreListPanel()
    {
        if (scoreListPanel == null)
            CreateScoreListPanel();

        RefreshScoreList();
        HideScoreOverlays();
        scoreListPanel.SetActive(true);
        scoreListPanel.transform.SetAsLastSibling();
    }

    private void CreateScoreListPanel()
    {
        scoreListPanel = CreateOverlayPanel("ScoreListPanel");
        GameObject dialog = CreateDialog("ScoreListDialog", scoreListPanel.transform, new Vector2(1100f, 700f));
        TextMeshProUGUI templateLabel = GetTemplateLabel();

        TextMeshProUGUI title = CreateDialogText("Title", dialog.transform, templateLabel);
        title.text = "スコア一覧";
        title.fontSize = 42f;
        title.rectTransform.anchoredPosition = new Vector2(0f, 265f);
        title.rectTransform.sizeDelta = new Vector2(1000f, 90f);

        scoreListText = CreateDialogText("Ranking", dialog.transform, templateLabel);
        scoreListText.fontSize = 34f;
        scoreListText.alignment = TextAlignmentOptions.Center;
        scoreListText.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        scoreListText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        scoreListText.rectTransform.anchoredPosition = new Vector2(0f, -5f);
        scoreListText.rectTransform.sizeDelta = new Vector2(900f, 430f);

        CreateDialogButton(
            "BackButton",
            "戻る",
            dialog.transform,
            new Vector2(0f, -275f),
            templateLabel,
            ShowScoreInfoPanel);

        scoreListPanel.SetActive(false);
    }

    private void RefreshScoreList()
    {
        if (scoreListText == null)
            return;

        var ranking = ScoreHistoryManager.LoadRanking();
        int displayCount = Mathf.Min(5, ranking.Count);
        if (displayCount == 0)
        {
            scoreListText.text = "スコア履歴がありません";
            return;
        }

        string rankingText = "";
        for (int index = 0; index < displayCount; index++)
        {
            rankingText += $"{index + 1}位　{ranking[index].score:N0}点";
            if (index < displayCount - 1)
                rankingText += "\n";
        }

        scoreListText.text = rankingText;
    }

    private GameObject CreateOverlayPanel(string objectName)
    {
        GameObject panel = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        panel.transform.SetParent(transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.65f);
        panelImage.raycastTarget = true;
        return panel;
    }

    private GameObject CreateDialog(string objectName, Transform parent, Vector2 size)
    {
        GameObject dialog = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        dialog.transform.SetParent(parent, false);

        RectTransform dialogRect = dialog.GetComponent<RectTransform>();
        dialogRect.anchorMin = new Vector2(0.5f, 0.5f);
        dialogRect.anchorMax = new Vector2(0.5f, 0.5f);
        dialogRect.anchoredPosition = Vector2.zero;
        dialogRect.sizeDelta = size;

        Image dialogImage = dialog.GetComponent<Image>();
        dialogImage.color = Color.white;
        dialogImage.raycastTarget = true;
        return dialog;
    }

    private TextMeshProUGUI GetTemplateLabel()
    {
        Transform gameSettingsItem = FindPanelItem("GameSettingButton");
        return gameSettingsItem != null
            ? gameSettingsItem.GetComponentInChildren<TextMeshProUGUI>()
            : null;
    }

    private void ReturnToScoreInfoPanel()
    {
        HideScoreOverlays();
        if (scoreInfoPanel != null)
        {
            scoreInfoPanel.SetActive(true);
            scoreInfoPanel.transform.SetAsLastSibling();
        }
    }

    private void HideScoreOverlays()
    {
        if (scoreInfoPanel != null) scoreInfoPanel.SetActive(false);
        if (scoreListPanel != null) scoreListPanel.SetActive(false);
        if (scoreHistoryConfirmPanel != null) scoreHistoryConfirmPanel.SetActive(false);
    }

    private void CreateScoreHistoryConfirmation()
    {
        scoreHistoryConfirmPanel = new GameObject(
            "ScoreHistoryConfirmationPanel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        scoreHistoryConfirmPanel.transform.SetParent(transform, false);

        RectTransform overlayRect =
            scoreHistoryConfirmPanel.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImage = scoreHistoryConfirmPanel.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.65f);
        overlayImage.raycastTarget = true;

        GameObject dialog = new GameObject(
            "ConfirmationDialog",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        dialog.transform.SetParent(scoreHistoryConfirmPanel.transform, false);

        RectTransform dialogRect = dialog.GetComponent<RectTransform>();
        dialogRect.anchorMin = new Vector2(0.5f, 0.5f);
        dialogRect.anchorMax = new Vector2(0.5f, 0.5f);
        dialogRect.anchoredPosition = Vector2.zero;
        dialogRect.sizeDelta = new Vector2(1000f, 380f);

        Image dialogImage = dialog.GetComponent<Image>();
        dialogImage.color = Color.white;
        dialogImage.raycastTarget = true;

        TextMeshProUGUI templateLabel =
            FindPanelItem("GameSettingButton") != null
                ? FindPanelItem("GameSettingButton")
                    .GetComponentInChildren<TextMeshProUGUI>()
                : null;

        TextMeshProUGUI message = CreateDialogText(
            "ConfirmationMessage",
            dialog.transform,
            templateLabel);
        message.text = "本当に削除しますか？";
        RectTransform messageRect = message.rectTransform;
        messageRect.anchorMin = new Vector2(0.5f, 0.5f);
        messageRect.anchorMax = new Vector2(0.5f, 0.5f);
        messageRect.anchoredPosition = new Vector2(0f, 85f);
        messageRect.sizeDelta = new Vector2(900f, 100f);
        message.fontSize = 40f;
        message.color = Color.black;

        CreateDialogButton(
            "YesButton",
            "はい",
            dialog.transform,
            new Vector2(-210f, -80f),
            templateLabel,
            ConfirmClearScoreHistory);
        CreateDialogButton(
            "NoButton",
            "いいえ",
            dialog.transform,
            new Vector2(210f, -80f),
            templateLabel,
            ReturnToScoreInfoPanel);

        scoreHistoryConfirmPanel.SetActive(false);
    }

    private TextMeshProUGUI CreateDialogText(
        string objectName,
        Transform parent,
        TextMeshProUGUI template)
    {
        GameObject labelObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        if (template != null)
        {
            label.font = template.font;
            label.fontSharedMaterial = template.fontSharedMaterial;
            label.fontSize = template.fontSize;
            label.fontStyle = template.fontStyle;
            label.fontWeight = template.fontWeight;
            label.alignment = TextAlignmentOptions.Center;
            label.color = template.color;
            label.enableAutoSizing = template.enableAutoSizing;
        }
        else
        {
            label.font = TMP_Settings.defaultFontAsset;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.black;
        }

        label.raycastTarget = false;
        return label;
    }

    private void CreateDialogButton(
        string objectName,
        string labelText,
        Transform parent,
        Vector2 position,
        TextMeshProUGUI templateLabel,
        UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = new Vector2(350f, 100f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        Button templateButton =
            FindPanelItem("GameSettingButton") != null
                ? FindPanelItem("GameSettingButton").GetComponent<Button>()
                : null;
        if (templateButton != null)
        {
            Image templateImage = templateButton.GetComponent<Image>();
            if (templateImage != null)
            {
                buttonImage.sprite = templateImage.sprite;
                buttonImage.color = templateImage.color;
                buttonImage.type = templateImage.type;
                buttonImage.material = templateImage.material;
            }
        }

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        if (templateButton != null)
        {
            button.transition = templateButton.transition;
            button.colors = templateButton.colors;
            button.spriteState = templateButton.spriteState;
        }
        button.onClick.AddListener(action);

        TextMeshProUGUI label = CreateDialogText(
            "Label",
            buttonObject.transform,
            templateLabel);
        label.text = labelText;
        label.fontSize = 32f;

        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    private void ConfirmClearScoreHistory()
    {
        if (ScoreHistoryManager.ClearHistory())
        {
            ReturnToScoreInfoPanel();
        }
    }


    /// <summary>
    /// すべてのパネルを非表示にする
    /// </summary>
    private void SetAllPanelsInactive()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (sceneSettingPanel != null) sceneSettingPanel.SetActive(false);
        if (gameSettingPanel != null) gameSettingPanel.SetActive(false);
        if (debugInfoDetailPanel != null) debugInfoDetailPanel.SetActive(false);
    }
}
