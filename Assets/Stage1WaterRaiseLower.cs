using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace Alpha.Phases.What.Matters
{
    public class Stage1WaterRaiseLower : MonoBehaviour
    {
        [Header("Water")]
        public Transform waterMesh;
        public float maxVolume = 200f;
        public float fillSpeed = 50f;
        public float emptyCupMass = 100f;

        [Header("Water Position")]
        public float emptyZ;
        public float fullZ;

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

            UpdateWater();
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

        private void UpdateWater()
        {
            float fillAmount = currentVolume / maxVolume;

            Vector3 waterPosition = waterMesh.localPosition;

            waterPosition.z = Mathf.Lerp(
                emptyZ,
                fullZ,
                fillAmount);

            waterMesh.localPosition = waterPosition;

            waterMesh.gameObject.SetActive(currentVolume > 0f);

            currentMass = emptyCupMass + currentVolume;

            massText.text = $"{currentMass:F0} g";
            volumeText.text = $"{currentVolume:F0} ml";
        }

        public void ResetExperiment()
        {
            currentVolume = 0f;

            isFilling = false;
            isEmptying = false;

            fillButtonHeld = false;
            emptyButtonHeld = false;

            UpdateWater();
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