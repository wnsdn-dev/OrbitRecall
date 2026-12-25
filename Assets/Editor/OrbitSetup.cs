#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SpatialTracking;
using System.Linq;

public static class OrbitSetup
{
    [MenuItem("Orbit Recall/Create tracked scene")]
    static void Create()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Orbit.unity");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        var rig = new GameObject("Tracking Origin");
        var cam = Camera.main;
        cam.transform.SetParent(rig.transform,false);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;
        cam.nearClipPlane = .05f;
        var pose = cam.gameObject.AddComponent<TrackedPoseDriver>();
        pose.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRDevice,TrackedPoseDriver.TrackedPose.Center);
        pose.UseRelativeTransform = false;
        cam.gameObject.AddComponent<PicoSight>();
        new GameObject("Orbit Recall").AddComponent<OrbitRecall>();
        if (!EditorSceneManager.SaveScene(scene,path)) return;
        var scenes = EditorBuildSettings.scenes.ToList();
        scenes.Insert(0,new EditorBuildSettingsScene(path,true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("Created "+path+". Enable the PICO loader before building for Android.");
    }

    [MenuItem("Orbit Recall/Configure Android ARM64")]
    static void Android()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"dev.wnsdn.orbitrecall");
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android);
    }
}
#endif
