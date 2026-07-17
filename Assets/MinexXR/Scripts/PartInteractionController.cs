using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MinexXR
{
    /// <summary>
    /// Detecta hover y clic sobre piezas de la bomba mediante raycast.
    /// El clic real lo resuelve OrbitCameraController (clic vs arrastre).
    /// </summary>
    public class PartInteractionController : MonoBehaviour
    {
        public bool interactionEnabled;
        public Action<PumpPart> OnPartClicked;

        Camera cam;
        OrbitCameraController orbit;
        PumpPart hovered;

        public void Init(Camera camera, OrbitCameraController orbitController)
        {
            cam = camera;
            orbit = orbitController;
            if (cam == null)
                Debug.LogError("[MINEX XR] PartInteractionController.Init recibió una cámara nula; no se detectarán clics sobre las piezas.");
            if (orbit == null)
            {
                Debug.LogError("[MINEX XR] PartInteractionController.Init recibió un controlador de cámara nulo; no se podrá seleccionar piezas.");
                return;
            }
            orbit.OnClick += HandleClick;
        }

        void Update()
        {
            if (!interactionEnabled || cam == null || Mouse.current == null)
            {
                SetHovered(null);
                return;
            }
            if (orbit.IsDragging || IsPointerOverUI())
            {
                SetHovered(null);
                return;
            }

            var part = RaycastPart(Mouse.current.position.ReadValue());
            SetHovered(part != null && !part.IsRemoved ? part : null);
        }

        void HandleClick(Vector2 screenPos)
        {
            if (!interactionEnabled || cam == null) return;
            var part = RaycastPart(screenPos);
            if (part != null && !part.IsRemoved)
                OnPartClicked?.Invoke(part);
        }

        PumpPart RaycastPart(Vector2 screenPos)
        {
            var ray = cam.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out var hit, 100f))
                return hit.collider.GetComponentInParent<PumpPart>();
            return null;
        }

        void SetHovered(PumpPart part)
        {
            if (part == hovered) return;
            if (hovered != null) hovered.SetHover(false);
            hovered = part;
            if (hovered != null) hovered.SetHover(true);
        }

        static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
