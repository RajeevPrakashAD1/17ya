using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// Camera-forward raycast each frame. Detects Interactable under cursor.
    /// On hover: notifies HUD for tooltip + cursor change.
    /// On click: invokes OnInteract on hovered Interactable.
    /// </summary>
    public class InteractionRaycaster : MonoBehaviour
    {
        [Header("Ray")]
        public float maxDistance = 20f;
        public LayerMask interactableMask = ~0;

        public Interactable Hovered { get; private set; }

        public System.Action<Interactable> OnHoverChanged;
        public System.Action<Interactable> OnClicked;

        Camera cam;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
        }

        void Update()
        {
            if (cam == null) return;

            // Cast from screen center (panoramic-style centered cursor)
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            Interactable hit = null;
            if (Physics.Raycast(ray, out var info, maxDistance, interactableMask))
            {
                hit = info.collider.GetComponentInParent<Interactable>();
            }

            if (hit != Hovered)
            {
                Hovered?.OnHover(false);
                Hovered = hit;
                Hovered?.OnHover(true);
                OnHoverChanged?.Invoke(Hovered);
            }

            if (Input.GetMouseButtonDown(0) && Hovered != null)
            {
                Hovered.OnInteract();
                OnClicked?.Invoke(Hovered);
            }
        }
    }
}
