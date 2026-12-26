using UnityEngine;
using UnityEngine.Events;
namespace Alpha.Phases.What.Matters
{

    public class Stage2OpenDeviceBox : MonoBehaviour
    {
        [SerializeField] private UnityEvent onPlayerEnter = new UnityEvent();
        public Stage2TextManager textMan;
        public int arrayPosition;
        public BoxCollider outerCol;
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("This Runs");
                onPlayerEnter.Invoke();
                textMan.ResetBools();
                textMan.positionChanged = true;
                textMan.arrayPos = arrayPosition;
                outerCol.enabled = false;
            }
        }
    }
}
