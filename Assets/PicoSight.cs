using UnityEngine;
using UnityEngine.XR;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.XR.PXR;
#endif

// A head-locked reticle and live control hint for standalone play.
public class PicoSight : MonoBehaviour
{
    TextMesh hint;
    bool lastConnected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (Camera.main && !Camera.main.GetComponent<PicoSight>())
            Camera.main.gameObject.AddComponent<PicoSight>();
    }

    void Start()
    {
        if (!XRSettings.isDeviceActive) { enabled = false; return; }
        MakeText("Aim", "+", 0, .006f);
        hint = MakeText("Control mode", "Hold gaze to select", -.39f, .003f);
        InvokeRepeating(nameof(CheckController), 0, 1);
    }

    TextMesh MakeText(string id, string value, float y, float scale)
    {
        var mesh = new GameObject(id).AddComponent<TextMesh>();
        mesh.transform.SetParent(transform,false);
        mesh.transform.localPosition = new Vector3(0,y,1.3f);
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.fontSize = 48;
        mesh.characterSize = scale;
        mesh.text = value;
        mesh.color = new Color(.75f,.95f,1);
        return mesh;
    }

    void CheckController()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        bool connected = PXR_Input.IsControllerConnected(PXR_Input.Controller.RightController);
#else
        bool connected = InputDevices.GetDeviceAtXRNode(XRNode.RightHand).isValid;
#endif
        if (connected == lastConnected) return;
        lastConnected = connected;
        hint.text = connected ? "Right trigger or hold gaze" : "Hold gaze to select";
    }
}
