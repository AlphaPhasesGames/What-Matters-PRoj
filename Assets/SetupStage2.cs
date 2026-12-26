using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Alpha.Phases.What.Matters
{
    public class SetupStage2 : MonoBehaviour
    {

        public bool runonce;
        public bool runOnceTwice;
        public Stage2TextManager textMan;
     //   public GameObject taskBar;
      //  public GameObject triggerToHide;
        // public CameraMan camera;


        private void Awake()
        {
            if (!runonce)
            {
                MainGameManager.Instance.currentStagedqwb = 2;
                MainGameManager.Instance.SaveS1S2();


                if (MainGameManager.Instance.currentTask == 1)
                {

                    textMan.positionChanged = true;
                    textMan.arrayPos = 0;
                }
                /*
                if (MainGameManager.Instance.currentTask == 2)
                {
                    taskBar.gameObject.SetActive(true);
                    textMan.positionChanged = true;
                    textMan.arrayPos = 28;
                    triggerToHide.gameObject.SetActive(false);
                }
                */
                runonce = true;
            }
        }
    }
}