using System;
using Convai.Runtime.Components;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TireTraining
{
    /// <summary>
    /// Holding A (the right controller's primary button) lets the learner talk to Car Tech; letting go ends the turn.
    ///
    /// The component owns one button action bound to <c>&lt;XRController&gt;{RightHand}/{PrimaryButton}</c>, so it
    /// works with a Quest controller and with the XR Interaction Simulator's simulated right controller. Convai's own
    /// Push To Talk Key reads XR buttons only through a running XR input subsystem, which the simulator doesn't
    /// provide, so this component takes push-to-talk input from the <see cref="ConvaiManager"/> with
    /// <see cref="ConvaiManager.AcquirePushToTalkInput"/> and presses the manager's
    /// <see cref="ConvaiPushToTalkController"/> itself.
    ///
    /// The ConvaiRoomManager must be set to Push To Talk. The controller is looked up on every press because the
    /// manager can add it after this component starts. When <see cref="manager"/> is missing, the component logs one
    /// warning and does nothing.
    /// </summary>
    public sealed class CarTechPushToTalk : MonoBehaviour
    {
        private const string TalkBinding = "<XRController>{RightHand}/{PrimaryButton}";

        [Tooltip("The scene's Convai Manager. Push-to-talk presses go to the controller on its GameObject.")]
        [SerializeField] private ConvaiManager manager;

        private InputAction talkAction;
        private IDisposable inputLease;
        private bool warnedMissing;

        private void Awake()
        {
            talkAction = new InputAction("Talk To Car Tech", InputActionType.Button, TalkBinding);
            talkAction.performed += OnTalkPressed;
            talkAction.canceled += OnTalkReleased;
        }

        private void OnEnable()
        {
            if (!HasManager())
            {
                return;
            }

            inputLease = manager.AcquirePushToTalkInput();
            talkAction.Enable();
        }

        private void OnDisable()
        {
            talkAction?.Disable();
            Controller()?.Release();
            inputLease?.Dispose();
            inputLease = null;
        }

        private void OnDestroy()
        {
            if (talkAction != null)
            {
                talkAction.performed -= OnTalkPressed;
                talkAction.canceled -= OnTalkReleased;
                talkAction.Dispose();
                talkAction = null;
            }
        }

        private void OnTalkPressed(InputAction.CallbackContext context)
        {
            ConvaiPushToTalkController controller = Controller();
            if (controller == null)
            {
                Debug.LogWarning("CarTechPushToTalk: no push-to-talk controller yet. Set the ConvaiRoomManager to Push To Talk.", this);
                return;
            }

            if (!controller.Press())
            {
                Debug.Log($"CarTechPushToTalk: press not accepted ({controller.BlockedReason}).", this);
            }
        }

        private void OnTalkReleased(InputAction.CallbackContext context)
        {
            Controller()?.Release();
        }

        private ConvaiPushToTalkController Controller()
        {
            return manager != null ? manager.GetComponent<ConvaiPushToTalkController>() : null;
        }

        private bool HasManager()
        {
            if (manager != null)
            {
                return true;
            }

            if (!warnedMissing)
            {
                warnedMissing = true;
                Debug.LogWarning($"CarTechPushToTalk '{name}': assign the Convai Manager; push-to-talk does nothing until then.", this);
            }

            return false;
        }
    }
}
