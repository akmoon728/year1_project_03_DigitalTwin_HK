using UnityEngine;

public class WheelSetController : MonoBehaviour
{
    [Header("차량의 기존 바퀴 4개")]
    [SerializeField] private GameObject[] originalWheels = new GameObject[4];

    [Header("교체 바퀴 묶음")]
    [SerializeField] private GameObject wheelTypeA;
    [SerializeField] private GameObject wheelTypeB;
    [SerializeField] private GameObject wheelTypeC;

    [Header("기본 선택")]
    [Tooltip("0: Original, 1: TypeA, 2: TypeB, 3: TypeC")]
    [Range(0, 3)]
    [SerializeField] private int defaultIndex = 0;

    public int CurrentIndex { get; private set; } = -1;

    private void Awake()
    {
        SelectWheel(defaultIndex);
    }

    // UI 버튼 연결용
    public void SelectOriginalWheel() => SelectWheel(0);
    public void SelectTypeA() => SelectWheel(1);
    public void SelectTypeB() => SelectWheel(2);
    public void SelectTypeC() => SelectWheel(3);

    public void SelectWheel(int index)
    {
        if (index < 0 || index > 3)
        {
            Debug.LogWarning(
                $"[WheelSetController] 잘못된 인덱스: {index}", this);
            return;
        }

        // 교체 모델이 없으면 현재 선택을 유지
        GameObject selectedReplacement = null;

        switch (index)
        {
            case 1: selectedReplacement = wheelTypeA; break;
            case 2: selectedReplacement = wheelTypeB; break;
            case 3: selectedReplacement = wheelTypeC; break;
        }

        if (index != 0 && selectedReplacement == null)
        {
            Debug.LogWarning(
                $"[WheelSetController] {index}번 교체 바퀴가 연결되지 않았습니다.",
                this);
            return;
        }

        // 기존 바퀴 4개 끄기
        if (originalWheels != null)
        {
            foreach (GameObject wheel in originalWheels)
            {
                if (wheel != null)
                {
                    wheel.SetActive(false);
                }
            }
        }

        // 교체 바퀴 묶음 전부 끄기
        if (wheelTypeA != null) wheelTypeA.SetActive(false);
        if (wheelTypeB != null) wheelTypeB.SetActive(false);
        if (wheelTypeC != null) wheelTypeC.SetActive(false);

        // 선택된 바퀴만 켜기
        if (index == 0)
        {
            if (originalWheels != null)
            {
                foreach (GameObject wheel in originalWheels)
                {
                    if (wheel != null)
                    {
                        wheel.SetActive(true);
                    }
                }
            }
        }
        else
        {
            selectedReplacement.SetActive(true);
        }

        CurrentIndex = index;
    }
}