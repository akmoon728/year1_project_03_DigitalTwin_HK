using UnityEngine;
using UnityEngine.UI;

/*
//  3D 공간의 한 지점 위에 떠 있는 "좌석 순간이동" 버튼 (이스터에그).
//  누르면 지정한 좌석의 실내 시점으로 이동한다.
//  WindowOpen   : 그 창문이 열려 있는 동안 창문 가운데에 나타난다 (메인·자동 회전 카메라에서)
//  InteriorLook : 실내에서 그 좌석 쪽을 바라보면 좌석 위에 나타난다
//  버튼 오브젝트에 직접 붙인다. 숨길 때는 CanvasGroup으로 투명·클릭 불가 처리한다.
*/

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(CanvasGroup))]
[DefaultExecutionOrder(100)]
public class SeatPortalButton : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 데이터 형식 >>>

    public enum Trigger { WindowOpen, InteriorLook }


    //--------------- (2) ---------------
    //  <<< 변수 >>>

    [Header("동작")]
    [Tooltip("언제 나타날지: 창문이 열렸을 때 / 실내에서 그 좌석을 바라볼 때")]
    public Trigger trigger = Trigger.WindowOpen;

    [Tooltip("누르면 이동할 좌석")]
    public InteriorCamera.Seat seat = InteriorCamera.Seat.Driver;

    [Header("연결")]
    public CameraViewController cameraView;
    public InteriorCamera interiorCamera;

    [Header("창문 (WindowOpen일 때만)")]
    [Tooltip("움직이는 창문 유리 오브젝트")]
    public Transform window;

    [Tooltip("닫힌 위치에서 이만큼(m) 내려가면 열린 것으로 본다")]
    public float openThreshold = 0.05f;

    [Tooltip("(선택) 차량 중심. 넣으면 카메라 반대편 창문의 버튼은 숨긴다")]
    public Transform carCenter;

    [Header("위치·표시")]
    [Tooltip("자동으로 잡힌 위치에 더할 보정값 (m)")]
    public Vector3 anchorOffset;

    [Tooltip("화면 가장자리에서 이 비율보다 안쪽에 있어야 보인다")]
    [Range(0f, 0.4f)]
    public float screenMargin = 0.05f;

    private RectTransform rect;
    private CanvasGroup group;
    private Vector3 closedWindowPosition;   //  시작할 때의 창문 위치 (닫힘 기준)
    private Vector3 windowAnchor;           //  창문 가운데 (버튼이 고정될 위치)
    private bool isVisible = true;


    //--------------- (3) ---------------
    //  <<< Unity 이벤트 함수 >>>

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        group = GetComponent<CanvasGroup>();

        //  Inspector의 On Click에 연결하지 않아도 되도록 코드에서 연결
        GetComponent<Button>().onClick.AddListener(OnClick);

        if (cameraView == null)
        {
            Debug.LogError($"[SeatPortalButton] {name}: cameraView이(가) 연결되지 않았습니다.", this);
        }

        if (interiorCamera == null)
        {
            Debug.LogError($"[SeatPortalButton] {name}: interiorCamera이(가) 연결되지 않았습니다.", this);
        }

        if (trigger == Trigger.WindowOpen && window == null)
        {
            Debug.LogError($"[SeatPortalButton] {name}: window이(가) 연결되지 않았습니다.", this);
        }
    }

    private void Start()
    {
        if (window != null)
        {
            //  시작할 때 창문은 닫혀 있으므로, 이 위치를 닫힘 기준과 버튼 위치로 기억한다
            closedWindowPosition = window.position;
            Renderer windowRenderer = window.GetComponent<Renderer>();
            windowAnchor = windowRenderer != null ? windowRenderer.bounds.center : window.position;
        }

        SetVisible(false);
    }

    //  카메라가 움직인 뒤(DefaultExecutionOrder 100)에 버튼 위치를 맞춘다
    private void LateUpdate()
    {
        Camera activeCamera = cameraView != null ? cameraView.ActiveCamera : null;

        if (activeCamera == null || !IsTriggerActive())
        {
            SetVisible(false);
            return;
        }

        Vector3 worldPoint = GetWorldPoint();

        if (!IsFacingCamera(worldPoint, activeCamera) || !IsOnScreen(worldPoint, activeCamera))
        {
            SetVisible(false);
            return;
        }

        //  3D 위치 → 화면 좌표. Screen Space - Overlay 캔버스는 화면 좌표를 그대로 쓴다
        rect.position = activeCamera.WorldToScreenPoint(worldPoint);
        SetVisible(true);
    }


    //--------------- (4) ---------------
    //  <<< 버튼 >>>

    private void OnClick()
    {
        if (cameraView == null) { return; }

        ///  (int)seat : enum을 숫자로 바꾼다 (Driver = 0, Passenger = 1 ...)
        cameraView.EnterInterior((int)seat);
    }


    //--------------- (5) ---------------
    //  <<< 내부 함수 >>>

    //  지금 이 버튼이 나와야 하는 상황인가
    private bool IsTriggerActive()
    {
        if (cameraView == null || interiorCamera == null) { return false; }

        bool isInterior = cameraView.CurrentMode == CameraViewController.CameraMode.Interior;

        if (trigger == Trigger.WindowOpen)
        {
            //  실내에서는 창문 버튼을 숨긴다 (좌석 위 버튼이 대신한다)
            if (isInterior || window == null) { return false; }
            return Vector3.Distance(window.position, closedWindowPosition) > openThreshold;
        }

        //  InteriorLook: 실내에 있고, 지금 앉은 좌석이 아니고, 그 좌석 시점이 있을 때
        return isInterior
            && interiorCamera.CurrentSeat != (int)seat
            && interiorCamera.GetSeatViewPoint((int)seat) != null;
    }

    //  버튼이 붙을 3D 위치
    private Vector3 GetWorldPoint()
    {
        if (trigger == Trigger.WindowOpen)
        {
            return windowAnchor + anchorOffset;
        }

        return interiorCamera.GetSeatViewPoint((int)seat).position + anchorOffset;
    }

    //  Viewport 좌표: 화면 왼쪽 아래 (0, 0) ~ 오른쪽 위 (1, 1), z = 카메라 앞쪽 거리
    private bool IsOnScreen(Vector3 worldPoint, Camera activeCamera)
    {
        Vector3 viewport = activeCamera.WorldToViewportPoint(worldPoint);

        return viewport.z > 0f
            && viewport.x > screenMargin && viewport.x < 1f - screenMargin
            && viewport.y > screenMargin && viewport.y < 1f - screenMargin;
    }

    //  창문이 카메라 쪽을 향하고 있는가 (차 반대편 창문 버튼이 차체 위에 뜨지 않도록)
    private bool IsFacingCamera(Vector3 worldPoint, Camera activeCamera)
    {
        if (trigger != Trigger.WindowOpen || carCenter == null) { return true; }

        Vector3 outward = worldPoint - carCenter.position;                  //  차 중심 → 창문
        Vector3 toCamera = activeCamera.transform.position - worldPoint;    //  창문 → 카메라
        outward.y = 0f;
        toCamera.y = 0f;

        ///  Dot(내적): 두 방향이 같은 쪽을 보면 양수, 반대쪽이면 음수
        return Vector3.Dot(outward, toCamera) > 0f;
    }

    //  CanvasGroup으로 보이기·숨기기 (오브젝트를 끄면 이 스크립트도 멈추기 때문)
    private void SetVisible(bool visible)
    {
        if (isVisible == visible) { return; }

        isVisible = visible;
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;     //  숨은 버튼이 드래그를 가로막지 않게
    }
}