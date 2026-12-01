using UnityEngine;

namespace Alpha.Phases.What.Matters
{
    public class Stage1ExperiementTracker : MonoBehaviour
    {
        [Header("Experiments")]
        public Stage1LightManagment[] experiments;
        public Stage1TextManager textMan;

        [Header("Progress")]
        public int completedExperiments;
        public bool allExperimentsCompleted;
        public bool task2DialogueTriggered;

        public void CheckExperimentProgress()
        {
            if (allExperimentsCompleted)
                return;

            completedExperiments = 0;

            foreach (Stage1LightManagment experiment in experiments)
            {
                if (experiment.experimentCompleted)
                {
                    completedExperiments++;
                }
            }

            if (completedExperiments == experiments.Length)
            {
                allExperimentsCompleted = true;
                Debug.Log("All experiments completed!");
            }
        }

        public bool TryStartTask2()
        {
            if (allExperimentsCompleted && !task2DialogueTriggered)
            {
                task2DialogueTriggered = true;

                textMan.arrayPos = 28;
                textMan.positionChanged = true;

                return true;
            }

            return false;
        }
    }
}