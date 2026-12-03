using UnityEngine;
using UnityEngine.InputSystem;

namespace TireTraining
{
    /// <summary>
    /// Pressing X (the left controller's primary button) hides Car Tech's face and speech bubble; pressing it again
    /// shows them. Each press toggles once, and holding the button doesn't repeat.
    ///
    /// Only <see cref="hudCanvas"/> is turned off, so Car Tech's Convai objects keep running: he can still hear
    /// push-to-talk and his voice still plays while hidden. The HUD starts shown on every MainScene load.
    ///
    /// <see cref="ControllerTaskToggle"/> also listens to X, but only for the Fetcher in a two-player session, so this
    /// component ignores X while <see cref="RoleBootstrap.LocalRole"/> is <see cref="Role.Fetcher"/>. When
    /// <see cref="hudCanvas"/> is missing, the component logs one warning and does nothing.
    /// </summary>
    public sealed class CarTechHudToggle : MonoBehaviour
    {
        private const string ToggleBinding = "<XRController>{LeftHand}/{PrimaryButton}";

        [Tooltip("The canvas that draws Car Tech's face and speech bubble.")]
        [SerializeField] private Canvas hudCanvas;

        private InputAction toggleAction;
        private bool warnedMissing;

        private void Awake()
        {
            toggleAction = new InputAction("Toggle Car Tech", InputActionType.Button, ToggleBinding);
            toggleAction.performed += OnTogglePerformed;
        }

        private void OnEnable()
        {
            if (HasCanvas())
            {
                hudCanvas.enabled = true;
            }

            toggleAction.Enable();
        }

        private void OnDisable()
        {
            toggleAction?.Disable();
        }

        private void OnDestroy()
        {
            if (toggleAction != null)
            {
                toggleAction.performed -= OnTogglePerformed;
                toggleAction.Dispose();
                toggleAction = null;
            }
        }

        private void OnTogglePerformed(InputAction.CallbackContext context)
        {
            if (RoleBootstrap.LocalRole == Role.Fetcher || !HasCanvas())
            {
                return;
            }

            hudCanvas.enabled = !hudCanvas.enabled;
        }

        private bool HasCanvas()
        {
            if (hudCanvas != null)
            {
                return true;
            }

            if (!warnedMissing)
            {
                warnedMissing = true;
                Debug.LogWarning($"CarTechHudToggle '{name}': assign hudCanvas; X does nothing until then.", this);
            }

            return false;
        }
    }
}
