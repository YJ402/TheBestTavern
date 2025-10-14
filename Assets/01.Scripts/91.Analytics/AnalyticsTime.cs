using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnalyticsTime : Unity.Services.Analytics.Event
{
    public AnalyticsTime(string eventName) : base(eventName)
    {
    }

    public string dateData { set { SetParameter("dateData", value); } } // 이 프로퍼티는 백킹 필드에 값을 저장하는 것이 아니라
                                                                        // 단순히 SetParameter 메서드를 실행시키기 위한 용도
}
