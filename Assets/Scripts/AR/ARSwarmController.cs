using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SwarmLab
{
    /// <summary>
    /// The AR brain. Tap a detected surface to drop the swarm lab into your real room,
    /// anchored to the floor. The simulation itself runs unchanged at its native 25 m
    /// scale; this only sets <see cref="VizPrimitives.Presentation"/> so the whole thing
    /// is rendered at ~1.5 m where you tapped. Walk around / into the volume and the
    /// robots stay put. Tap again to move it. Experiment / fault buttons come from LabUI.
    /// </summary>
    public class ARSwarmController : MonoBehaviour
    {
        [Tooltip("How big the native 25 m arena appears in your room (metres per native unit).")]
        public float arScale = 0.06f;
        [Tooltip("Agents to simulate in AR (lower than desktop for phone performance).")]
        public int agentCount = 500;

        private ARRaycastManager _raycast;
        private SwarmManager _swarm;
        private GameObject _swarmRoot;
        private readonly Vector3 _nativeCentre = new Vector3(0f, 12f, 0f);
        private static readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();

        public bool Placed { get; private set; }

        private void Awake()
        {
            _raycast = FindFirstObjectByType<ARRaycastManager>();
            VizPrimitives.Presentation = Matrix4x4.identity;
        }

        private void Update()
        {
            var touch = Touchscreen.current;
            if (touch == null || !touch.primaryTouch.press.wasPressedThisFrame) return;

            // Ignore taps that land on a UI button.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Vector2 pos = touch.primaryTouch.position.ReadValue();
            if (_raycast == null || !_raycast.Raycast(pos, _hits, TrackableType.PlaneWithinPolygon)) return;

            Pose hit = _hits[0].pose;
            PlaceOrMove(hit.position, hit.rotation);
        }

        private void PlaceOrMove(Vector3 worldPos, Quaternion worldRot)
        {
            // Keep only the yaw of the detected plane so the lab sits upright.
            Quaternion yaw = Quaternion.Euler(0f, worldRot.eulerAngles.y, 0f);

            // Presentation maps native sim space -> AR: native centre lands on the tap point.
            VizPrimitives.Presentation =
                Matrix4x4.TRS(worldPos, yaw, Vector3.one * arScale) * Matrix4x4.Translate(-_nativeCentre);

            if (!Placed) CreateSwarm();
            Placed = true;
        }

        private void CreateSwarm()
        {
            _swarmRoot = new GameObject("SwarmRoot");
            _swarmRoot.transform.position = _nativeCentre; // native space, not AR space

            _swarm = _swarmRoot.AddComponent<SwarmManager>();
            _swarm.agentCount = agentCount;
            _swarm.agentMesh = GrabMesh(PrimitiveType.Capsule);
            _swarm.agentMaterial = VizPrimitives.Emissive(new Color(0.1f, 0.9f, 0.95f), 2.0f);

            _swarm.SetBehaviour(new FlockingBehaviour());
            Debug.Log("SwarmLab AR: swarm placed. Tap again to move it; use the buttons to switch experiments.");
        }

        private static Mesh GrabMesh(PrimitiveType type)
        {
            var tmp = GameObject.CreatePrimitive(type);
            var mesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            var r = tmp.GetComponent<Renderer>();
            if (r != null) r.enabled = false;
            Object.Destroy(tmp);
            return mesh;
        }
    }
}
