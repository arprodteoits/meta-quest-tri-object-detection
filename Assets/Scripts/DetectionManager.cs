using System.Collections.Generic;
using UnityEngine;

public class DetectionManager : MonoBehaviour
{
    [Header("Inference")]
    [Tooltip("Inference Manager yang menyediakan hasil deteksi.")]
    [SerializeField]
    private InferenceManager inferenceManager;


    [Header("Detection Filter")]
    [Range(0f, 1f)]
    [SerializeField]
    private float minimumConfidence = 0.5f;


    [SerializeField]
    private int maximumDetections = 20;


    [Header("Detection Output")]
    [Tooltip("Prefab visualisasi detection.")]
    [SerializeField]
    private GameObject detectionPrefab;


    [Tooltip("Parent untuk object hasil detection.")]
    [SerializeField]
    private Transform detectionParent;


    [Header("Display")]
    [SerializeField]
    private bool showBoundingBox = true;


    [SerializeField]
    private bool showLabel = true;


    [SerializeField]
    private bool showConfidence = true;


    [Header("Debug")]
    [SerializeField]
    private bool showDebugLog = true;


    private readonly List<DetectionResult> currentDetections =
        new List<DetectionResult>();


    private readonly List<GameObject> detectionObjects =
        new List<GameObject>();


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
                "[DetectionManager] InferenceManager tidak ditemukan."
            );

            return;
        }


        inferenceManager.OnDetectionsReady +=
            HandleDetections;


        if (showDebugLog)
        {
            Debug.Log(
                "[DetectionManager] Connected to InferenceManager."
            );
        }
    }


    private void OnDestroy()
    {
        if (inferenceManager != null)
        {
            inferenceManager.OnDetectionsReady -=
                HandleDetections;
        }
    }


    /// <summary>
    /// Menerima hasil detection dari InferenceManager.
    /// </summary>
    private void HandleDetections(
        List<DetectionResult> detections)
    {
        currentDetections.Clear();


        if (detections == null)
            return;


        foreach (DetectionResult detection in detections)
        {
            if (detection == null)
                continue;


            // Confidence filter
            if (detection.confidence <
                minimumConfidence)
            {
                continue;
            }


            // Maximum detection filter
            if (currentDetections.Count >=
                maximumDetections)
            {
                break;
            }


            currentDetections.Add(detection);
        }


        if (showDebugLog)
        {
            Debug.Log(
                $"[DetectionManager] " +
                $"Detections: {currentDetections.Count}"
            );
        }


        UpdateDetectionVisualization();
    }


    /// <summary>
    /// Memperbarui visualisasi detection.
    /// </summary>
    private void UpdateDetectionVisualization()
    {
        ClearDetectionObjects();


        if (!showBoundingBox)
            return;


        foreach (DetectionResult detection
                 in currentDetections)
        {
            CreateDetectionObject(detection);
        }
    }


    /// <summary>
    /// Membuat object visual untuk satu detection.
    /// </summary>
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


        detectionObjects.Add(detectionObject);


        // =====================================================
        // NANTINYA KITA BISA MENGIRIM DATA KE COMPONENT
        // BoundingBox.cs
        //
        // misalnya:
        //
        // boundingBox.SetDetection(detection);
        //
        // =====================================================


        if (showDebugLog)
        {
            Debug.Log(
                $"[DetectionManager] " +
                $"Detected: {detection.className} " +
                $"({detection.confidence:F2})"
            );
        }
    }


    /// <summary>
    /// Menghapus semua object detection sebelumnya.
    /// </summary>
    public void ClearDetectionObjects()
    {
        foreach (GameObject obj
                 in detectionObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }


        detectionObjects.Clear();
    }


    /// <summary>
    /// Mendapatkan detection yang sedang aktif.
    /// </summary>
    public List<DetectionResult> GetCurrentDetections()
    {
        return currentDetections;
    }


    /// <summary>
    /// Mengecek apakah object tertentu sedang terdeteksi.
    /// </summary>
    public bool IsObjectDetected(
        string objectName)
    {
        foreach (DetectionResult detection
                 in currentDetections)
        {
            if (detection.className ==
                objectName)
            {
                return true;
            }
        }


        return false;
    }
}