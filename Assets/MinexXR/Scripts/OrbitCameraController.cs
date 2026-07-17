using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MinexXR
{
    /// <summary>
    /// Cámara orbital de escritorio (mouse). Arrastrar para rotar, rueda para zoom.
    /// Distingue clic de arrastre y expone OnClick para la selección de piezas.
    /// </summary>
    public class OrbitCameraController : MonoBehaviour
    {
        public Vector3 target = new Vector3(0f, 0f, 0.15f);
        public bool inputEnabled = true;
        public bool autoSpin;

        public bool IsDragging { get; private set; }
        public event Action<Vector2> OnClick;

        const float DefaultYaw = 205f, DefaultPitch = 16f, DefaultDist = 4.6f;
        const float MinDist = 2f, MaxDist = 9f;

        float yaw = DefaultYaw;
        float pitch = DefaultPitch;
        float dist = DefaultDist;

        bool pressing, gestureOverUI;
        Vector2 lastPos;
        float travel;

        public void ResetView()
        {
            yaw = DefaultYaw;
            pitch = DefaultPitch;
            dist = DefaultDist;
        }

        void Update()
        {
            var m = Mouse.current;
            if (m == null) return;

            Vector2 pos = m.position.ReadValue();
            bool anyDown = m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame;
            bool anyHeld = m.leftButton.isPressed || m.rightButton.isPressed;

            if (anyDown && !pressing)
            {
                pressing = true;
                lastPos = pos;
                travel = 0f;
                gestureOverUI = IsOverUI();
                IsDragging = false;
            }

            if (pressing && anyHeld)
            {
                Vector2 delta = pos - lastPos;
                lastPos = pos;
                travel += delta.magnitude;
                if (!gestureOverUI)
                {
                    if (travel > 8f) IsDragging = true;
                    if (IsDragging && inputEnabled)
                    {
                        yaw += delta.x * 0.22f;
                        pitch = Mathf.Clamp(pitch - delta.y * 0.18f, -10f, 75f);
                    }
                }
            }

            if (pressing && !anyHeld)
            {
                if (!gestureOverUI && !IsDragging && m.leftButton.wasReleasedThisFrame)
                    OnClick?.Invoke(pos);
                pressing = false;
                IsDragging = false;
            }

            if (inputEnabled && !IsOverUI())
            {
                float scroll = m.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                    dist = Mathf.Clamp(dist - scroll * 0.0035f, MinDist, MaxDist);
            }

            if (autoSpin)
                yaw += 8f * Time.deltaTime;
        }

        void LateUpdate()
        {
            var rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(target + rot * new Vector3(0f, 0f, -dist), rot);
        }

        static bool IsOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
