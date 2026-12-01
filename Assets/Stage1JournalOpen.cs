using UnityEngine;
using UnityEngine.UI;
using LoLSDK;
namespace Alpha.Phases.What.Matters
{
    public class Stage1JournalOpen : MonoBehaviour
    {
        [Header("Journal")]
        public GameObject journal;
        public Button journalButton;
        public bool journalOpen;
 
        public Button ttsConcept1;
        public Button ttsConcept2;
        public Button ttsConcept3;
        public Button ttsConcept4;
        public Button ttsConcept5;

        private void Awake()
        {
            journalButton.onClick.AddListener(ToggleJournal);
            ttsConcept1.onClick.AddListener(SpeakJournal1);
            ttsConcept2.onClick.AddListener(SpeakJournal2);
            ttsConcept3.onClick.AddListener(SpeakJournal3);
            ttsConcept4.onClick.AddListener(SpeakJournal4);
            ttsConcept5.onClick.AddListener(SpeakJournal5);

        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.J))
                ToggleJournal();

        }

        public void ToggleJournal()
        {
            journalOpen = !journalOpen;
            journal.SetActive(journalOpen);

        }
 
        public void SpeakJournal1()
        {
            LOLSDK.Instance.SpeakText("stage1Journal1");
        }

        public void SpeakJournal2()
        {
            LOLSDK.Instance.SpeakText("stage1Journal2");
        }

        public void SpeakJournal3()
        {
            LOLSDK.Instance.SpeakText("stage1Journal3");
        }

        public void SpeakJournal4()
        {
            LOLSDK.Instance.SpeakText("stage1Journal4");
        }

        public void SpeakJournal5()
        {
            LOLSDK.Instance.SpeakText("stage1Journal5");
        }
    }
}
