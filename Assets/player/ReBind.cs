using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ReBind : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputActionRebindingExtensions.RebindingOperation m_rebindingOperation;
    private InputAction m_jumpAction;
    private Button rebindButton;
    private Label m_rebindLabel;

    private void Awake(){
        m_jumpAction = InputActions.FindAction("Jump");
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        rebindButton = root.Q<Button>("RebindButton");
        m_rebindLabel = root.Q<Label>("RebindLabel");
    }

    private void OnEnable(){
        rebindButton.Focus();
        rebindButton.clicked += Rebind;
    }

    private void OnDisable(){
        rebindButton.clicked -= Rebind;
    }

    void Rebind(){
        InputActions.FindActionMap("Player").Disable();
        m_rebindLabel.text = "Выбери новую кнопку пжлста";
        rebindButton.SetEnabled(false);
        m_rebindingOperation = m_jumpAction.PerformInteractiveRebinding().OnComplete(operation => RebindingCompleted());
        m_rebindingOperation.Start();
    }

    void RebindingCompleted(){
        m_rebindingOperation.Dispose();
        string newBinding = m_jumpAction.bindings[0].effectivePath;
        m_rebindLabel.text = $"Готово! Новая кнопка: {newBinding}";

        InputActions.FindActionMap("Player").Enable();

        var rebinds = InputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
    }
}