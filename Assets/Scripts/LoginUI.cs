using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour {
    public GameObject tips;
    public GameObject loginUI;
    public InputField accountInput;
    public InputField passwordInput;
    public InputField passwordEnterInput;
    public InputField phoneInput;
    public Button closeButton;
    public Button cancelButton;
    public Button registerButton;

    public void onCancelButtonClicked() {
        accountInput.text = "";
        passwordInput.text = "";
        passwordEnterInput.text = "";
        phoneInput.text = "";
    }

    public void onRegisterButtonClicked() {
        if (passwordEnterInput.text != passwordInput.text) {
            tips.SetActive(true);
            closeButton.enabled = false;
            cancelButton.enabled = false;
            registerButton.enabled = false;

        }
        else {
            PlayerPrefs.SetString("account", accountInput.text);
            PlayerPrefs.SetString("passwordInput", passwordInput.text);
            PlayerPrefs.SetString("passwordEnterInput", passwordEnterInput.text);
            PlayerPrefs.SetInt("phoneInput", int.Parse(phoneInput.text));
        }
    }

    public void onCloseButtonClicked() {
        loginUI.SetActive(false);
    }


}
