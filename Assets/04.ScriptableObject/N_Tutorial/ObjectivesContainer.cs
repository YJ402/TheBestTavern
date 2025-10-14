using System;
using System.Collections;
using System.Collections.Generic;
using GoogleSheetsToUnity;
using UnityEditor;
using UnityEngine;
using static UnityEditor.Progress;

[CreateAssetMenu(fileName = "ObjectivesContainer", menuName = "SOcontainer/new ObjectivesContainer")]
public class ObjectivesContainer : SheetDataReaderBase
{
    [field: SerializeField] List<TtrStepObvDef> obvDefs = new();
    [field: SerializeField] public Dictionary<int, TtrStepObvDef> obvDefsDict = new();
    TtrStepObvDef obvDef;

    internal void UpdateStats(List<GSTU_Cell> list)
    {
        obvDef = new();

        for (int i = 0; i < list.Count; i++)
        {
            switch (list[i].columnId)
            {
                case "key":
                    {
                        obvDef.key = int.Parse(list[i].value);
                        break;
                    }
                case "stepName":
                    {
                        obvDef.stepName = list[i].value;
                        break;
                    }
                case "objectiveDoType":
                    {
                        obvDef.objectiveDoType = (ObvDoType)Enum.Parse(typeof(ObvDoType), list[i].value);
                        break;
                    }
                case "tutorialCountType":
                    {
                        obvDef.tutorialCountType = (ObvCountType)Enum.Parse(typeof(ObvCountType), list[i].value);
                        break;
                    }
                case "detail":
                    {
                        obvDef.detail = list[i].value;
                        break;
                    }
                case "targetCount":
                    {
                        obvDef.targetCount = int.Parse(list[i].value);
                        break;
                    }
            }

        }
        obvDefs.Add(obvDef);
        obvDefsDict.Add(obvDef.key, obvDef);
    }
#if UNITY_EDITOR
    [CustomEditor(typeof(ObjectivesContainer))]
    public class DataReaderEditor : Editor
    {
        ObjectivesContainer container;


        private void OnEnable()
        {
            container = (ObjectivesContainer)target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(20);

            if (GUILayout.Button("구글 스프레드시트 로드"))
            {
                container.obvDefs.Clear();
                container.obvDefsDict.Clear();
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