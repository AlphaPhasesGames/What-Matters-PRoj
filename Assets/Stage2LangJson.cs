using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;
using TMPro;
namespace Alpha.Phases.What.Matters
{

    public class Stage2LangJson : MonoBehaviour
    {
        public TextMeshProUGUI stage2Text1;
        public TextMeshProUGUI stage2Text2;
        public TextMeshProUGUI stage2Text3;
        public TextMeshProUGUI stage2Text4;
        public TextMeshProUGUI stage2Text5;
        public TextMeshProUGUI stage2Text6;
        public TextMeshProUGUI stage2Text7;
        public TextMeshProUGUI stage2Text8;
        public TextMeshProUGUI stage2Text9;
        public TextMeshProUGUI stage2Text10;        
        public TextMeshProUGUI stage2Text11;
        public TextMeshProUGUI stage2Text12;
        public TextMeshProUGUI stage2Text13;
        public TextMeshProUGUI stage2Text14;
        public TextMeshProUGUI stage2Text15;
        public TextMeshProUGUI stage2Text16;

        private void Awake()
        {
            JSONNode defs = SharedState.LanguageDefs;

            stage2Text1.text = defs["stage2Text1"];
            stage2Text2.text = defs["stage2Text2"];
            stage2Text3.text = defs["stage2Text3"];
            stage2Text4.text = defs["stage2Text4"];
            stage2Text5.text = defs["stage2Text5"];
            stage2Text6.text = defs["stage2Text6"];
            stage2Text7.text = defs["stage2Text7"];
            stage2Text8.text = defs["stage2Text8"];
            stage2Text9.text = defs["stage2Text9"];
            stage2Text9.text = defs["stage2Text10"];
            stage2Text9.text = defs["stage2Text11"];
            stage2Text9.text = defs["stage2Text12"];
            stage2Text9.text = defs["stage2Text13"];
            stage2Text9.text = defs["stage2Text14"];
            stage2Text9.text = defs["stage2Text15"];
            stage2Text9.text = defs["stage2Text16"];
        }
    }
}
