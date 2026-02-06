using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-600)]

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    public enum TimeType
    {
        Global,
        Pause,
        Tutorial,
    }

    private static Dictionary<TimeType, float> timeScales = new Dictionary<TimeType, float>();

    public static Action OnTimeChanged;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void LateUpdate()
    {
        Time.timeScale = GetTimeScale();
    }
    public float GetTimeScale()
    {
        float timeScale = 1f;
        foreach (var keyValue in timeScales)
        {
            timeScale *= keyValue.Value;
        }

        return timeScale;
    }

    public void Set(float scale, TimeManager.TimeType type = TimeType.Global)
    {
        if (timeScales.ContainsKey(type) && timeScales[type] == scale)
            return;

        SetTarget(scale, 0, type);
    }

    public void SetTarget(float scale, float time, TimeManager.TimeType type = TimeType.Global)
    {
        if (timeScales.ContainsKey(type) && timeScales[type] == scale)
            return;

        timeScales[type] = scale;
        UpdateControls();
        OnTimeChanged?.Invoke();
    }

    private void UpdateControls()
    {
        if (GetTimeScale() > 0.0f && SceneManager.GetActiveScene().buildIndex > 1)
        {
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.SetActionMap(PlayerController.ActionMap.Player);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.SetActionMap(PlayerController.ActionMap.UI);
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}