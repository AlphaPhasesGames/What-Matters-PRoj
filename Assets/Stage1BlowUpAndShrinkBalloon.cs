using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace Alpha.Phases.What.Matters
{
    public class Stage1BlowUpAndShrinkBalloon : MonoBehaviour
    {
        [Header("Balloon Models")]
        public GameObject deflatedBalloon;
        public Transform inflatedBalloon;

        [Header("Balloon Properties")]
        public float maxVolume = 10000f;
        public float fillSpeed = 2000f;
        public float airDensity = 0.0012f;

        [Header("Balloon Scale")]
        public Vector3 minScale = new Vector3(0.05f, 0.05f, 0.05f);
        public Vector3 maxScale = Vector3.one;

        [Header("UI")]
        public TMP_Text massText;
        public TMP_Text volumeText;
        public Button fillButton;
        public Button emptyButton;

        [Header("Experiment Status")]
        public float currentVolume;
        public float currentMass;
        public bool isFilling;
        public bool isEmptying;

        private bool fillButtonHeld;
        private bool emptyButtonHeld;

        private void Awake()
        {
            SetupHoldButton(fillButton, true);
            SetupHoldButton(emptyButton, false);

            ResetExperiment();
        }

        private void Update()
        {
            isFilling = Input.GetKey(KeyCode.F) || fillButtonHeld;
            isEmptying = Input.GetKey(KeyCode.E) || emptyButtonHeld;

            if (isFilling && !isEmptying)
            {
                currentVolume = Mathf.MoveTowards(
                    currentVolume,
                    maxVolume,
                    fillSpeed * Time.deltaTime);
            }

            if (isEmptying && !isFilling)
            {
                currentVolume = Mathf.MoveTowards(
                    currentVolume,
                    0f,
                    fillSpeed * Time.deltaTime);
            }

            UpdateBalloon();
        }

        private void SetupHoldButton(Button button, bool isFillButton)
        {
            EventTrigger trigger = button.GetComponent<EventTrigger>();

            if (trigger == null)
            {
                trigger = button.gameObject.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry pointerDown = new EventTrigger.Entry();
            pointerDown.eventID = EventTriggerType.PointerDown;
            pointerDown.callback.AddListener((data) =>
            {
                if (isFillButton)
                    fillButtonHeld = true;
                else
                    emptyButtonHeld = true;
            });

            EventTrigger.Entry pointerUp = new EventTrigger.Entry();
            pointerUp.eventID = EventTriggerType.PointerUp;
            pointerUp.callback.AddListener((data) =>
            {
                if (isFillButton)
                    fillButtonHeld = false;
                else
                    emptyButtonHeld = false;
            });

            EventTrigger.Entry pointerExit = new EventTrigger.Entry();
            pointerExit.eventID = EventTriggerType.PointerExit;
            pointerExit.callback.AddListener((data) =>
            {
                if (isFillButton)
                    fillButtonHeld = false;
                else
                    emptyButtonHeld = false;
            });

            trigger.triggers.Add(pointerDown);
            trigger.triggers.Add(pointerUp);
            trigger.triggers.Add(pointerExit);
        }

        private void UpdateBalloon()
        {
            float fillAmount = Mathf.Clamp01(
                currentVolume / maxVolume);

            bool hasAir = currentVolume > 0f;

            // Switch between the two balloon models.
            deflatedBalloon.SetActive(!hasAir);
            inflatedBalloon.gameObject.SetActive(hasAir);

            // Calculate the balloon's scale.
            float scaleAmount = Mathf.Pow(fillAmount, 1f / 3f);

            inflatedBalloon.localScale = Vector3.Lerp(
                minScale,
                maxScale,
                scaleAmount);

            // Calculate the mass of the air.
            currentMass = currentVolume * airDensity;

            // Update the UI.
            massText.text = $"{currentMass:F1} g";
            volumeText.text = $"{currentVolume:F0} ml";
        }

        public void ResetExperiment()
        {
            currentVolume = 0f;

            isFilling = false;
            isEmptying = false;

            fillButtonHeld = false;
            emptyButtonHeld = false;

            UpdateBalloon();
        }

        private void OnDisable()
        {
            isFilling = false;
            isEmptying = false;

            fillButtonHeld = false;
            emptyButtonHeld = false;
        }
    }
}