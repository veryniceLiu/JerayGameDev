using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 为 PathKeyFrameScene 搭建可直接录制关键帧的测试装置：
//   Assets/PathKeyFrameScene/pg01_demo.anim        动画片段(位移+缩放)
//   Assets/PathKeyFrameScene/PathKeyFrameRecorder.controller  AnimatorController(状态pg01上挂AnimationRecorder)
//   Assets/StreamingAssets/PathKeyFrame/             录制输出目录
//   场景中 GameObject "PathKeyFrameRecorder"          Animator + PathRecorder
[InitializeOnLoad]
public static class PathKeyFrameTestSceneCreator
{
    private const string COMMAND_FILE = "E:/UnityDev/UnityGameDev/Temp/PathKeyFrameSceneCommand.txt";
    private const string RESULT_FILE = "E:/UnityDev/UnityGameDev/Temp/PathKeyFrameSceneResult.txt";
    private const string ASSET_DIR = "Assets/PathKeyFrameScene";
    private const string SCENE_PATH = "Assets/PathKeyFrameScene.unity";
    private const string CLIP_PATH = ASSET_DIR + "/pg01_demo.anim";
    private const string CONTROLLER_PATH = ASSET_DIR + "/PathKeyFrameRecorder.controller";
    private const string RECORD_DIR_ABS = "E:/UnityDev/UnityGameDev/Assets/StreamingAssets/PathKeyFrame";
    private const string RECORDER_NAME = "PathKeyFrameRecorder";

    static PathKeyFrameTestSceneCreator()
    {
        EditorApplication.update += tryExecute;
    }

    private static void tryExecute()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying || !File.Exists(COMMAND_FILE))
        {
            return;
        }
        string cmd = File.ReadAllText(COMMAND_FILE).Trim();
        File.Delete(COMMAND_FILE);
        if (!string.Equals(cmd, "CREATE", StringComparison.OrdinalIgnoreCase))
        {
            writeResult("FAIL: unknown command:" + cmd);
            return;
        }
        try
        {
            create();
            writeResult("OK");
        }
        catch (Exception e)
        {
            writeResult("FAIL:" + e);
            Debug.LogError("[PathKeyFrameTestSceneCreator] " + e);
        }
    }

    [MenuItem("Tools/PathKeyFrame/创建录制测试场景")]
    public static void create()
    {
        ensureFolder("Assets", "PathKeyFrameScene");
        if (!Directory.Exists(RECORD_DIR_ABS))
        {
            Directory.CreateDirectory(RECORD_DIR_ABS);
        }

        AnimationClip clip = createClip();
        AnimatorController controller = createController(clip);
        setupScene(controller);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PathKeyFrameTestSceneCreator] 完成: " + CLIP_PATH + ", " + CONTROLLER_PATH + ", " + SCENE_PATH);
    }

    private static void ensureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static AnimationClip createClip()
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(CLIP_PATH);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, CLIP_PATH);
        }
        clip.name = "pg01_demo";
        clip.frameRate = 60;
        clip.wrapMode = WrapMode.Loop;
        clip.ClearCurves();

        // 位移: 0s原点 -> 0.5s移到(2,1,0) -> 1s回到原点
        clip.SetCurve("", typeof(Transform), "m_LocalPosition.x", curve(0f, 0f, 0.5f, 2f, 1f, 0f));
        clip.SetCurve("", typeof(Transform), "m_LocalPosition.y", curve(0f, 0f, 0.5f, 1f, 1f, 0f));
        clip.SetCurve("", typeof(Transform), "m_LocalPosition.z", curve(0f, 0f, 0.5f, 0f, 1f, 0f));
        // 缩放: 1 -> 1.5 -> 1
        clip.SetCurve("", typeof(Transform), "m_LocalScale.x", curve(0f, 1f, 0.5f, 1.5f, 1f, 1f));
        clip.SetCurve("", typeof(Transform), "m_LocalScale.y", curve(0f, 1f, 0.5f, 1.5f, 1f, 1f));
        clip.SetCurve("", typeof(Transform), "m_LocalScale.z", curve(0f, 1f, 0.5f, 1.5f, 1f, 1f));

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimationCurve curve(float t0, float v0, float t1, float v1, float t2, float v2)
    {
        return new AnimationCurve(
            new Keyframe(t0, v0),
            new Keyframe(t1, v1),
            new Keyframe(t2, v2));
    }

    private static AnimatorController createController(AnimationClip clip)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(CONTROLLER_PATH);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_PATH);
        }
        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
        AnimatorState state = stateMachine.states.Length > 0 ? stateMachine.states[0].state : stateMachine.AddState("pg01");
        state.name = "pg01";
        state.motion = clip;
        state.speed = 1f;

        // 在状态上挂 AnimationRecorder(StateMachineBehaviour)
        bool hasBehaviour = false;
        foreach (var b in state.behaviours)
        {
            if (b is AnimationRecorder)
            {
                hasBehaviour = true;
                break;
            }
        }
        if (!hasBehaviour)
        {
            state.AddStateMachineBehaviour<AnimationRecorder>();
        }
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void setupScene(AnimatorController controller)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != SCENE_PATH)
        {
            scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
        }

        GameObject recorder = GameObject.Find(RECORDER_NAME);
        if (recorder == null)
        {
            recorder = new GameObject(RECORDER_NAME);
            Undo.RegisterCreatedObjectUndo(recorder, "Create PathKeyFrameRecorder");
        }

        Animator animator = recorder.GetComponent<Animator>();
        if (animator == null)
        {
            animator = Undo.AddComponent<Animator>(recorder);
        }
        animator.runtimeAnimatorController = controller;

        PathRecorder pathRecorder = recorder.GetComponent<PathRecorder>();
        if (pathRecorder == null)
        {
            pathRecorder = Undo.AddComponent<PathRecorder>(recorder);
        }
        pathRecorder.mAnimatorObject = recorder;
        pathRecorder.mRecorderTarget = recorder;   // 动画直接驱动该节点,录制它自身的轨迹
        pathRecorder.mFilePath = RECORD_DIR_ABS + "/";
        pathRecorder.mFileName = "pg01";
        pathRecorder.mRecordTranslate = true;
        pathRecorder.mRecordRotate = false;
        pathRecorder.mRecordScale = true;
        pathRecorder.mRecordAlpha = false;         // 该节点无Graphic/Renderer,不录透明度
        pathRecorder.mStartRecorder = false;
        EditorUtility.SetDirty(pathRecorder);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, SCENE_PATH);
    }

    private static void writeResult(string content)
    {
        File.WriteAllText(RESULT_FILE, content);
    }
}
