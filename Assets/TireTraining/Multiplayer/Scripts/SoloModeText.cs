using TMPro;
using UnityEngine;

namespace TireTraining
{
    /// <summary>
    /// Swaps a text's wording for a solo run. Each time this component is enabled during a solo run
    /// (<see cref="SessionLauncher.IsSoloRun"/>), it sets <see cref="target"/> to <see cref="soloText"/>; in any other
    /// run it sets the text back to what the text held when this component first woke, so two-player wording and the
    /// no-session case stay as authored. Instruction canvases are turned on and off as chapters change, so the text
    /// is applied each time the canvas is shown.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SoloModeText : MonoBehaviour
    {
        [Tooltip("The text to change. When empty: the TMP_Text on this GameObject.")]
        [SerializeField] private TMP_Text target;

        [Tooltip("Shown during a solo run instead of the authored text. Empty leaves the authored text in place.")]
        [TextArea(3, 12)] [SerializeField] private string soloText;

        private string authoredText;
        private bool captured;

        private void Awake()
        {
            Capture();
        }

        private void OnEnable()
        {
            Capture();
            if (target == null)
            {
                return;
            }

            target.text = SessionLauncher.IsSoloRun && !string.IsNullOrEmpty(soloText) ? soloText : authoredText;
        }

        private void Capture()
        {
            if (captured)
            {
                return;
            }

            if (target == null)
            {
                target = GetComponent<TMP_Text>();
            }

            if (target != null)
            {
                authoredText = target.text;
                captured = true;
            }
        }
    }
}
