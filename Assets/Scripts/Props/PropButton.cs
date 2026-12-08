using UnityEngine;
using UnityEngine.UI;

public class PropButton : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private Text usesText;
    [SerializeField] private Text levelText;
    [SerializeField] private GameObject addObject;
    [SerializeField] private GameObject countObject;
    [SerializeField] private GameObject lockMask;

    [Header("Configuration")]
    [SerializeField] private PropType propType;
    [SerializeField] private int requiredLevel = 1; // Level cần thiết để mở khóa prop button

    private void Awake()
    {

    }

    private void Start()
    {
        //if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);

        // Subscribe to prop uses changes
        PropManager.Instance.OnPropUsesChanged += OnPropUsesChanged;
        // GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
        // Initialize button state
        RefreshPropBtn();
    }

    private void OnDestroy()
    {
        if (PropManager.Instance != null)
        {
            PropManager.Instance.OnPropUsesChanged -= OnPropUsesChanged;
        }
    }

    private void UpdateButtonState()
    {
        PropData propData = PropManager.Instance.GetPropData(propType);
        if (propData == null) return;

        // Update icon
        if (iconImage != null && propData.icon != null)
        {
            iconImage.sprite = propData.icon;
        }

        // Update uses text and free object visibility
        int uses = PropManager.Instance.GetPropUses(propType);
        // Debug.Log("uses: " + uses);
        if (addObject != null)
        {
            addObject.SetActive(uses <= 0);
            // Debug.Log("addObject: " + addObject.activeSelf + " " + propType);
        }
        if (countObject != null)
        {
            countObject.SetActive(uses > 0);
            //Debug.Log("countObject: " + countObject.activeSelf + " " + propType);
        }
        if (usesText != null)
        {
            usesText.gameObject.SetActive(true);
            usesText.text = uses.ToString();
        }
    }

    private void UpdateLockState()
    {
        if (lockMask != null)
        {
            // Lock prop button khi game không ở trạng thái Playing hoặc level hiện tại < requiredLevel
            bool isLocked = GameManager.Instance.GetCurrentLevel() < requiredLevel;
            lockMask.SetActive(isLocked);
            levelText.text = "等级" + requiredLevel.ToString();
            button.interactable = !isLocked;
            if (isLocked)
            {
                addObject.SetActive(false);
                countObject.SetActive(false);
            }

        }
    }

    private void OnPropUsesChanged(PropType type, int uses)
    {
        if (type == propType)
        {
            UpdateButtonState();
        }
    }

    private void OnButtonClick()
    {
        int uses = PropManager.Instance.GetPropUses(propType);
        // Don't process click if button is locked
        if (GameManager.Instance.currentState != GameState.Playing)
            return;
        if (GameManager.Instance.uiManager.uiGame.isFreezing && propType == PropType.Freezing && uses > 0)
            return;
        if (uses > 0)
        {
            // Use the prop
            switch (propType)
            {
                case PropType.Freezing:
                    PropManager.Instance.Freezing();
                    break;
                case PropType.Hammer:
                    //PropManager.Instance.Hammer();
                    GameManager.Instance.uiManager.uiGame.OnHammer();
                    break;
                case PropType.Magic:
                    GameManager.Instance.uiManager.uiGame.OnMagic();
                    //PropManager.Instance.Magic();
                    break;
            }
        }
        else
        {
            // Show buy props popup
            GameManager.Instance.currentState = GameState.InPause;
            GameManager.Instance.uiManager.uiCoinDisplay.Show();
            GameManager.Instance.uiManager.uiBuyItem.Show(propType);
        }
    }
    public void RefreshPropBtn()
    {
        UpdateButtonState();
        UpdateLockState(); // Cập nhật trạng thái lock khi level thay đổi
    }
}