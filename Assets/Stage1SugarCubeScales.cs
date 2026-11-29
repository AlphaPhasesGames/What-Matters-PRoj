using UnityEngine;
using TMPro;
using System.Collections.Generic;

namespace Alpha.Phases.What.Matters
{
    public class Stage1SugarCubeScales : MonoBehaviour
    {
        [Header("Sugar Properties")]
        public float emptyBowlMass = 100f;
        public float sugarCubeMass = 4f;
        public float sugarCubeVolume = 3f;
        public LayerMask sugarCubeLayer;

        [Header("UI")]
        public TMP_Text massText;
        public TMP_Text volumeText;

        public TMP_Text massText2;
        public TMP_Text volumeText2;

        [Header("Experiment Status")]
        public int sugarCubeCount;
        public float currentMass;
        public float currentVolume;

        private HashSet<Rigidbody> cubesInBowl =
            new HashSet<Rigidbody>();

        private void Awake()
        {
            UpdateScale();
        }

        private void OnTriggerEnter(Collider other)
        {
            if ((sugarCubeLayer.value &
                (1 << other.gameObject.layer)) == 0)
                return;

            Rigidbody rb = other.attachedRigidbody;

            if (rb != null)
            {
                cubesInBowl.Add(rb);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            Rigidbody rb = other.attachedRigidbody;

            if (rb != null)
            {
                cubesInBowl.Remove(rb);
            }
        }

        private void Update()
        {
            int cubeCount = 0;

            foreach (Rigidbody cube in cubesInBowl)
            {
                if (cube != null &&
                    cube.gameObject.activeInHierarchy &&
                    !cube.isKinematic)
                {
                    cubeCount++;
                }
            }

            if (cubeCount != sugarCubeCount)
            {
                sugarCubeCount = cubeCount;
                UpdateScale();
            }
        }

        private void UpdateScale()
        {
            currentMass = emptyBowlMass +
                (sugarCubeCount * sugarCubeMass);

            currentVolume = sugarCubeCount * sugarCubeVolume;

            massText.text = $"{currentMass:F0} g";
            volumeText.text = $"{currentVolume:F0} cm³";
            massText2.text = $"{currentMass:F0} g";
            volumeText2.text = $"{currentVolume:F0} cm³";
        }

        private void OnDisable()
        {
            cubesInBowl.Clear();
            sugarCubeCount = 0;
            UpdateScale();
        }
    }
}