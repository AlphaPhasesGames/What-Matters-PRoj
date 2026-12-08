using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Alpha.Phases.What.Matters
{
    public class Stage1WaterSinkScript : MonoBehaviour
    {
        public Stage1TextManager textMan;
        [Header("Water Physics")]
        public float waterDrag = 15f;
        public float airDrag = 0f;
        public float entrySpeedMultiplier = 0.1f;

        [Header("Sugar Dissolving")]
        public float dissolveTime = 5f;
        [Header("Experiment Progress")]
        public int totalSugarCubes = 5;
        public int dissolvedSugarCubes = 0;
        public bool allSugarDissolved = false;
        private HashSet<GameObject> dissolvingCubes =
            new HashSet<GameObject>();

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Sugar"))
            {
                Rigidbody rb = other.attachedRigidbody;

                if (rb != null)
                {
                    rb.velocity *= entrySpeedMultiplier;
                    rb.drag = waterDrag;

                    if (dissolvingCubes.Add(rb.gameObject))
                    {
                        StartCoroutine(DissolveSugar(rb.gameObject));
                    }
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Sugar"))
            {
                Rigidbody rb = other.attachedRigidbody;

                if (rb != null)
                {
                    rb.drag = airDrag;
                }
            }
        }

        private IEnumerator DissolveSugar(GameObject sugarCube)
        {
            Renderer sugarRenderer =
                sugarCube.GetComponentInChildren<Renderer>();

            if (sugarRenderer == null)
            {
                dissolvingCubes.Remove(sugarCube);
                yield break;
            }

            Material sugarMaterial = sugarRenderer.material;
            Color sugarColour = sugarMaterial.color;

            float startingAlpha = sugarColour.a;
            float elapsedTime = 0f;

            while (elapsedTime < dissolveTime)
            {
                elapsedTime += Time.deltaTime;

                sugarColour.a = Mathf.Lerp(
                    startingAlpha,
                    0f,
                    elapsedTime / dissolveTime
                );

                sugarMaterial.color = sugarColour;

                yield return null;
            }

            sugarColour.a = 0f;
            sugarMaterial.color = sugarColour;

            sugarCube.SetActive(false);
            dissolvingCubes.Remove(sugarCube);

            dissolvedSugarCubes++;

            if (dissolvedSugarCubes >= totalSugarCubes
                && !allSugarDissolved)
            {
                allSugarDissolved = true;
                CompleteExperiment();
            }
        }

        private void CompleteExperiment()
        {
            Debug.Log("All sugar cubes have dissolved!");
            textMan.positionChanged = true;
            textMan.arrayPos = 33;
        }
    }
}