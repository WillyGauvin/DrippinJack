using UnityEngine;
using System;
public class ScreenShot : MonoBehaviour
{

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            ScreenCapture.CaptureScreenshot("screenshot-" + DateTime.Now.ToString("yyy-MM-dd-HH-mm-ss") + ".png");
        }
    }
#endif
}
