using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using GoogleSheetsToUnity;
using UnityEditor;
using UnityEngine;
using static UnityEditor.Progress;


[CreateAssetMenu(fileName = "TutorialContainer", menuName = "SOcontainer/new TutorialContainer")]
public class TutorialContainer : SheetDataReaderBase
{
    [field: SerializeField] public List<TtrStepDef> stepDefs = new();
    [SerializeField] ObjectivesContainer objectivesContainer;

    TtrStepDef stepDef;

    internal void UpdateStats(List<GSTU_Cell> list)
    {
        stepDef = new();

        for (int i = 0; i < list.Count; i++)
        {
            switch (list[i].columnId)
            {
                case "TutorialStepID":
                    {
                        stepDef.TutorialStepID = int.Parse(list[i].value);
                        break;
                    }
                case "StepName":
                    {
                        stepDef.StepName = list[i].value;
                        break;
                    }
                case "NextTutorialStepID":
                    {
                        stepDef.NextTutorialStepID = int.Parse(list[i].value);
                        break;
                    }
                case "TutorialObjectives":
                    {
                        List<int> obvNums = list[i].value.Split(",").Select(x => x.Trim()).Select(int.Parse).ToList();

                        foreach(var obvNum in obvNums)
                        {
                            stepDef.TutorialObjectives.Add(objectivesContainer.obvDefsDict[obvNum]);
                        }

                        break;
                    }
                case "GivingText":
                    {
                        stepDef.GivingText = list[i].value;
                        break;
                    }
                case "FollowingText":
                    {
                        stepDef.FollowingText = list[i].value;
                        break;
                    }
            }
        }
        stepDefs.Add(stepDef);
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(TutorialContainer))]
    public class DataReaderEditor : Editor
    {
        TutorialContainer container;


        private void OnEnable()
        {
            container = (TutorialContainer)target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(20);

            if (GUILayout.Button("구글 스프레드시트 로드"))
            {
                container.stepDefs.Clear();
                SpreadsheetManager.Read(new GSTU_Search(container.sheetID, container.sheetName), UpdateData);
            }
        }

        private void UpdateData(GstuSpreadSheet sheet)
        {
            for (int i = container.startRowIndex; i <= container.endRowIndex; ++i)
            {
                container.UpdateStats(sheet.rows[i]);
            }
            EditorUtility.SetDirty(target);
        }
    }
#endif
}


