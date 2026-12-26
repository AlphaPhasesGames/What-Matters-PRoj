using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;
using TMPro;
namespace Alpha.Phases.What.Matters
{
    public class Stage1LangMan : MonoBehaviour
    {

        public TextMeshProUGUI stage1Text1;
        public TextMeshProUGUI stage1Text2;
        public TextMeshProUGUI stage1Text3;
        public TextMeshProUGUI stage1Text4;
        public TextMeshProUGUI stage1Text5;
        public TextMeshProUGUI stage1Text6;
        public TextMeshProUGUI stage1Text7;
        public TextMeshProUGUI stage1Text8;
        public TextMeshProUGUI stage1Text9;
        public TextMeshProUGUI stage1Text10;
        public TextMeshProUGUI stage1Text11;
        public TextMeshProUGUI stage1Text12;
        public TextMeshProUGUI stage1Text13;
        public TextMeshProUGUI stage1Text14;
        public TextMeshProUGUI stage1Text15;
        public TextMeshProUGUI stage1Text16;
        public TextMeshProUGUI stage1Text17;
        public TextMeshProUGUI stage1Text18;
        public TextMeshProUGUI stage1Text19;
        public TextMeshProUGUI stage1Text20;
        public TextMeshProUGUI stage1Text21;
        public TextMeshProUGUI stage1Text22;
        public TextMeshProUGUI stage1Text23;
        public TextMeshProUGUI stage1Text24;
        public TextMeshProUGUI stage1Text25;
        public TextMeshProUGUI stage1Text26;
        public TextMeshProUGUI stage1Text27;
        public TextMeshProUGUI stage1Text28;
        public TextMeshProUGUI stage1Text29;
        public TextMeshProUGUI stage1Text30;
        public TextMeshProUGUI stage1Text31;
        public TextMeshProUGUI stage1Text32;
        public TextMeshProUGUI stage1Text33;
        public TextMeshProUGUI stage1Text34;
        public TextMeshProUGUI stage1Text35;
        public TextMeshProUGUI stage1Text36;
        public TextMeshProUGUI stage1Text37;
        public TextMeshProUGUI stage1Text38;
        public TextMeshProUGUI stage1Text39;
        public TextMeshProUGUI stage1Text40;

        public TextMeshProUGUI journalPage1;
        public TextMeshProUGUI journalPage2;
        public TextMeshProUGUI journalPage3;
        public TextMeshProUGUI journalPage4;
        public TextMeshProUGUI journalPage5;

        public TextMeshProUGUI task1;
        public TextMeshProUGUI task2;

        public TextMeshProUGUI lightOnText;
        public TextMeshProUGUI lightOffText;

        public TextMeshProUGUI lightOnText2;
        public TextMeshProUGUI lightOffText2;

        public TextMeshProUGUI lightOnText3;
        public TextMeshProUGUI lightOffText3;

        public TextMeshProUGUI lightOnText4;
        public TextMeshProUGUI lightOffText4;

        public TextMeshProUGUI scaleTitle1;
        public TextMeshProUGUI scaleTitle2;

        public TextMeshProUGUI scaleTitle3;
        public TextMeshProUGUI scaleTitle4;

        public TextMeshProUGUI scaleTitle5;
        public TextMeshProUGUI scaleTitle6;

        public TextMeshProUGUI massTitle1;
        public TextMeshProUGUI massTitle2;

        public TextMeshProUGUI massTitle3;
        public TextMeshProUGUI massTitle4;

        public TextMeshProUGUI massTitle5;
        public TextMeshProUGUI massTitle6;

        public TextMeshProUGUI volumeTitle1;
        public TextMeshProUGUI volumeTitle2;

        public TextMeshProUGUI volumeTitle3;
        public TextMeshProUGUI volumeTitle4;

        public TextMeshProUGUI volumeTitle5;
        public TextMeshProUGUI volumeTitle6;



        public TextMeshProUGUI confirm1;
        public TextMeshProUGUI confirm2;
        public TextMeshProUGUI confirm3;
        public TextMeshProUGUI confirm4;
        public TextMeshProUGUI confirm5;

        public TextMeshProUGUI lightPropTitle;
        public TextMeshProUGUI lightProp1;
        public TextMeshProUGUI lightProp2;
        public TextMeshProUGUI lightProp3;
        public TextMeshProUGUI lightProp4;

        public TextMeshProUGUI shadowPropTitle;
        public TextMeshProUGUI shadowProp1;
        public TextMeshProUGUI shadowProp2;
        public TextMeshProUGUI shadowProp3;
        public TextMeshProUGUI shadowProp4;

        public TextMeshProUGUI waterPropTitle;
        public TextMeshProUGUI waterProp1;
        public TextMeshProUGUI waterProp2;
        public TextMeshProUGUI waterProp3;
        public TextMeshProUGUI waterProp4;

        public TextMeshProUGUI sugarPropTitle;
        public TextMeshProUGUI sugarProp1;
        public TextMeshProUGUI sugarProp2;
        public TextMeshProUGUI sugarProp3;
        public TextMeshProUGUI sugarProp4;

        public TextMeshProUGUI balloonPropTitle;
        public TextMeshProUGUI balloonProp1;
        public TextMeshProUGUI balloonProp2;
        public TextMeshProUGUI balloonProp3;
        public TextMeshProUGUI balloonProp4;

        public TextMeshProUGUI predictionTitle;
        public TextMeshProUGUI prediction1;
        public TextMeshProUGUI prediction2;
        public TextMeshProUGUI prediction3;

