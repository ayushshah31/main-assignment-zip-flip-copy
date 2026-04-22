using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MinimapToggle : MonoBehaviour, IPointerClickHandler
{
    [Header("Expansion")]
    [Range(0.2f, 1f)] public float expandedScreenFraction = 0.7f;
    public float animationDuration = 0.25f;
    public Color blockerColor = new Color(0f, 0f, 0f, 0.4f);

    private RectTransform rt;
    private Canvas canvas;

    private Vector2 collapsedAnchorMin;
    private Vector2 collapsedAnchorMax;
    private Vector2 collapsedPivot;
    private Vector2 collapsedAnchoredPos;
    private Vector2 collapsedSize;
    private int collapsedSiblingIndex;

    private GameObject blockerGO;
    private bool isExpanded;
    private Coroutine animCoroutine;

    void Start()
    {
        rt = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();

        collapsedAnchorMin = rt.anchorMin;
        collapsedAnchorMax = rt.anchorMax;
        collapsedPivot = rt.pivot;
        collapsedAnchoredPos = rt.anchoredPosition;
        collapsedSize = rt.sizeDelta;
        collapsedSiblingIndex = rt.GetSiblingIndex();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isExpanded || canvas == null) return;
        Expand();
    }

    void Expand()
    {
        isExpanded = true;
        CreateBlocker();
        rt.SetAsLastSibling();

        RectTransform canvasRT = (RectTransform)canvas.transform;
        float size = Mathf.Min(canvasRT.rect.width, canvasRT.rect.height) * expandedScreenFraction;

        StartAnim(
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(size, size),
            null);
    }

    void Collapse()
    {
        isExpanded = false;
        if (blockerGO != null) Destroy(blockerGO);

        int restoredIndex = collapsedSiblingIndex;
        StartAnim(
            collapsedAnchorMin,
            collapsedAnchorMax,
            collapsedPivot,
            collapsedAnchoredPos,
            collapsedSize,
            () =>
            {
                if (restoredIndex < rt.parent.childCount)
                    rt.SetSiblingIndex(restoredIndex);
            });
    }

    void StartAnim(Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, System.Action onComplete)
    {
        if (animCoroutine != null) StopCoroutine(animCoroutine);
        animCoroutine = StartCoroutine(Animate(anchorMin, anchorMax, pivot, anchoredPos, size, onComplete));
    }

    IEnumerator Animate(Vector2 targetAnchorMin, Vector2 targetAnchorMax, Vector2 targetPivot, Vector2 targetAnchoredPos, Vector2 targetSize, System.Action onComplete)
    {
        Vector2 startAnchorMin = rt.anchorMin;
        Vector2 startAnchorMax = rt.anchorMax;
        Vector2 startPivot = rt.pivot;
        Vector2 startAnchoredPos = rt.anchoredPosition;
        Vector2 startSize = rt.sizeDelta;

        float t = 0f;
        while (t < animationDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / animationDuration));
            rt.anchorMin = Vector2.Lerp(startAnchorMin, targetAnchorMin, k);
            rt.anchorMax = Vector2.Lerp(startAnchorMax, targetAnchorMax, k);
            rt.pivot = Vector2.Lerp(startPivot, targetPivot, k);
            rt.anchoredPosition = Vector2.Lerp(startAnchoredPos, targetAnchoredPos, k);
            rt.sizeDelta = Vector2.Lerp(startSize, targetSize, k);
            yield return null;
        }

        rt.anchorMin = targetAnchorMin;
        rt.anchorMax = targetAnchorMax;
        rt.pivot = targetPivot;
        rt.anchoredPosition = targetAnchoredPos;
        rt.sizeDelta = targetSize;
        onComplete?.Invoke();
    }

    void CreateBlocker()
    {
        blockerGO = new GameObject("MinimapBlocker");
        blockerGO.transform.SetParent(canvas.transform, false);

        RectTransform blockerRT = blockerGO.AddComponent<RectTransform>();
        blockerRT.anchorMin = Vector2.zero;
        blockerRT.anchorMax = Vector2.one;
        blockerRT.offsetMin = Vector2.zero;
        blockerRT.offsetMax = Vector2.zero;

        Image img = blockerGO.AddComponent<Image>();
        img.color = blockerColor;
        img.raycastTarget = true;

        Button btn = blockerGO.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(Collapse);
    }

    void OnDisable()
    {
        if (blockerGO != null) Destroy(blockerGO);
        isExpanded = false;
        if (animCoroutine != null)
        {
            StopCoroutine(animCoroutine);
            animCoroutine = null;
        }

        if (rt != null)
        {
            rt.anchorMin = collapsedAnchorMin;
            rt.anchorMax = collapsedAnchorMax;
            rt.pivot = collapsedPivot;
            rt.anchoredPosition = collapsedAnchoredPos;
            rt.sizeDelta = collapsedSize;
        }
    }
}
