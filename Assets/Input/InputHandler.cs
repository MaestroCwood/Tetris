using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YG;

public class InputHandler : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerClickHandler
{
    public enum InputButton { Left, Right, Down, RotateLeft, RotateRight, HardDrop }

    [Header("Movement Buttons")]
    public Button leftButton;
    public Button rightButton;
    public Button downButton;

    [Header("Action Buttons")]
    public Button rotateLeftButton;
    public Button rotateRightButton;
    public Button hardDropButton;

    // Состояния удержания
    private bool _isLeftPressed = false;
    private bool _isRightPressed = false;
    private bool _isDownPressed = false;

    // Флаги однократного нажатия (сбрасываются каждый кадр)
    private bool _rotateLeftPressed = false;
    private bool _rotateRightPressed = false;
    private bool _hardDropPressed = false;

    private bool _isMobile;

    void Start()
    {   
        _isMobile = YG2.envir.isMobile;
        // Подписываемся на события кнопок
        if (leftButton != null) leftButton.onClick.AddListener(() => { });
        if (rightButton != null) rightButton.onClick.AddListener(() => { });
        if (downButton != null) downButton.onClick.AddListener(() => { });
        if (rotateLeftButton != null) rotateLeftButton.onClick.AddListener(() => _rotateLeftPressed = true);
        if (rotateRightButton != null) rotateRightButton.onClick.AddListener(() => _rotateRightPressed = true);
        if (hardDropButton != null) hardDropButton.onClick.AddListener(() => _hardDropPressed = true);
    }

    // === IPointerDownHandler / IPointerUpHandler для удержания ===

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pointerPress == leftButton?.gameObject) _isLeftPressed = true;
        else if (eventData.pointerPress == rightButton?.gameObject) _isRightPressed = true;
        else if (eventData.pointerPress == downButton?.gameObject) _isDownPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerPress == leftButton?.gameObject) _isLeftPressed = false;
        else if (eventData.pointerPress == rightButton?.gameObject) _isRightPressed = false;
        else if (eventData.pointerPress == downButton?.gameObject) _isDownPressed = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Однократные действия уже обрабатываются через onClick выше
    }

    // === Публичные методы для запроса состояния ===

    public bool GetMoveLeft() => _isMobile ? _isLeftPressed : Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
    public bool GetMoveRight() => _isMobile ? _isRightPressed : Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
    public bool GetMoveDown() => _isMobile ? _isDownPressed : Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

    public bool GetRotateLeft()
    {
        if (_rotateLeftPressed) return true;
        return !_isMobile && (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.UpArrow));
    }

    public bool GetRotateRight()
    {
        if (_rotateRightPressed) return true;
        return !_isMobile && Input.GetKeyDown(KeyCode.E);
    }

    public bool GetHardDrop()
    {
        if (_hardDropPressed) return true;
        return !_isMobile && Input.GetKeyDown(KeyCode.Space);
    }

    // Сброс однократных действий (вызывать каждый кадр из Update)
    public void ResetFrameInput()
    {
        _rotateLeftPressed = false;
        _rotateRightPressed = false;
        _hardDropPressed = false;
    }
}