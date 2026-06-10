using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public VisualTreeAsset loginLayout;
    public VisualTreeAsset signupLayout;
    public VisualTreeAsset mainLayout;

    private UIDocument _uiDocument;
    private VisualElement _root;

    void OnEnable()
    {
        _uiDocument = GetComponent<UIDocument>();
        ShowLogin();
    }

    public void ShowLogin()
    {
        _root = _uiDocument.rootVisualElement;
        _root.Clear();
        loginLayout.CloneTree(_root);

        var loginBtn = _root.Q<Button>("login-button");
        var signupBtn = _root.Q<Button>("goto-signup-button");

        loginBtn.clicked += () => {
            Debug.Log("Login clicado!");
            ShowMain();
        };

        signupBtn.clicked += () => ShowSignup();
    }

    public void ShowSignup()
    {
        _root = _uiDocument.rootVisualElement;
        _root.Clear();
        signupLayout.CloneTree(_root);

        var signupBtn = _root.Q<Button>("signup-button");
        var loginBtn = _root.Q<Button>("goto-login-button");

        signupBtn.clicked += () => {
            Debug.Log("Cadastro realizado!");
            ShowLogin();
        };

        loginBtn.clicked += () => ShowLogin();
    }

    public void ShowMain()
    {
        _root = _uiDocument.rootVisualElement;
        _root.Clear();
        mainLayout.CloneTree(_root);

        var logoutBtn = _root.Q<Button>("logout-button");
        var placeOrderBtn = _root.Q<Button>("place-order-button");
        var totalPriceLabel = _root.Q<Label>("total-price");

        float total = 0;

        // Simulação de adicionar itens
        _root.Q<Button>("add-item-1").clicked += () => { total += 35.00f; totalPriceLabel.text = $"R$ {total:F2}"; };
        _root.Q<Button>("add-item-2").clicked += () => { total += 45.00f; totalPriceLabel.text = $"R$ {total:F2}"; };
        _root.Q<Button>("add-item-3").clicked += () => { total += 60.00f; totalPriceLabel.text = $"R$ {total:F2}"; };

        logoutBtn.clicked += () => ShowLogin();

        placeOrderBtn.clicked += () => {
            Debug.Log($"Pedido finalizado! Valor total: R$ {total:F2}");
            total = 0;
            totalPriceLabel.text = "R$ 0,00";
            // Aqui poderia abrir um popup de sucesso
        };
    }
}
