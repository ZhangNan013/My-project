using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BackButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    public GameObject tips;
    public Button buttonClose;
    public Button buttonCancel;
    public Button buttonRegister;

    public void onBackButtonClicked() {
        tips.SetActive(false);
        buttonClose.enabled = true;
        buttonCancel.enabled = true;
        buttonRegister.enabled = true;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        gameObject.transform.localScale = Vector3.one * 1.2f;
    }

    public void OnPointerExit(PointerEventData eventData) {
        gameObject.transform.localScale = Vector3.one;
    }
}
