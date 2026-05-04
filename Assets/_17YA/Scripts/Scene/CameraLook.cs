using UnityEngine;

namespace SeventeenYA
{
    /// <summary>
    /// First-person mouse look. Camera position is locked - only rotation.
    /// Mimics the panoramic 360 feel: you can see everything, you cannot move toward anything.
    /// </summary>
    public class CameraLook : MonoBehaviour
    {
        [Header("Sensitivity")]
        public float sensitivity = 2.0f;
        public float pitchMin = -70f;
        public float pitchMax = 70f;

        [Header("Lock")]
        public bool lockCursor = true;

        float yaw;
        float pitch;

        void Start()
        {
            var e = transform.eulerAngles;
            yaw = e.y;
            pitch = e.x;
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void Update()
        {
            // Allow Esc to free the cursor for clicking UI in editor
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked
                    ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = Cursor.lockState != CursorLockMode.Locked;
            }

            if (Cursor.lockState != CursorLockMode.Locked) return;

            float mx = Input.GetAxis("Mouse X") * sensitivity;
            float my = Input.GetAxis("Mouse Y") * sensitivity;
            yaw += mx;
            pitch -= my;
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
            transform.eulerAngles = new Vector3(pitch, yaw, 0f);
        }
    }
}
