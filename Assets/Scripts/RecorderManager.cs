using TMPro;
using Unity.MLAgents.Demonstrations;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class RecorderManager : MonoBehaviour
{
    [SerializeField]
    private DemonstrationRecorder demonstrationRecorder;
    [SerializeField]
    private TMP_InputField inputField;
    private InputAction exit;

    private void Start() {
        inputField.onValueChanged.AddListener(UpdateRecorderFileName);
        exit = InputSystem.actions.FindAction("Menu");
    }

    private void OnDestroy() {
        inputField.onValueChanged.RemoveListener(UpdateRecorderFileName);
    }

    private void Update() {
        if (exit.WasPressedThisFrame()) {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private void UpdateRecorderFileName(string newName) {
        demonstrationRecorder.DemonstrationName = newName;
    }
}