using UnityEngine;
using UnityEngine.EventSystems;

namespace Alpha.Phases.What.Matters
{
    public class Stage1SugarCubeManager : MonoBehaviour
    {
        [Header("References")]
        public Camera experimentCamera;
        public LayerMask sugarCubeLayer;

        [Header("Pickup Settings")]
        public float followSpeed = 15f;

        [Header("Experiment Status")]
        public Transform selectedCube;
        public bool isHoldingCube;

        private Rigidbody selectedRigidbody;
        private float lockedZ;
        private Plane movementPlane;

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current == null ||
                    !EventSystem.current.IsPointerOverGameObject())
                {
                    if (!isHoldingCube)
                    {
                        PickUpCube();
                    }
                    else
                    {
                        ReleaseCube();
                    }
                }
            }

            if (isHoldingCube)
            {
                MoveCube();
            }
        }

        private void PickUpCube()
        {
            Ray ray = experimentCamera.ScreenPointToRay(
                Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit,
                100f, sugarCubeLayer))
            {
                selectedRigidbody = hit.rigidbody;

                if (selectedRigidbody == null)
                    return;

                selectedCube = selectedRigidbody.transform;

                lockedZ = selectedCube.position.z;

                movementPlane = new Plane(
                    Vector3.forward,
                    selectedCube.position);

                selectedRigidbody.isKinematic = true;

                isHoldingCube = true;
            }
        }

        private void MoveCube()
        {
            Ray ray = experimentCamera.ScreenPointToRay(
                Input.mousePosition);

            if (movementPlane.Raycast(ray, out float distance))
            {
                Vector3 targetPosition = ray.GetPoint(distance);

                targetPosition.z = lockedZ;

                selectedCube.position = Vector3.Lerp(
                    selectedCube.position,
                    targetPosition,
                    1f - Mathf.Exp(-followSpeed * Time.deltaTime));
            }
        }

        private void ReleaseCube()
        {
            selectedRigidbody.isKinematic = false;

            selectedRigidbody.velocity = Vector3.zero;
            selectedRigidbody.angularVelocity = Vector3.zero;

            isHoldingCube = false;

            selectedCube = null;
            selectedRigidbody = null;
        }
    }
}