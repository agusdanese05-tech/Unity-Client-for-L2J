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
    private bool _uiLoadExceptionLogged;

    protected virtual void Update()
    {
        UIDocument document = GetComponent<UIDocument>();

        if (document == null)
        {
            if (!_uiDocumentErrorLogged)
            {
                Debug.LogError("[UI] No se encontró UIDocument en " + gameObject.name);
                _uiDocumentErrorLogged = true;
            }
            return;
        }

        VisualElement root = document.rootVisualElement;

        if (root == null)
            return;

        _rootElement = root;

        if (!_uiLoaded)
        {
            // Esperar hasta que UI Toolkit conecte el documento a su panel.
            if (root.panel == null)
                return;

            float width = root.resolvedStyle.width;
            float height = root.resolvedStyle.height;

            if (float.IsNaN(width) || float.IsNaN(height) ||
                float.IsInfinity(width) || float.IsInfinity(height) ||
                width <= 0 || height <= 0)
                return;

            try
            {
                Debug.LogError("[UI] Inicializando interfaz: " +
                    gameObject.name + " (" + width + "x" + height + ")");

                LoadUI();
                _uiLoaded = true;

                Debug.LogError("[UI] Interfaz inicializada correctamente: " +
                    gameObject.name);
            }
            catch (System.Exception ex)
            {
                if (!_uiLoadExceptionLogged)
                {
                    Debug.LogError("[UI] Error al construir la interfaz: " +
                        gameObject.name);
                    Debug.LogException(ex, this);
                    _uiLoadExceptionLogged = true;
                }
            }
        }

        if (_uiLoaded && _rootElement != null &&
            _rootElement.focusController != null)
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
