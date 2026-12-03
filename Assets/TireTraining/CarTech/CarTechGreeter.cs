using Convai.Runtime.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TireTraining
{
    /// <summary>
    /// Makes Car Tech speak first. When his <see cref="ConvaiCharacter"/> reports ready, he says
    /// <see cref="greetingLine"/> word for word, as scripted speech, so the greeting always tells the learner
    /// to hold A and asks their name. It plays once per Play session.
    ///
    /// You don't have to add it by hand: whenever a scene loads, every Convai Character that has no greeter
    /// gets one. Adding it to CarTech in the Inspector still works, and lets you edit the greeting text.
    /// When <see cref="character"/> is left empty, the component uses the Convai Character on its own GameObject.
    /// </summary>
    public sealed class CarTechGreeter : MonoBehaviour
    {
        [Tooltip("Car Tech's Convai Character. Leave empty to use the one on this GameObject.")]
        [SerializeField] private ConvaiCharacter character;

        [Tooltip("What Car Tech says, word for word, when he is ready.")]
        [TextArea(2, 4)]
        [SerializeField] private string greetingLine =
            "Hey, I'm Car Tech. I'll walk you through changing this wheel. Hold A while you speak to me. What's your name?";

        [Tooltip("Seconds to wait after Car Tech is ready before greeting, so the scene and audio settle.")]
        [SerializeField] private float delaySeconds = 1f;

        private volatile bool readySignaled;
        private bool greeted;
        private float greetAt = -1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RegisterAutoAttach()
        {
            SceneManager.sceneLoaded -= AttachToCharacters;
            SceneManager.sceneLoaded += AttachToCharacters;
        }

        // Adds a greeter to each Convai Character in the scene that doesn't have one yet.
        private static void AttachToCharacters(Scene scene, LoadSceneMode mode)
        {
            ConvaiCharacter[] characters =
                Object.FindObjectsByType<ConvaiCharacter>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (ConvaiCharacter found in characters)
            {
                if (found.gameObject.scene == scene && found.GetComponent<CarTechGreeter>() == null)
                {
                    found.gameObject.AddComponent<CarTechGreeter>();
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
                Debug.LogWarning($"CarTechGreeter '{name}': no Convai Character found; Car Tech won't greet.", this);
                return;
            }

            character.OnCharacterReady += OnReady;

            // He may already be ready if this component was enabled late.
            if (character.IsCharacterReady)
            {
                OnReady();
            }
        }

        private void OnDisable()
        {
            if (character != null)
            {
                character.OnCharacterReady -= OnReady;
            }

        }

        // The ready event can arrive off the main thread, so it only sets a flag that Update acts on.
        private void OnReady()
        {
            readySignaled = true;
        }

        private void Update()
        {
            if (greeted || !readySignaled)
            {
                return;
            }

            if (greetAt < 0f)
            {
                greetAt = Time.time + Mathf.Max(0f, delaySeconds);
            }

            if (Time.time >= greetAt)
            {
                greeted = true;
                Greet();
            }
        }

        private void Greet()
        {
            if (string.IsNullOrWhiteSpace(greetingLine))
            {
                return;
            }

            if (character.NarrativeDesign.InvokeSpeech(greetingLine))
            {
                Debug.Log("CarTechGreeter: Car Tech is saying his greeting.", this);
            }
            else
            {
                Debug.LogWarning("CarTechGreeter: the greeting was refused.", this);
            }
        }
    }
}
