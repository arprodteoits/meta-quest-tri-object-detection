using System.Collections.Generic;
using UnityEngine;

public class DetectionManager : MonoBehaviour
{
    [Header("Inference")]
    [Tooltip("Inference Manager yang menghasilkan detection.")]
    [SerializeField]
    private InferenceManager inferenceManager;


    [Header("Detection Filter")]
    [Range(0f, 1f)]
    [SerializeField]
    private float minimumConfidence = 0.5f;

    [SerializeField]
    private int maximumDetections = 20;


    [Header("Visualization")]
    [Tooltip("Prefab untuk visualisasi bounding box.")]
    [SerializeField]
    private GameObject detectionPrefab;

    [Tooltip("Parent untuk semua bounding box.")]
    [SerializeField]
    private Transform detectionParent;


    [Header("Display")]
    [SerializeField]
    private bool showBoundingBox = true;

    [SerializeField]
    private bool showClass = true;

    [SerializeField]
    private bool showConfidence = true;

    [SerializeField]
    private bool showInferenceTime = false;

    [SerializeField]
    private bool showInferenceFPS = false;


    [Header("Debug")]
    [SerializeField]
    private bool showDebugLog = true;


    // =========================================================
    // INTERNAL DATA
    // =========================================================

    private readonly List<DetectionResult>
        currentDetections =
        new List<DetectionResult>();


    private readonly List<GameObject>
        detectionObjects =
        new List<GameObject>();


    private InferenceResult latestInferenceResult;


    // =========================================================
    // UNITY
    // =========================================================

    private void Start()
    {
        if (inferenceManager == null)
        {
            inferenceManager =
                GetComponent<InferenceManager>();
        }


        if (inferenceManager == null)
        {
            Debug.LogError(
                "[DetectionManager] " +
                "InferenceManager tidak ditemukan."
            );

            return;
        }


        inferenceManager.OnInferenceCompleted +=
            HandleInferenceResult;


        if (showDebugLog)
        {
            Debug.Log(
                "[DetectionManager] " +
                "Connected to InferenceManager."
            );
        }
    }


    private void OnDestroy()
    {
        if (inferenceManager != null)
        {
            inferenceManager.OnInferenceCompleted -=
                HandleInferenceResult;
        }
    }


    // =========================================================
    // INFERENCE RESULT
    // =========================================================

    private void HandleInferenceResult(
        InferenceResult result)
    {
        if (result == null)
            return;


        latestInferenceResult = result;


        currentDetections.Clear();


        if (result.detections == null)
            return;


        foreach (
            DetectionResult detection
            in result.detections
        )
        {
            if (detection == null)
                continue;


            if (
                detection.confidence <
                minimumConfidence
            )
            {
                continue;
            }


            if (
                currentDetections.Count >=
                maximumDetections
            )
            {
                break;
            }


            currentDetections.Add(
                detection
            );
        }


        if (showDebugLog)
        {
            Debug.Log(
                $"[DetectionManager] " +
                $"Objects: " +
                $"{currentDetections.Count} | " +
                $"Inference: " +
                $"{result.inferenceTimeMs:F2} ms | " +
                $"FPS: " +
                $"{result.inferenceFPS:F1}"
            );
        }


        UpdateVisualization();
    }


    // =========================================================
    // VISUALIZATION
    // =========================================================

    private void UpdateVisualization()
    {
        ClearDetectionObjects();


        if (!showBoundingBox)
            return;


        foreach (
            DetectionResult detection
            in currentDetections
        )
        {
            CreateDetectionObject(
                detection
            );
        }
    }


    private void CreateDetectionObject(
        DetectionResult detection)
    {
        if (detectionPrefab == null)
        {
            if (showDebugLog)
            {
                Debug.LogWarning(
                    "[DetectionManager] " +
                    "Detection Prefab belum diisi."
                );
            }

            return;
        }


        if (detectionParent == null)
        {
            if (showDebugLog)
            {
                Debug.LogWarning(
                    "[DetectionManager] " +
                    "Detection Parent belum diisi."
                );
            }

            return;
        }


        GameObject detectionObject =
            Instantiate(
                detectionPrefab,
                detectionParent
            );


        detectionObjects.Add(
            detectionObject
        );

        BoundingBox boundingBox = detectionObject.GetComponent<BoundingBox>();


        if (boundingBox != null)
            {
                boundingBox.SetDetection(
                    detection,
                    latestInferenceResult
                );
            }


        // BoundingBox.cs akan dipanggil
        // pada tahap berikutnya.


        if (showDebugLog)
        {
            Debug.Log(
                $"[DetectionManager] " +
                $"Detected: " +
                $"{detection.className} " +
                $"({detection.confidence * 100f:F1}%)"
            );
        }
    }


    // =========================================================
    // CLEAR
    // =========================================================

    public void ClearDetectionObjects()
    {
        foreach (
            GameObject detectionObject
            in detectionObjects
        )
        {
            if (detectionObject != null)
            {
                Destroy(detectionObject);
            }
        }


        detectionObjects.Clear();
    }


    // =========================================================
    // PUBLIC ACCESS
    // =========================================================

    public List<DetectionResult>
        GetCurrentDetections()
    {
        return currentDetections;
    }


    public InferenceResult
        GetLatestInferenceResult()
    {
        return latestInferenceResult;
    }


    public int GetDetectionCount()
    {
        return currentDetections.Count;
    }


    public bool IsObjectDetected(
        string objectName)
    {
        foreach (
            DetectionResult detection
            in currentDetections
        )
        {
            if (
                detection.className ==
                objectName
            )
            {
                return true;
            }
        }


        return false;
    }
}