using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/*
//  실내 시점 카메라. 운전석 위치에 고정한 채
//  마우스 드래그 = 둘러보기, 마우스 휠 = 시야각(FOV) 확대·축소
//  켜질 때마다 viewPoint의 위치·방향으로 초기화된다.
*/

[RequireComponent(typeof(Camera))]
public class InteriorCameraOLD : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 변수 >>>

    [Header("시점")]
    [Tooltip("운전석 눈높이 위치와 정면 방향")]
    public Transform viewPoint;

    [Header("둘러보기")]
    [Tooltip("마우스 드래그 회전 속도")]
    public float lookSpeed = 0.2f;

    [Tooltip("좌우 각도 제한 (정면 기준)")]
    public float minYaw = -120f;
    public float maxYaw = 120f;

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
    private float yaw;      //  정면 기준 좌우 각도
    private float pitch;    //  정면 기준 위아래 각도
    private bool isDragging = false;


    //--------------- (2) ---------------
    //  <<< Unity 이벤트 함수 >>>

    private void Awake()
    {
        cam = GetComponent<Camera>();
        defaultFov = cam.fieldOfView;

        if (viewPoint == null)
        {
            Debug.LogError($"[InteriorCamera] {name}: viewPoint이(가) 연결되지 않았습니다.", this);
        }
    }

    //  켜질 때마다 운전석 정면 시점으로 초기화
    private void OnEnable()
    {
        yaw = 0f;
        pitch = 0f;
        isDragging = false;
        cam.fieldOfView = defaultFov;
        ApplyView();
    }

    private void Update()
    {
        HandleLookInput();
        HandleZoomInput();
    }


    //--------------- (3) ---------------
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


    //--------------- (4) ---------------
    //  <<< 내부 함수 >>>

    //  viewPoint 위치에 서서, 정면에서 yaw·pitch만큼 고개를 돌린 방향을 본다
    private void ApplyView()
    {
        if (viewPoint == null) { return; }

        transform.position = viewPoint.position;
        transform.rotation = viewPoint.rotation * Quaternion.Euler(pitch, yaw, 0f);
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}