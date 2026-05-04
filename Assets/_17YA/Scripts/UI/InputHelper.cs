using UnityEngine;
using UnityEngine.UI;

namespace SeventeenYA
{
    /// <summary>
    /// Tiny glue: L toggles letter, raycaster's hovered Interactable updates the hover tooltip.
    /// </summary>
    public class InputHelper : MonoBehaviour
    {
        public LetterUI letterUI;
        public InteractionRaycaster raycaster;
        public Text hoverTooltip;
        public KeyCode letterToggleKey = KeyCode.L;

        void Update()
        {
            if (Input.GetKeyDown(letterToggleKey) && letterUI != null)
                letterUI.Toggle();

            if (raycaster != null && hoverTooltip != null)
            {
                if (raycaster.Hovered != null)
                {
                    string name = string.IsNullOrEmpty(raycaster.Hovered.displayName)
                        ? raycaster.Hovered.objectId.ToString()
                        : raycaster.Hovered.displayName;
                    hoverTooltip.text = name.ToUpper();
                }
                else
                {
                    hoverTooltip.text = "";
                }
            }
        }
    }
}
