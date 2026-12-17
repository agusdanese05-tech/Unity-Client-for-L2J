using UnityEngine;
using UnityEngine.UIElements;

public abstract class L2UI : MonoBehaviour
{
    private VisualElement _rootElement;

    [SerializeField] private bool _uiLoaded = false;
    [SerializeField] private Focusable _focusedElement;
    [SerializeField] private bool _mouseOverUI = false;
    [SerializeField] private VisualElement _loadingElement;

    protected VisualElement _rootVisualContainer;
    protected VisualElement _popupVisualContainer;
    protected VisualElement _tooltipVisualContainer;
    protected VisualElement _slotVisualContainer;

    public bool MouseOverUI { get { return _mouseOverUI; } set { _mouseOverUI = value; } }
    public bool UILoaded { get { return _uiLoaded; } set { _uiLoaded = value; } }
    public VisualElement RootElement { get { return _rootElement; } }


    private bool _uiDocumentErrorLogged;
    private bool _uiRootLogged;
    private bool _uiLoadErrorLogged;

    protected virtual void Update()
    {
        if (_rootElement == null)
        {
            UIDocument document = GetComponent<UIDocument>();

            if (document == null)
            {
                if (!_uiDocumentErrorLogged)
                {
                    Debug.LogError("[UI-DIAG] No se encontró UIDocument en " + gameObject.name);
                    _uiDocumentErrorLogged = true;
                }
                return;
            }

            _rootElement = document.rootVisualElement;

            if (_rootElement != null && !_uiRootLogged)
            {
                Debug.LogError("[UI-DIAG] Root encontrado en " + gameObject.name +
                    " | panel=" + (_rootElement.panel != null) +
                    " | width=" + _rootElement.resolvedStyle.width +
                    " | height=" + _rootElement.resolvedStyle.height);
                _uiRootLogged = true;
            }
        }

        if (_rootElement != null && !_uiLoaded)
        {
            float width = _rootElement.resolvedStyle.width;

            if (!float.IsNaN(width) && width > 0)
            {
                Debug.LogError("[UI-DIAG] Ejecutando LoadUI en " + gameObject.name);
                LoadUI();
                _uiLoaded = true;
                Debug.LogError("[UI-DIAG] LoadUI completado en " + gameObject.name);
            }
            else if (!_uiLoadErrorLogged)
            {
                Debug.LogError("[UI-DIAG] Root sin tamaño válido en " + gameObject.name +
                    " | width=" + width +
                    " | panel=" + (_rootElement.panel != null));
                _uiLoadErrorLogged = true;
            }
        }

        if (_uiLoaded && _rootElement != null)
        {
            _focusedElement = _rootElement.focusController.focusedElement;
        }
    }

    public void BlurFocus()
    {
        if (_focusedElement != null)
        {
            _focusedElement.Blur();
        }
    }

    protected virtual void LoadUI()
    {
        _rootVisualContainer = _rootElement.Q<VisualElement>("UIContainer");
        _popupVisualContainer = _rootElement.Q<VisualElement>("UIContainerPopup");
        _tooltipVisualContainer = _rootElement.Q<VisualElement>("UIContainerTooltip");
        _slotVisualContainer = _rootElement.Q<VisualElement>("UIContainerSlot");
        _loadingElement = _rootElement.Q<VisualElement>("Loading");
    }

    public bool IsWindowContain(Vector2 vector2)
    {
        return _rootVisualContainer.worldBound.Contains(vector2);
    }

    public void StartLoading()
    {
        if (_loadingElement != null)
        {
            _loadingElement.style.display = DisplayStyle.Flex;
        }
    }

    public void StopLoading()
    {
        if (_loadingElement != null)
        {
            _loadingElement.style.display = DisplayStyle.None;
        }
    }

    public void SetHudVisible(bool visible)
    {
        if (_rootElement == null)
        {
            UIDocument document = GetComponent<UIDocument>();
            if (document != null)
            {
                _rootElement = document.rootVisualElement;
            }
        }

        if (_rootElement == null)
        {
            return;
        }

        _rootElement.style.visibility = visible ? Visibility.Visible : Visibility.Hidden;
        _rootElement.pickingMode = visible ? PickingMode.Position : PickingMode.Ignore;
    }
}
