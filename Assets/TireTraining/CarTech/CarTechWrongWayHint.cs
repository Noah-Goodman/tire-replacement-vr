using Convai.Runtime.Components;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRBuilder.Core;

namespace TireTraining
{
    /// <summary>
    /// Tells Car Tech, in a message the learner doesn't see, when the learner starts turning the wrench or
    /// cranking the screw jack the wrong way. It listens to the same wrong-way detection that shows the
    /// wrong-way popups (<see cref="WrenchTurnCondition"/> and <see cref="CrankJackCondition"/>), and sends
    /// one message each time a wrong-way turn starts, never when it clears. For example:
    /// <code>
    /// [TASK] Wrong way: wrench. Step: Loosen lug nut 3. Correct direction: counterclockwise.
    /// [TASK] Wrong way: screw jack. Step: Crank jack to lift car. Correct direction: raise the car.
    /// </code>
    /// The message goes to Car Tech as a Convai event (Narrative Design InvokeEvent), which he answers out loud
    /// but which is never shown as something the learner said.
    ///
    /// You don't have to add it by hand: whenever a scene loads, every Convai Character that has none gets one,
    /// the same way <see cref="CarTechGreeter"/> is added. Adding it in the Inspector still works, and lets you
    /// change the cooldown.
    /// </summary>
    public sealed class CarTechWrongWayHint : MonoBehaviour
    {
        [Tooltip("Car Tech's Convai Character. Leave empty to use the one on this GameObject.")]
        [SerializeField] private ConvaiCharacter character;

        [Tooltip("After a message, wrong-way starts within this many seconds are not sent, so Car Tech isn't flooded " +
                 "when the learner wobbles the wrench back and forth.")]
        [SerializeField] private float cooldownSeconds = 8f;

        private float nextAllowedTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RegisterAutoAttach()
        {
            SceneManager.sceneLoaded -= AttachToCharacters;
            SceneManager.sceneLoaded += AttachToCharacters;
        }

        // Adds a wrong-way hint sender to each Convai Character in the scene that doesn't have one yet.
        private static void AttachToCharacters(Scene scene, LoadSceneMode mode)
        {
            ConvaiCharacter[] characters =
                Object.FindObjectsByType<ConvaiCharacter>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (ConvaiCharacter found in characters)
            {
                if (found.gameObject.scene == scene && found.GetComponent<CarTechWrongWayHint>() == null)
                {
                    found.gameObject.AddComponent<CarTechWrongWayHint>();
                }
            }
        }

        private void Awake()
        {
            if (character == null)
            {
                character = GetComponent<ConvaiCharacter>();
            }
        }

        private void OnEnable()
        {
            if (character == null)
            {
                Debug.LogWarning($"CarTechWrongWayHint '{name}': no Convai Character found; Car Tech won't get " +
                                 "wrong-way messages.", this);
                return;
            }

            WrenchTurnCondition.WrongWayStarted += OnWrenchWrongWay;
            CrankJackCondition.WrongWayStarted += OnJackWrongWay;
        }

        private void OnDisable()
        {
            WrenchTurnCondition.WrongWayStarted -= OnWrenchWrongWay;
            CrankJackCondition.WrongWayStarted -= OnJackWrongWay;
        }

        private void OnWrenchWrongWay(GameObject pivot, bool counterclockwise)
        {
            string step = CurrentStepName(counterclockwise ? "Loosen lug nut" : "Tighten lug nut");
            string direction = counterclockwise ? "counterclockwise" : "clockwise";
            Send($"[TASK] Wrong way: wrench. Step: {step}. Correct direction: {direction}.");
        }

        private void OnJackWrongWay(GameObject jack, bool lowerCar)
        {
            string step = CurrentStepName(lowerCar ? "Crank jack to lower car" : "Crank jack to lift car");
            string direction = lowerCar ? "lower the car" : "raise the car";
            Send($"[TASK] Wrong way: screw jack. Step: {step}. Correct direction: {direction}.");
        }

        // The name of the VR Builder step that is running, such as "Loosen lug nut 3".
        private static string CurrentStepName(string fallback)
        {
            string stepName = ProcessRunner.Current?.Data.Current?.Data.Current?.Data.Name;
            if (string.IsNullOrWhiteSpace(stepName))
            {
                return fallback;
            }

            // Car Tech only ever hears "lug nut".
            return stepName.Trim().TrimEnd('.').Replace("lug bolt", "lug nut").Replace("Lug bolt", "Lug nut");
        }

        private void Send(string message)
        {
            if (character == null)
            {
                return;
            }

            if (Time.time < nextAllowedTime)
            {
                Debug.Log($"CarTechWrongWayHint: not sent (cooldown): {message}", this);
                return;
            }

            // A message held until Car Tech connects would arrive late and out of context, so skip it instead.
            if (!character.IsCharacterReady)
            {
                Debug.LogWarning($"CarTechWrongWayHint: not sent, Car Tech isn't connected yet: {message}", this);
                return;
            }

            nextAllowedTime = Time.time + Mathf.Max(0f, cooldownSeconds);
            if (character.NarrativeDesign.InvokeEvent(message))
            {
                Debug.Log($"CarTechWrongWayHint: sent to Car Tech: {message}", this);
            }
            else
            {
                Debug.LogWarning($"CarTechWrongWayHint: Car Tech refused the message: {message}", this);
            }
        }
    }
}
