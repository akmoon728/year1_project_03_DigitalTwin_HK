using UnityEngine;

/*
//  CAMERA VIEW 버튼(Full shot, Close up, Mid shot, Auto rotate, Interior view)을 받아 카메라를 전환한다.
//  세 카메라 오브젝트(메인 / 자동 회전 / 실내) 중 하나만 켜 둔다.
//  프리셋 버튼은 메인 카메라로 돌아온 뒤 OrbitCamera.GoToView로 이동한다.
*/

public class CameraViewController : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 데이터 형식 >>>

    //  카메라 모드: 메인(궤도) / 자동 회전 / 실내
    public enum CameraMode { Orbit, Turntable, Interior }

    //  프리셋 하나 = 이름 + 이동할 지점
    [System.Serializable]
    public class CameraPreset
    {
        public string presetName;
        public Transform viewPoint;
    }


    //--------------- (2) ---------------
    //  <<< 변수 >>>

    [Header("프리셋 (버튼 번호와 같은 순서)")]
    [Tooltip("0 = Full shot, 1 = Mid shot, 2 = Close up")]
    public CameraPreset[] presets;

    [Header("메인 카메라")]
    [Tooltip("프리셋 이동을 담당하는 OrbitCamera")]
    public OrbitCamera orbitCamera;

    [Tooltip("메인 카메라 오브젝트")]
    public GameObject mainCameraObject;

    [Header("서브 카메라")]
    [Tooltip("자동 회전 카메라 오브젝트")]
    public GameObject turntableCameraObject;

    [Tooltip("실내 카메라 오브젝트")]
    public GameObject interiorCameraObject;

    private CameraMode currentMode = CameraMode.Orbit;

    //  외부에서는 읽기만 가능
    public CameraMode CurrentMode => currentMode;


    //--------------- (3) ---------------
    //  <<< Unity 이벤트 함수 >>>

    private void Start()
    {
        if (orbitCamera == null)
        {
            Debug.LogError($"[CameraViewController] {name}: orbitCamera이(가) 연결되지 않았습니다.", this);
        }

        if (mainCameraObject == null)
        {
            Debug.LogError($"[CameraViewController] {name}: mainCameraObject이(가) 연결되지 않았습니다.", this);
            return;
        }

        //  시작할 때는 메인 카메라만 켠다
        SetMode(CameraMode.Orbit);
    }


    //--------------- (4) ---------------
    //  <<< 버튼에서 호출하는 함수 >>>

    //  FULL SHOT / CLOSE UP / MID SHOT: index번째 프리셋으로 이동
    public void GoToPreset(int index)
    {
        if (presets == null || index < 0 || index >= presets.Length)
        {
            Debug.LogWarning($"[CameraViewController] {name}: {index}번 프리셋이 없습니다.", this);
            return;
        }

        if (orbitCamera == null) { return; }

        //  자동 회전·실내 모드였다면 메인 카메라로 돌아온 뒤 이동한다
        SetMode(CameraMode.Orbit);
        orbitCamera.GoToView(presets[index].viewPoint);
    }

    //  AUTO ROTATE: 자동 회전 ↔ 메인
    public void ToggleAutoRotate()
    {
        SetMode(currentMode == CameraMode.Turntable ? CameraMode.Orbit : CameraMode.Turntable);
    }

    //  INTERIOR VIEW: 실내(항상 운전석에서 시작) ↔ 메인
    public void ToggleInteriorView()
    {
        if (currentMode == CameraMode.Interior)
        {
            SetMode(CameraMode.Orbit);
        }
        else
        {
            EnterInterior(0);
        }
    }

    //  지정 좌석의 실내 시점으로 들어간다 (0 운전석, 1 조수석, 2 좌측 뒤, 3 우측 뒤)
    public void EnterInterior(int seatIndex)
    {
        InteriorCamera interior = interiorCameraObject != null ? interiorCameraObject.GetComponent<InteriorCamera>() : null;

        if (interior == null)
        {
            Debug.LogWarning($"[CameraViewController] {name}: interiorCameraObject에 InteriorCamera가 없습니다.", this);
            return;
        }

        interior.MoveToSeat(seatIndex);
        SetMode(CameraMode.Interior);
    }

    //  지금 화면을 그리고 있는 카메라 (SeatPortalButton이 버튼 위치 계산에 쓴다)
    public Camera ActiveCamera
    {
        get
        {
            GameObject cameraObject = GetCameraObject(currentMode);
            return cameraObject != null ? cameraObject.GetComponent<Camera>() : null;
        }
    }


    //--------------- (5) ---------------
    //  <<< 내부 함수 >>>

    //  mode에 해당하는 카메라 오브젝트만 켜고 나머지는 끈다
    private void SetMode(CameraMode mode)
    {
        if (GetCameraObject(mode) == null)
        {
            Debug.LogWarning($"[CameraViewController] {name}: {mode} 카메라 오브젝트가 연결되지 않았습니다.", this);
            return;
        }

        SetActiveSafe(mainCameraObject, mode == CameraMode.Orbit);
        SetActiveSafe(turntableCameraObject, mode == CameraMode.Turntable);
        SetActiveSafe(interiorCameraObject, mode == CameraMode.Interior);

        currentMode = mode;
    }

    //  모드에 맞는 카메라 오브젝트를 돌려준다
    private GameObject GetCameraObject(CameraMode mode)
    {
        switch (mode)
        {
            case CameraMode.Turntable: return turntableCameraObject;
            case CameraMode.Interior: return interiorCameraObject;
            default: return mainCameraObject;
        }
    }

    //  비어 있지 않고 상태가 다를 때만 켜고 끈다
    private void SetActiveSafe(GameObject target, bool active)
    {
        if (target != null && target.activeSelf != active)
        {
            target.SetActive(active);
        }
    }
}