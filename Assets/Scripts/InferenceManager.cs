using System;
using System.Collections.Generic;
using UnityEngine;

public class InferenceManager : MonoBehaviour
{
    [Header("Model")]
    [Tooltip("Model YOLO yang akan digunakan.")]
    [SerializeField]
    private UnityEngine.Object modelAsset;

    [Header("Input")]
    [Tooltip("Sumber gambar yang akan diberikan ke model.")]
    [SerializeField]
    private Texture inputTexture;

    [SerializeField]
    private int inputWidth = 640;

    [SerializeField]
    private int inputHeight = 640;

    [Header("Detection Settings")]
    [Range(0f, 1f)]
    [SerializeField]
    private float confidenceThreshold = 0.5f;

    [Range(0f, 1f)]
    [SerializeField]
    private float iouThreshold = 0.45f;

    [SerializeField]
    private int maxDetections = 20;

    [Header("Execution")]
    [SerializeField]
    private bool runOnStart = true;

    [SerializeField]
    private bool runContinuously = true;

    [Header("Debug")]
    [SerializeField]
    private bool showDebugLog = true;


    // Event yang akan dikirim ke DetectionManager
    public event Action<List<DetectionResult>> OnDetectionsReady;


    private bool isInitialized = false;


    private void Start()
    {
        if (runOnStart)
        {
            Initialize();
        }
    }


    private void Update()
    {
        if (!isInitialized)
            return;

        if (runContinuously)
        {
            RunInference();
        }
    }


    /// <summary>
    /// Menyiapkan sistem inference.
    /// </summary>
    public void Initialize()
    {
        if (showDebugLog)
        {
            Debug.Log("[InferenceManager] Initializing...");
        }


        if (modelAsset == null)
        {
            Debug.LogWarning(
                "[InferenceManager] Model Asset belum diisi."
            );

            return;
        }


        if (inputTexture == null)
        {
            Debug.LogWarning(
                "[InferenceManager] Input Texture belum diisi."
            );

            return;
        }


        if (showDebugLog)
        {
            Debug.Log(
                "[InferenceManager] Model berhasil ditemukan."
            );

            Debug.Log(
                $"[InferenceManager] Input Size: {inputWidth}x{inputHeight}"
            );

            Debug.Log(
                $"[InferenceManager] Confidence: {confidenceThreshold}"
            );

            Debug.Log(
                $"[InferenceManager] IoU: {iouThreshold}"
            );
        }


        // =========================================================
        // SENTIS INITIALIZATION AKAN DITEMPATKAN DI SINI
        // =========================================================
        //
        // 1. Load model
        // 2. Create Worker
        // 3. Prepare input tensor
        // 4. Prepare output
        //
        // Untuk sementara belum diimplementasikan agar kita
        // bisa menyesuaikan dengan versi Sentis yang digunakan.
        // =========================================================


        isInitialized = true;
    }


    /// <summary>
    /// Menjalankan satu kali proses inference.
    /// </summary>
    public void RunInference()
    {
        if (!isInitialized)
            return;


        if (inputTexture == null)
            return;


        // =========================================================
        // SENTIS INFERENCE AKAN DITEMPATKAN DI SINI
        // =========================================================
        //
        // inputTexture
        //      ↓
        // Preprocessing
        //      ↓
        // Tensor
        //      ↓
        // YOLO Model
        //      ↓
        // Raw Output
        //      ↓
        // Decode YOLO
        //      ↓
        // NMS
        //      ↓
        // DetectionResult
        //
        // =========================================================


        // Contoh sementara:
        List<DetectionResult> results =
            new List<DetectionResult>();


        // Kirim hasil ke DetectionManager
        OnDetectionsReady?.Invoke(results);
    }


    /// <summary>
    /// Mengubah input texture secara runtime.
    /// Berguna jika nantinya input berasal dari kamera Quest 3.
    /// </summary>
    public void SetInputTexture(Texture texture)
    {
        inputTexture = texture;
    }


    /// <summary>
    /// Mengganti model secara runtime.
    /// </summary>
    public void SetModel(UnityEngine.Object model)
    {
        modelAsset = model;
    }


    public float GetConfidenceThreshold()
    {
        return confidenceThreshold;
    }


    public float GetIoUThreshold()
    {
        return iouThreshold;
    }


    public int GetMaxDetections()
    {
        return maxDetections;
    }


    private void OnDestroy()
    {
        // =========================================================
        // SENTIS WORKER DISPOSE AKAN DITEMPATKAN DI SINI
        // =========================================================

        if (showDebugLog)
        {
            Debug.Log("[InferenceManager] Destroyed.");
        }
    }
}


// =============================================================
// DATA HASIL DETEKSI
// =============================================================

[Serializable]
public class DetectionResult
{
    public string className;

    public int classId;

    [Range(0f, 1f)]
    public float confidence;

    // Bounding box dalam normalized coordinate 0 - 1
    public Rect boundingBox;


    public DetectionResult(
        int classId,
        string className,
        float confidence,
        Rect boundingBox)
    {
        this.classId = classId;
        this.className = className;
        this.confidence = confidence;
        this.boundingBox = boundingBox;
    }
}