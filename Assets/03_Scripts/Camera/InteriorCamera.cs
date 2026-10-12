using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/*
//  실내 시점 카메라. 좌석 4곳(운전석, 조수석, 좌측 뒤, 우측 뒤) 중 한 곳에 고정한 채
//  마우스 드래그 = 둘러보기, 마우스 휠 = 시야각(FOV) 확대·축소
//  MoveToSeat()로 다른 좌석으로 순간이동한다.
//  켜질 때와 좌석을 옮길 때마다 그 좌석의 정면 시점으로 초기화된다.
*/

[RequireComponent(typeof(Camera))]
public class InteriorCamera : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 데이터 형식 >>>

    //  좌석 번호 (seatViewPoints 배열 순서와 같다)
    public enum Seat { Driver, Passenger, RearLeft, RearRight }


    //--------------- (2) ---------------
    //  <<< 변수 >>>

    [Header("좌석 시점 (Driver, Passenger, RearLeft, RearRight 순서)")]
    [Tooltip("각 좌석의 눈높이 위치와 정면 방향")]
    public Transform[] seatViewPoints;

    [Header("둘러보기")]
    [Tooltip("마우스 드래그 회전 속도")]
    public float lookSpeed = 0.2f;

    [Tooltip("좌우 각도 제한 (정면 기준). 뒷좌석이 보이려면 ±175 정도가 필요하다")]
    public float minYaw = -175f;
    public float maxYaw = 175f;

    [Tooltip("위아래 각도 제한 (정면 기준)")]
    public float minPitch = -40f;
    public float maxPitch = 40f;

    [Header("줌 (시야각)")]
    public float minFov = 30f;
    public float maxFov = 75f;

    [Tooltip("마우스 휠 줌 속도")]
    public float zoomSpeed = 4f;

    private Camera cam;
    private float defaultFov;
    private int currentSeat = 0;
    private float yaw;      //  정면 기준 좌우 각도
    private float pitch;    //  정면 기준 위아래 각도
    private bool isDragging = false;

    //  지금 앉아 있는 좌석 번호 (외부에서는 읽기만)
    public int CurrentSeat => currentSeat;


    //--------------- (3) ---------------
    //  <<< Unity 이벤트 함수 >>>

    private void Awake()
    {
        cam = GetComponent<Camera>();
        defaultFov = cam.fieldOfView;

        if (seatViewPoints == null || seatViewPoints.Length < 4)
        {
            Debug.LogError($"[InteriorCamera] {name}: seatViewPoints에 좌석 4곳이 연결되지 않았습니다.", this);
        }
    }

    //  켜질 때마다 현재 좌석의 정면 시점으로 초기화
    private void OnEnable()
    {
        ResetView();
    }

    private void Update()
    {
        HandleLookInput();
        HandleZoomInput();
    }


    //--------------- (4) ---------------
    //  <<< 좌석 >>>

    //  seatIndex번 좌석으로 순간이동한다 (꺼져 있으면 다음에 켜질 때 그 좌석에서 시작)
    public void MoveToSeat(int seatIndex)
    {
        if (GetSeatViewPoint(seatIndex) == null)
        {
            Debug.LogWarning($"[InteriorCamera] {name}: {seatIndex}번 좌석 시점이 없습니다.", this);
            return;
        }

        currentSeat = seatIndex;

        ///  isActiveAndEnabled: 오브젝트와 스크립트가 모두 켜져 있으면 true
        if (isActiveAndEnabled) { ResetView(); }
    }

    //  seatIndex번 좌석의 시점 (없으면 null). SeatPortalButton이 버튼 위치를 잡을 때도 쓴다
    public Transform GetSeatViewPoint(int seatIndex)
    {
        if (seatViewPoints == null || seatIndex < 0 || seatIndex >= seatViewPoints.Length) { return null; }
        return seatViewPoints[seatIndex];
    }


    //--------------- (5) ---------------
    //  <<< 입력 처리 >>>

    //  마우스 드래그로 둘러보기
    private void HandleLookInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) { return; }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (IsPointerOverUI()) { return; }
            isDragging = true;
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (!isDragging) { return; }

        Vector2 delta = mouse.delta.ReadValue();
        if (delta.sqrMagnitude > 0.0001f)
        {
            yaw = Mathf.Clamp(yaw + delta.x * lookSpeed, minYaw, maxYaw);
            pitch = Mathf.Clamp(pitch - delta.y * lookSpeed, minPitch, maxPitch);
            ApplyView();
        }
    }

    //  마우스 휠로 시야각 조절 (작을수록 확대)
    private void HandleZoomInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || IsPointerOverUI()) { return; }

        float scroll = mouse.scroll.ReadValue().y * 0.01f;
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView - scroll * zoomSpeed, minFov, maxFov);
        }
    }


    //--------------- (6) ---------------
    //  <<< 내부 함수 >>>

    //  정면·기본 시야각으로 되돌린다
    private void ResetView()
    {
        yaw = 0f;
        pitch = 0f;
        isDragging = false;
        cam.fieldOfView = defaultFov;
        ApplyView();
    }

    //  현재 좌석 위치에 서서, 정면에서 yaw·pitch만큼 고개를 돌린 방향을 본다
    private void ApplyView()
    {
        Transform viewPoint = GetSeatViewPoint(currentSeat);
        if (viewPoint == null) { return; }

        transform.position = viewPoint.position;
        transform.rotation = viewPoint.rotation * Quaternion.Euler(pitch, yaw, 0f);
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}