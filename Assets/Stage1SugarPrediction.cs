using UnityEngine;
using UnityEngine.UI;

namespace Alpha.Phases.What.Matters
{
    public class Stage1SugarPrediction : MonoBehaviour
    {
        [System.Serializable]
        public class Statement
        {
            public Button button;
            public GameObject tick;
            public bool correctAnswer;
        }

        [Header("Statements")]
        public Statement[] statements;

        [Header("Buttons")]
        public Button confirmButton;

        [Header("Scale")]
        public GameObject combinedMassValue;

        [Header("Experiment Progress")]
        public bool predictionCompleted;
        public bool predictionCorrect;

        [Header("Dialogue")]
        public Stage1TextManager textMan;
        public int correctDialogue;
        public int incorrectDialogue;

        private Statement selectedStatement;

        private void Awake()
        {
            foreach (Statement statement in statements)
            {
                statement.button.onClick.AddListener(
                    () => ToggleTick(statement));
            }

            confirmButton.onClick.AddListener(ConfirmSelection);

            ResetSelection();
        }

        private void ToggleTick(Statement selected)
        {
            if (predictionCompleted)
                return;

            bool alreadySelected = selected.tick.activeSelf;

            foreach (Statement statement in statements)
            {
                statement.tick.SetActive(false);
            }

            if (alreadySelected)
            {
                selectedStatement = null;
            }
            else
            {
                selected.tick.SetActive(true);
                selectedStatement = selected;
            }

            confirmButton.interactable = selectedStatement != null;
        }

        public void ResetSelection()
        {
            foreach (Statement statement in statements)
            {
                statement.tick.SetActive(false);
            }

            selectedStatement = null;

            predictionCompleted = false;
            predictionCorrect = false;

            combinedMassValue.SetActive(false);
            confirmButton.interactable = false;
        }

        public void ConfirmSelection()
        {
            if (selectedStatement == null || predictionCompleted)
                return;

            predictionCompleted = true;
            predictionCorrect = selectedStatement.correctAnswer;

            combinedMassValue.SetActive(true);
            confirmButton.interactable = false;

            textMan.positionChanged = true;

            if (predictionCorrect)
            {
                textMan.arrayPos = correctDialogue;
            }
            else
            {
                textMan.arrayPos = incorrectDialogue;
            }
        }
    }
}
