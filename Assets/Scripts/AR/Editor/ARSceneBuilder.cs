#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARFoundation;

namespace SwarmLab.EditorTools
{
    /// <summary>
    /// Finishes the AR scene after you create the AR rig from Unity's menu.
    ///
    /// First (reliable, Unity sets up camera tracking for you):
    ///   GameObject > XR > AR Session
    ///   GameObject > XR > XR Origin (AR)
    /// Then run:  SwarmLab > Finish AR Scene
    ///
    /// This adds the plane + raycast managers, our tap-to-place swarm controller, and
    /// the touch dashboard, and removes any stray non-AR camera. It does NOT build the
    /// XR rig itself, because the menu items configure the camera pose driver correctly.
    /// </summary>
    public static class ARSceneBuilder
    {
        [MenuItem("SwarmLab/Finish AR Scene")]
        public static void FinishScene()
        {
            var origin = Object.FindFirstObjectByType<XROrigin>();
            if (origin == null)
            {
                EditorUtility.DisplayDialog("SwarmLab AR",
                    "No XR Origin found.\n\nCreate the AR rig first:\n" +
                    "  GameObject > XR > AR Session\n" +
                    "  GameObject > XR > XR Origin (AR)\n\n" +
                    "Then run SwarmLab > Finish AR Scene again.", "OK");
                return;
            }

            if (Object.FindFirstObjectByType<ARSession>() == null)
            {
                var s = new GameObject("AR Session");
                s.AddComponent<ARSession>();
                s.AddComponent<ARInputManager>();
            }

            var og = origin.gameObject;
            if (og.GetComponent<ARPlaneManager>() == null) og.AddComponent<ARPlaneManager>();
            if (og.GetComponent<ARRaycastManager>() == null) og.AddComponent<ARRaycastManager>();

            // Remove any default (non-AR) camera so AR has the only camera.
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                bool isAr = cam.GetComponent<ARCameraManager>() != null
                            || cam.GetComponentInParent<XROrigin>() != null;
                if (!isAr) Object.DestroyImmediate(cam.gameObject);
            }

            if (Object.FindFirstObjectByType<ARSwarmController>() == null)
            {
                var root = new GameObject("AR_Root");
                root.AddComponent<ARSwarmController>();
            }

            if (Object.FindFirstObjectByType<LabUI>() == null)
            {
                var sys = new GameObject("Lab_Systems");
                sys.AddComponent<DataLogger>();
                sys.AddComponent<LabUI>();
            }

            Debug.Log("SwarmLab AR scene finished. Next: switch platform to Android, enable ARCore in " +
                      "Project Settings > XR Plug-in Management > Android, then Build & Run to your phone. " +
                      "In the app: point at the floor and tap to place the swarm.");
        }
    }
}
#endif
