using UnityEngine;
using UnityEngine.Events;

namespace Alpha.Phases.What.Matters
{
    public class Stage2ParticleButton : MonoBehaviour
    {
        [SerializeField] private UnityEvent onClicked = new UnityEvent();

        public int arrayposition;
        public Stage2TextManager textman;

        public void ParticleButtonPressed()
        {
            textman.ResetBools();
            textman.positionChanged = true;
            textman.arrayPos = arrayposition;

            onClicked.Invoke();
        }
    }
}