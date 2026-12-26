using UnityEngine;
namespace Alpha.Phases.What.Matters
{
    public class Stage2CameraPosition : MonoBehaviour
    {
        public Transform box1Scanner;
        public Transform boxSolid;
        public Transform boxLiquid;
        public Transform boxGas;
        public Transform solidPart;
        public Transform gasPart;
        public Transform liquidPart;
        // public Transform ConveyorCamPos;
        // public Transform checklostPos;
        public Transform tankCamPosition;

        [Header("Particle Animations")]
        public GameObject solidAnimation;
        public GameObject gasAnimation;
        public GameObject liquidAnimation;

        public Camera tableCam;
        public Camera mainCam;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) GoToTable1();
            if (Input.GetKeyDown(KeyCode.Alpha2)) GoToTable2();
            if (Input.GetKeyDown(KeyCode.Alpha3)) GoToTable3();
            if (Input.GetKeyDown(KeyCode.Alpha4)) GoToTable4();
            if (Input.GetKeyDown(KeyCode.Alpha5)) GoToTable5();
            if (Input.GetKeyDown(KeyCode.Alpha6)) GoToTable6();
            if (Input.GetKeyDown(KeyCode.Alpha7)) GoToTable7();
        }

        public void GoToTable1() => MoveCamera(box1Scanner);
        public void GoToTable2() => MoveCamera(boxSolid);
        public void GoToTable3() => MoveCamera(boxLiquid);
        public void GoToTable4() => MoveCamera(boxGas);



        // public void GoToCheckList() => MoveCamera(checklostPos);

        private void MoveCamera(Transform target)
        {
            tableCam.transform.SetPositionAndRotation(target.position, target.rotation);
            tableCam.gameObject.SetActive(true);
            mainCam.gameObject.SetActive(false);
        }

        public void GoToTable5()
        {
            solidAnimation.SetActive(true);
            gasAnimation.SetActive(false);
            liquidAnimation.SetActive(false);

            MoveCamera(solidPart);
        }

        public void GoToTable6()
        {
            solidAnimation.SetActive(false);
            gasAnimation.SetActive(true);
            liquidAnimation.SetActive(false);

            MoveCamera(gasPart);
        }

        public void GoToTable7()
        {
            solidAnimation.SetActive(false);
            gasAnimation.SetActive(false);
            liquidAnimation.SetActive(true);

            MoveCamera(liquidPart);
        }
    }
}