        private void Awake()
        {
            JSONNode defs = SharedState.LanguageDefs;


            journalPage1.text = defs["stage1Journal1"];
            journalPage2.text = defs["stage1Journal2"];
            journalPage3.text = defs["stage1Journal3"];
            journalPage4.text = defs["stage1Journal4"];
            journalPage5.text = defs["stage1Journal5"];

            stage1Text1.text = defs["stage1Text1"];
            stage1Text2.text = defs["stage1Text2"];
            stage1Text3.text = defs["stage1Text3"];
            stage1Text4.text = defs["stage1Text4"];
            stage1Text5.text = defs["stage1Text5"];
            stage1Text6.text = defs["stage1Text6"];
            stage1Text7.text = defs["stage1Text7"];
            stage1Text8.text = defs["stage1Text8"];
            stage1Text9.text = defs["stage1Text9"];
            stage1Text10.text = defs["stage1Text10"];
            stage1Text11.text = defs["stage1Text11"];
            stage1Text12.text = defs["stage1Text12"];
            stage1Text13.text = defs["stage1Text13"];
            stage1Text14.text = defs["stage1Text14"];
            stage1Text15.text = defs["stage1Text15"];
            stage1Text16.text = defs["stage1Text16"];
            stage1Text17.text = defs["stage1Text17"];
            stage1Text18.text = defs["stage1Text18"];
            stage1Text19.text = defs["stage1Text19"];
            stage1Text20.text = defs["stage1Text20"];
            stage1Text21.text = defs["stage1Text21"];
            stage1Text22.text = defs["stage1Text22"];
            stage1Text23.text = defs["stage1Text23"];
            stage1Text24.text = defs["stage1Text24"];
            stage1Text25.text = defs["stage1Text25"];
            stage1Text26.text = defs["stage1Text26"];
            stage1Text27.text = defs["stage1Text27"];
            stage1Text28.text = defs["stage1Text28"];
            stage1Text29.text = defs["stage1Text29"];
            stage1Text30.text = defs["stage1Text30"];
            stage1Text31.text = defs["stage1Text31"];
            stage1Text32.text = defs["stage1Text32"];
            stage1Text33.text = defs["stage1Text33"];
            stage1Text34.text = defs["stage1Text34"];
            stage1Text35.text = defs["stage1Text35"];
            stage1Text36.text = defs["stage1Text36"];
            stage1Text37.text = defs["stage1Text37"];
            stage1Text38.text = defs["stage1Text38"];
            stage1Text39.text = defs["stage1Text39"];
            stage1Text40.text = defs["stage1Text40"];

            task1.text = defs["stage1Task1"];
            task2.text = defs["stage1Task2"];

            lightOnText.text = defs["onText"];
            lightOffText.text = defs["offText"];

            lightOnText2.text = defs["onText"];
            lightOffText2.text = defs["offText"];

            lightOnText3.text = defs["onText"];
            lightOffText3.text = defs["offText"];

            scaleTitle1.text = defs["scaleTitle"];
            scaleTitle2.text = defs["scaleTitle"];

            scaleTitle3.text = defs["scaleTitle"];
            scaleTitle4.text = defs["scaleTitle"];

            scaleTitle5.text = defs["scaleTitle"];
            scaleTitle6.text = defs["scaleTitle"];

            massTitle1.text = defs["scaleMass"];
            massTitle2.text = defs["scaleMass"];

            massTitle3.text = defs["scaleMass"];
            massTitle4.text = defs["scaleMass"];

            massTitle5.text = defs["scaleMass"];
            massTitle6.text = defs["scaleMass"];

            volumeTitle1.text = defs["scaleTVolume"];
            volumeTitle2.text = defs["scaleTVolume"];

            volumeTitle3.text = defs["scaleTVolume"];
            volumeTitle4.text = defs["scaleTVolume"];

            volumeTitle5.text = defs["scaleTVolume"];
            volumeTitle6.text = defs["scaleTVolume"];

            confirm1.text = defs["stage1Confirm"];
            confirm2.text = defs["stage1Confirm"];
            confirm3.text = defs["stage1Confirm"];
            confirm4.text = defs["stage1Confirm"];
            confirm5.text = defs["stage1Confirm"];

            lightPropTitle.text = defs["stage1LightTitle"];
            lightProp1.text = defs["stage1LightProp1"];
            lightProp2.text = defs["stage1LightProp2"];
            lightProp3.text = defs["stage1LightProp3"];
            lightProp4.text = defs["stage1LightProp4"];

            shadowPropTitle.text = defs["stage1ShadowTitle"];
            shadowProp1.text = defs["stage1ShadowProp1"];
            shadowProp2.text = defs["stage1ShadowProp2"];
            shadowProp3.text = defs["stage1ShadowProp3"];
            shadowProp4.text = defs["stage1ShadowProp4"];

            waterPropTitle.text = defs["stage1WaterTitle"];
            waterProp1.text = defs["stage1WaterProp1"];
            waterProp2.text = defs["stage1WaterProp2"];
            waterProp3.text = defs["stage1WaterProp3"];
            waterProp4.text = defs["stage1WaterProp4"];

            sugarPropTitle.text = defs["stage1SugarTitle"];
            sugarProp1.text = defs["stage1SugarProp1"];
            sugarProp2.text = defs["stage1SugarProp2"];
            sugarProp3.text = defs["stage1SugarProp3"];
            sugarProp4.text = defs["stage1SugarProp4"];

            balloonPropTitle.text = defs["stage1BalloonTitle"];
            balloonProp1.text = defs["stage1BalloonProp1"];
            balloonProp2.text = defs["stage1BalloonProp2"];
            balloonProp3.text = defs["stage1BalloonProp3"];
            balloonProp4.text = defs["stage1BalloonProp4"];

            predictionTitle.text = defs["stage1Prediction"];
            prediction1.text = defs["stage1Prediciton1"];
            prediction2.text = defs["stage1Prediciton2"];
            prediction3.text = defs["stage1Prediciton3"];

        }


    }
}
