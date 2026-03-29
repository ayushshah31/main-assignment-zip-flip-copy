using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class MinimapSetup
{
    [MenuItem("Tools/Setup Minimap")]
    public static void SetupMinimap()
    {
        // 1. Create RenderTexture asset
        string rtPath = "Assets/MinimapRT.renderTexture";
        RenderTexture rt = new RenderTexture(512, 512, 16);
        rt.name = "MinimapRT";
        AssetDatabase.CreateAsset(rt, rtPath);
        AssetDatabase.SaveAssets();
        Debug.Log("Minimap: Created RenderTexture at " + rtPath);

        // 2. Create MinimapCamera GameObject
        GameObject camObj = new GameObject("MinimapCamera");
        Camera minimapCam = camObj.AddComponent<Camera>();
        minimapCam.orthographic = true;
        minimapCam.orthographicSize = 30f; // will be recalculated at runtime
        minimapCam.targetTexture = rt;
        minimapCam.clearFlags = CameraClearFlags.SolidColor;
        minimapCam.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);
        minimapCam.depth = -2;

        // Remove AudioListener if added
        AudioListener listener = camObj.GetComponent<AudioListener>();
        if (listener != null)
            Object.DestroyImmediate(listener);

        // Ensure URP treats this as a Base camera (not Overlay)
        var urpData = camObj.GetComponent<UniversalAdditionalCameraData>();
        if (urpData == null)
            urpData = camObj.AddComponent<UniversalAdditionalCameraData>();
        urpData.renderType = CameraRenderType.Base;

        // Add the MinimapCamera script
        MinimapCamera minimapScript = camObj.AddComponent<MinimapCamera>();
        minimapScript.minimapCam = minimapCam;

        Debug.Log("Minimap: Created MinimapCamera GameObject");

        // 3. Find the Canvas in the scene
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Minimap: No Canvas found in scene! Open a level scene first.");
            Object.DestroyImmediate(camObj);
            return;
        }

        // 4. Create minimap container with border
        GameObject container = new GameObject("MinimapContainer");
        container.transform.SetParent(canvas.transform, false);
        RectTransform containerRect = container.AddComponent<RectTransform>();

        // Anchor to bottom-right
        containerRect.anchorMin = new Vector2(1, 0);
        containerRect.anchorMax = new Vector2(1, 0);
        containerRect.pivot = new Vector2(1, 0);
        containerRect.anchoredPosition = new Vector2(-15, 15);
        containerRect.sizeDelta = new Vector2(300, 300);

        // Add border background (dark outline)
        Image borderImg = container.AddComponent<Image>();
        borderImg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);

        // 5. Create RawImage for the minimap render
        GameObject rawImgObj = new GameObject("MinimapImage");
        rawImgObj.transform.SetParent(container.transform, false);
        RectTransform rawRect = rawImgObj.AddComponent<RectTransform>();

        // Fill parent with 5px padding (acts as border)
        rawRect.anchorMin = Vector2.zero;
        rawRect.anchorMax = Vector2.one;
        rawRect.offsetMin = new Vector2(5, 5);
        rawRect.offsetMax = new Vector2(-5, -5);

        RawImage rawImage = rawImgObj.AddComponent<RawImage>();
        rawImage.texture = rt;

        Debug.Log("Minimap: Created UI elements on Canvas");

        // Mark scene dirty so changes can be saved
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );

        Debug.Log("Minimap setup complete! Run the scene to see it in action.");
        Selection.activeGameObject = camObj;
    }
}
