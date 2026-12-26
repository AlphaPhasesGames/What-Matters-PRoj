using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace Alpha.Phases.What.Matters
{
    public class Stage2ClickObject : MonoBehaviour
    {
        [SerializeField] private UnityEvent onClicked = new UnityEvent();
        public int arrayposition;
        public Stage2TextManager textman;
        public Animator deviceBox;
        private void OnMouseDown()
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            textman.ResetBools();
            textman.positionChanged = true;
            textman.arrayPos = arrayposition;
            deviceBox.SetBool("open", true);
            onClicked.Invoke();
        }
    }
}

