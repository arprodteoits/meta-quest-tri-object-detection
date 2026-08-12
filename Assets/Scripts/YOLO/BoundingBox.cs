using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoundingBox : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private Image boxImage;

    [SerializeField]
    private TMP_Text labelText;


    [Header("Display")]
    [SerializeField]
    private bool showClass = true;

    [SerializeField]
    private bool showConfidence = true;

    [SerializeField]
    private bool showInferenceTime = false;

    [SerializeField]
    private bool showInferenceFPS = false;


    [Header("Box Settings")]
    [SerializeField]
    private bool flipY = false;


    private RectTransform rectTransform;


    private void Awake()
    {
        rectTransform =
            GetComponent<RectTransform>();


        if (boxImage == null)
        {
            boxImage =
                GetComponent<Image>();
        }
    }


    /// <summary>
    /// Mengatur tampilan Bounding Box
    /// berdasarkan hasil YOLO.
    /// </summary>
    public void SetDetection(
        DetectionResult detection,
        InferenceResult inference)
    {
        if (detection == null)
            return;


        UpdatePosition(
            detection.boundingBox
        );


        UpdateLabel(
            detection,
            inference
        );
    }


    // =========================================================
    // POSITION
    // =========================================================

    private void UpdatePosition(
        Rect normalizedRect)
    {
        /*
         * normalizedRect:
         *
         * x      = posisi kiri
         * y      = posisi bawah
         * width  = lebar
         * height = tinggi
         *
         * Semua berada pada range 0 - 1.
         */


        float x = normalizedRect.x;
        float y = normalizedRect.y;

        float width =
            normalizedRect.width;

        float height =
            normalizedRect.height;


        if (flipY)
        {
            y = 1f - y - height;
        }


        rectTransform.anchorMin =
            new Vector2(
                x,
                y
            );


        rectTransform.anchorMax =
            new Vector2(
                x + width,
                y + height
            );


        rectTransform.offsetMin =
            Vector2.zero;

        rectTransform.offsetMax =
            Vector2.zero;
    }


    // =========================================================
    // LABEL
    // =========================================================

    private void UpdateLabel(
        DetectionResult detection,
        InferenceResult inference)
    {
        if (labelText == null)
            return;


        string text = "";


        if (showClass)
        {
            text += detection.className;
        }


        if (showConfidence)
        {
            if (text.Length > 0)
                text += "\n";


            text +=
                $"Confidence: " +
                $"{detection.confidence * 100f:F1}%";
        }


        if (
            showInferenceTime &&
            inference != null
        )
        {
            if (text.Length > 0)
                text += "\n";


            text +=
                $"Inference: " +
                $"{inference.inferenceTimeMs:F1} ms";
        }


        if (
            showInferenceFPS &&
            inference != null
        )
        {
            if (text.Length > 0)
                text += "\n";


            text +=
                $"FPS: " +
                $"{inference.inferenceFPS:F1}";
        }


        labelText.text = text;
    }


    // =========================================================
    // VISUAL SETTINGS
    // =========================================================

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(
            visible
        );
    }
}