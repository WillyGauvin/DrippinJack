using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button confirmButton, cancelButton;

    private Action onConfirm;
    private Action onCancel;

    private void Awake()
    {
        confirmButton.onClick.AddListener(() => Confirm());
        cancelButton.onClick.AddListener(() => Cancel());
    }

    public void Show(string message, Action confirmCallback, Action cancelCallback = null)
    {
        gameObject.SetActive(true);
        messageText.text = message;

        onConfirm = confirmCallback;
        onCancel = cancelCallback;
    }

    private void Confirm()
    {
        onConfirm?.Invoke();
        gameObject.SetActive(false);
    }

    private void Cancel()
    {
        onCancel?.Invoke();
        gameObject.SetActive(false);
    }
}
