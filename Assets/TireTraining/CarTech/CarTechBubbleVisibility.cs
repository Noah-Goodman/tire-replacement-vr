using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TireTraining
{
    /// <summary>
    /// Shows Car Tech's speech bubble only while his caption has text, and hides it when the caption is empty
    /// (before he first speaks and after Convai Transcript Display clears it).
    ///
    /// Only the bubble's <see cref="Image"/> is turned off. The caption's GameObject stays active so Convai can keep
    /// writing to it. When a reference is missing, the component logs one warning and does nothing.
    /// </summary>
    public sealed class CarTechBubbleVisibility : MonoBehaviour
    {
        [Tooltip("The speech bubble image to show and hide.")]
        [SerializeField] private Image bubble;

        [Tooltip("The caption text that Convai Transcript Display writes Car Tech's words into.")]
        [SerializeField] private TMP_Text caption;

        private bool warnedMissing;

        private void LateUpdate()
        {
            if (bubble == null || caption == null)
            {
                if (!warnedMissing)
                {
                    warnedMissing = true;
                    Debug.LogWarning($"CarTechBubbleVisibility '{name}': assign both bubble and caption; the bubble stays as it is until then.", this);
                }

                return;
            }

            bool hasText = !string.IsNullOrWhiteSpace(caption.text);
            if (bubble.enabled != hasText)
            {
                bubble.enabled = hasText;
            }
        }
    }
}
