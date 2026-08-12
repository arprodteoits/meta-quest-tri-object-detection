using System;
using System.Collections.Generic;
using UnityEngine;

public class InferenceManager : MonoBehaviour
{
    [Header("Model")]
    [Tooltip("Model YOLO/ONNX yang digunakan.")]
    [SerializeField]
    private UnityEngine.Object modelAsset;

    [Header("Input")]
    [Tooltip("Texture yang akan diproses oleh model.")]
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

    [Header("Performance")]
    [Tooltip("Jumlah frame yang digunakan untuk menghitung rata-rata.")]
    [SerializeField]
    private int performanceSampleCount = 30;

    [Header("Debug")]
    [SerializeField]
    private bool showDebugLog = true;


    // =========================================================
    // EVENTS
    // =========================================================

    public event Action<InferenceResult> OnInferenceCompleted;


    // =========================================================
    // INTERNAL DATA
    // =========================================================

    private bool isInitialized;

    private float inferenceTimeMs;

    private float inferenceFPS;

    private readonly Queue<float> inferenceTimeSamples =
        new Queue<float>();


    // =========================================================
    // UNITY
    // =========================================================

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


    // =========================================================
    // INITIALIZATION
    // =========================================================

    public void Initialize()
    {
        if (showDebugLog)
        {
            Debug.Log(
                "[InferenceManager] Initializing..."
            );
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


        isInitialized = true;


        if (showDebugLog)
        {
            Debug.Log(
                "[InferenceManager] Initialization complete."
            );

            Debug.Log(
                $"[InferenceManager] Input: " +
                $"{inputWidth} x {inputHeight}"
            );

            Debug.Log(
                $"[InferenceManager] Confidence: " +
                $"{confidenceThreshold}"
            );

            Debug.Log(
                $"[InferenceManager] IoU: " +
                $"{iouThreshold}"
            );
        }


        // =====================================================
        // SENTIS / INFERENCE ENGINE
        // AKAN DIBUAT DI TAHAP BERIKUTNYA
        // =====================================================
    }


    // =========================================================
    // INFERENCE
    // =========================================================

    public void RunInference()
    {
        if (!isInitialized)
            return;

        if (inputTexture == null)
            return;


        // =====================================================
        // TEMPORARY TEST
        // =====================================================
        //
        // Nantinya bagian ini menjadi:
        //
        // Texture
        //     ↓
        // Preprocessing
        //     ↓
        // Tensor
        //     ↓
        // Worker
        //     ↓
        // YOLO
        //     ↓
        // Raw Output
        //     ↓
        // Decoder
        //     ↓
        // NMS
        //     ↓
        // DetectionResult
        //
        // =====================================================


        float startTime = Time.realtimeSinceStartup;


        // Temporary empty result
        List<DetectionResult> detections =
            new List<DetectionResult>();


        // Temporary simulation of inference
        float elapsedTime =
            (Time.realtimeSinceStartup - startTime)
            * 1000f;


        UpdatePerformance(elapsedTime);


        InferenceResult result =
            new InferenceResult(
                detections,
                inferenceTimeMs,
                inferenceFPS
            );


        OnInferenceCompleted?.Invoke(result);
    }


    // =========================================================
    // PERFORMANCE
    // =========================================================

    private void UpdatePerformance(
        float currentInferenceTime)
    {
        inferenceTimeSamples.Enqueue(
            currentInferenceTime
        );


        while (
            inferenceTimeSamples.Count >
            performanceSampleCount
        )
        {
            inferenceTimeSamples.Dequeue();
        }


        float total = 0f;


        foreach (
            float sample
            in inferenceTimeSamples
        )
        {
            total += sample;
        }


        if (inferenceTimeSamples.Count > 0)
        {
            inferenceTimeMs =
                total /
                inferenceTimeSamples.Count;
        }


        if (inferenceTimeMs > 0f)
        {
            inferenceFPS =
                1000f / inferenceTimeMs;
        }
        else
        {
            inferenceFPS = 0f;
        }
    }


    // =========================================================
    // INPUT
    // =========================================================

    public void SetInputTexture(
        Texture texture)
    {
        inputTexture = texture;
    }


    // =========================================================
    // MODEL
    // =========================================================

    public void SetModel(
        UnityEngine.Object model)
    {
        modelAsset = model;
    }


    // =========================================================
    // GETTERS
    // =========================================================

    public float GetInferenceTime()
    {
        return inferenceTimeMs;
    }


    public float GetInferenceFPS()
    {
        return inferenceFPS;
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


    // =========================================================
    // CLEANUP
    // =========================================================

    private void OnDestroy()
    {
        // Worker / model disposal
        // akan ditambahkan ketika Sentis
        // sudah diintegrasikan.
    }
}


// =============================================================
// DETECTION RESULT
// =============================================================

[Serializable]
public class DetectionResult
{
    public int classId;

    public string className;

    [Range(0f, 1f)]
    public float confidence;

    // Normalized coordinates: 0 - 1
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


// =============================================================
// INFERENCE RESULT
// =============================================================

[Serializable]
public class InferenceResult
{
    public List<DetectionResult> detections;

    public float inferenceTimeMs;

    public float inferenceFPS;


    public InferenceResult(
        List<DetectionResult> detections,
        float inferenceTimeMs,
        float inferenceFPS)
    {
        this.detections = detections;
        this.inferenceTimeMs = inferenceTimeMs;
        this.inferenceFPS = inferenceFPS;
    }
}