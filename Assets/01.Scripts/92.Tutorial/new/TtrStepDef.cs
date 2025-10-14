using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TutorialStep", menuName = "Turotial/NewTutorial")]
public class TtrStepDef : ScriptableObject
{

    [field: SerializeField] public int TutorialStepID { get; set; }
    [field: SerializeField] public string StepName { get; set; }
    [field: SerializeField] public int NextTutorialStepID { get; set; }
    [field: SerializeField] public List<TtrStepObvDef> TutorialObjectives { get; set; } = new();
    //[field: SerializeField] public int TutorialObjectives { get; set; }
    [field: SerializeField] public string GivingText { get; set; }
    [field: SerializeField] public string FollowingText { get; set; }
}

[Serializable]
public class TtrStepObvDef
{
    [field: SerializeField] public int key { get; set; }
    [field: SerializeField] public string stepName { get; set; }
    [field: SerializeField] public ObvDoType objectiveDoType { get; set; }
    [field: SerializeField] public ObvCountType tutorialCountType { get; set; } // 누적이면, 한번 클리어하면 끝. 
    [field: SerializeField] public string detail { get; set; } // ItemID, SceneName, UIName
    [field: SerializeField] public int targetCount { get; set; }
}