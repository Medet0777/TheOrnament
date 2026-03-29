using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Temporary debug script — press 1, 2, 3 on keyboard to switch levels.
/// Attach to any GameObject in the Game scene. Remove before release.
/// </summary>
public class DebugLevelSwitch : MonoBehaviour
{
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.digit1Key.wasPressedThisFrame)
        {
            Debug.Log("Loading Level 1 (4x4)");
            GameManager.Instance.LoadLevel(1);
        }
        else if (kb.digit2Key.wasPressedThisFrame)
        {
            Debug.Log("Loading Level 2 (4x5)");
            GameManager.Instance.LoadLevel(2);
        }
        else if (kb.digit3Key.wasPressedThisFrame)
        {
            Debug.Log("Loading Level 3 (6x5)");
            GameManager.Instance.LoadLevel(3);
        }
    }
}
