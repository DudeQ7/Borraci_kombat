using UnityEngine;
using UnityEngine.InputSystem.UI;

/// <summary>
/// The EventSystem's UI module has no actions assigned in this project, so buttons would not react.
/// Falls back to the Input System's default UI actions when none are set.
/// </summary>
[RequireComponent(typeof(InputSystemUIInputModule))]
public class UiInputSetup : MonoBehaviour
{
    private void Awake()
    {
        var module = GetComponent<InputSystemUIInputModule>();
        if (module.point == null)
        {
            module.AssignDefaultActions();
        }
    }
}
