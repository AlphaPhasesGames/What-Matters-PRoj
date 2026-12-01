using UnityEngine;
using UnityEngine.UI;

namespace Alpha.Phases.What.Matters
{
    public class Stage1LightManagment : MonoBehaviour
    {
        [System.Serializable]
        public class Statement
        {
            public Button button;
            public GameObject tick;
            public bool correctAnswer;
            public int selectionGroup;
        }

        [Header("Experiment Progress")]
        public bool experimentCompleted;
        public bool completionRegistered;
        public Stage1ExperiementTracker experimentManager;

        [Header("Statements")]
        public Statement[] statements;

        [Header("Buttons")]
        public Button confirmAndClose;

        [Header("Dialogue")]
        public Stage1TextManager textMan;
        public int correctDialogue;
        public int incorrectDialogue;

        private void Awake()
        {
            foreach (Statement statement in statements)
            {
                statement.button.onClick.AddListener(
                    () => ToggleTick(statement));
            }

            //confirm.onClick.AddListener(CheckSelection);
            confirmAndClose.onClick.AddListener(ConfirmSelection);

            ResetSelection();
        }

        private void ToggleTick(Statement selected)
        {
            selected.tick.SetActive(!selected.tick.activeSelf);

            if (selected.tick.activeSelf)
            {
                foreach (Statement statement in statements)
                {
                    if (statement.selectionGroup != selected.selectionGroup)
                    {
                        statement.tick.SetActive(false);
                    }
                }
            }
        }
        public bool CheckSelection()
        {
            foreach (Statement statement in statements)
            {
                if (statement.tick.activeSelf != statement.correctAnswer)
                {
                    return false;
                }
            }

            return true;
        }
        public void ResetSelection()
        {
            foreach (Statement statement in statements)
            {
                statement.tick.SetActive(false);
            }
        }

        public void CloseView()
        {
            textMan.CloseTableVeiw();

            experimentManager.TryStartTask2();
        }

        public void ConfirmSelection()
        {
            if (CheckSelection())
            {
                textMan.positionChanged = true;
                textMan.arrayPos = correctDialogue;

                experimentCompleted = true;

                if (!completionRegistered)
                {
                    completionRegistered = true;
                    experimentManager.CheckExperimentProgress();
                }
            }
            else
            {
                textMan.positionChanged = true;
                textMan.arrayPos = incorrectDialogue;
            }
        }

       

    }
}