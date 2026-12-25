using UnityEngine;
using UnityEngine.XR;
using System.Collections;
using System.Collections.Generic;

public class OrbitRecall : MonoBehaviour
{
    readonly List<int> pattern = new List<int>();
    readonly Renderer[] stars = new Renderer[6];
    readonly Color idle = new Color(.12f,.42f,.63f);
    readonly Color gold = new Color(1f,.72f,.18f);
    Camera eye;
    TextMesh label;
    bool playing, armed = true;
    int cursor, focus = -1, best;
    float dwell;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!FindObjectOfType<OrbitRecall>())
            new GameObject("Orbit Recall").AddComponent<OrbitRecall>();
    }

    IEnumerator Start()
    {
        eye = Camera.main;
        if (!eye) eye = new GameObject("View").AddComponent<Camera>();
        eye.clearFlags = CameraClearFlags.SolidColor;
        eye.backgroundColor = new Color(.018f,.032f,.09f);
        best = PlayerPrefs.GetInt("LongestOrbit");
        yield return null;
        transform.position = eye.transform.position;
        transform.rotation = Quaternion.Euler(0,eye.transform.eulerAngles.y,0);
        var shader = Shader.Find("Unlit/Color");
        if (!shader) shader = Shader.Find("Standard");
        for (int i=0;i<6;i++)
        {
            float angle = Mathf.PI*i/3;
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.transform.SetParent(transform,false);
            ball.transform.localPosition = new Vector3(
                1.12f*Mathf.Sin(angle),.68f*Mathf.Cos(angle),2.4f+.32f*Mathf.Cos(2*angle));
            ball.transform.localScale = Vector3.one*.24f;
            stars[i] = ball.GetComponent<Renderer>();
            stars[i].material = new Material(shader);
            Paint(i,idle);
        }
        label = new GameObject("Status").AddComponent<TextMesh>();
        label.transform.SetParent(transform,false);
        label.transform.localPosition = Vector3.forward*2.2f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = 64;
        label.characterSize = .009f;
        yield return new WaitForSeconds(1);
        yield return NextRound();
    }

    void Paint(int i,Color color)
    {
        stars[i].material.color = color;
    }

    IEnumerator NextRound()
    {
        playing = false;
        cursor = 0;
        focus = -1;
        dwell = 0;
        int next;
        do { next = Random.Range(0,6); }
        while(pattern.Count>0 && pattern[pattern.Count-1]==next);
        pattern.Add(next);
        label.text = "WATCH  /  "+pattern.Count+"\nBest "+best;
        yield return new WaitForSeconds(.85f);
        foreach(int i in pattern)
        {
            Paint(i,gold);
            stars[i].transform.localScale = Vector3.one*.33f;
            yield return new WaitForSeconds(Mathf.Max(.32f,.8f-pattern.Count*.04f));
            Paint(i,idle);
            stars[i].transform.localScale = Vector3.one*.24f;
            yield return new WaitForSeconds(.24f);
        }
        label.text = "REPEAT\nLook or click";
        armed = true;
        playing = true;
    }

    void Update()
    {
        if (!playing) return;
        bool xr = XRSettings.isDeviceActive;
        Ray ray = xr ? new Ray(eye.transform.position,eye.transform.forward)
                     : eye.ScreenPointToRay(Input.mousePosition);
        int hit = -1;
        if (Physics.Raycast(ray,out RaycastHit info,6))
            for(int i=0;i<stars.Length;i++)
                if(info.transform == stars[i].transform) hit=i;
        if(hit!=focus)
        {
            if(focus>=0) Paint(focus,idle);
            focus=hit;
            dwell=0;
            armed=true;
        }
        if(hit<0 || !armed) return;
        dwell += Time.deltaTime;
        Paint(hit,Color.Lerp(idle,Color.cyan,xr ? dwell/.65f : .65f));
        var hand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        bool pressed = hand.TryGetFeatureValue(CommonUsages.triggerButton,out bool down) && down;
        if(xr ? (dwell>=.65f || pressed) : Input.GetMouseButtonDown(0))
        {
            armed=false;
            StartCoroutine(SelectStar(hit,hand));
        }
    }

    IEnumerator SelectStar(int hit,InputDevice hand)
    {
        playing=false;
        bool correct = pattern[cursor]==hit;
        Paint(hit,correct ? Color.green : Color.red);
        if(hand.isValid) hand.SendHapticImpulse(0,correct ? .22f : .8f,.12f);
        yield return new WaitForSeconds(.25f);
        Paint(hit,idle);
        if(!correct)
        {
            int expected = pattern[cursor];
            Paint(expected,gold);
            label.text = "MISS  /  "+(pattern.Count-1)+" cleared\nGold was next";
            yield return new WaitForSeconds(2);
            Paint(expected,idle);
            pattern.Clear();
        }
        else if(++cursor<pattern.Count)
        {
            label.text = cursor+" / "+pattern.Count;
            playing=true;
            yield break;
        }
        else
        {
            best = Mathf.Max(best,pattern.Count);
            PlayerPrefs.SetInt("LongestOrbit",best);
            PlayerPrefs.Save();
            label.text = "ORBIT COMPLETE";
            yield return new WaitForSeconds(.7f);
        }
        yield return NextRound();
    }
}
