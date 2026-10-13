using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/*
//  메인 카메라. 차량 중심을 기준으로 궤도(Orbit)를 돈다.
//  마우스 드래그 = 회전, 마우스 휠 = 줌(거리), 방향키 = 회전
//  GoToView() 호출 시 지정된 지점으로 부드럽게 이동하고,
//  이동 중에 드래그·스크롤·방향키를 쓰면 이동을 취소하고 조작을 돌려준다.
*/

public class OrbitCamera : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 변수 >>>

    [Header("기준점")]
    [Tooltip("회전의 중심이 되는 대상 (차량 중심)")]
    public Transform target;

    [Tooltip("target에서 실제 기준점까지의 보정값 (target이 차 중심과 안 맞을 때)")]
    public Vector3 targetOffset;

    [Header("회전")]
    [Tooltip("마우스 드래그 회전 속도")]
    public float rotateSpeed = 0.3f;

    [Tooltip("방향키 회전 속도 (초당 각도)")]
    public float keyboardRotateSpeed = 90f;

    [Tooltip("위아래 각도 제한: 아래쪽 한계")]
    public float minPitch = -20f;

    [Tooltip("위아래 각도 제한: 위쪽 한계")]
    public float maxPitch = 60f;

    [Header("줌")]
    [Tooltip("마우스 휠 줌 속도")]
    public float zoomSpeed = 5f;
    public float minDistance = 2.5f;
    public float maxDistance = 12f;

    //[Header("바닥 아래로 못 내려가게 제한")]
    //public bool preventBelowFloor = true;
    //public float minCameraHeight = 0.3f;

    [Header("카메라 높이 제한")]
    [Tooltip("카메라 높이 제한 사용 여부")]
    public bool limitCameraHeight = true;

    [Tooltip("카메라가 내려갈 수 있는 최소 월드 Y 높이")]
    public float minCameraHeight = 0.3f;

    [Tooltip("카메라가 올라갈 수 있는 최대 월드 Y 높이")]
    public float maxCameraHeight = 5f;

    [Header("프리셋 이동")]
    [Tooltip("프리셋 지점까지 이동하는 시간(초)")]
    public float presetMoveDuration = 0.6f;

    private float currentDistance;
    private float yaw;      //  좌우 회전 (y축 중심)
    private float pitch;    //  상하 회전 (x축 중심)

    private bool isDragging = false;
    private Coroutine transitionRoutine;


    //--------------- (2) ---------------
    //  <<< Unity 이벤트 함수 >>>

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError($"[OrbitCamera] {name}: target이(가) 연결되지 않았습니다.", this);
            enabled = false;
            return;
        }

        //  현재 카메라 위치에서 yaw·pitch·거리를 계산한 뒤, 제한값을 적용한 위치로 맞춘다
        SyncOrbitFromCurrentTransform();
        UpdateCameraPosition();
    }

    private void Update()
    {
        HandleDragInput();
        HandleZoomInput();
        HandleKeyboardInput();
    }

    //  다른 카메라로 전환되어 꺼질 때, 진행 중이던 상태를 정리한다
    private void OnDisable()
    {
        CancelTransition();
        isDragging = false;
    }


    //--------------- (3) ---------------
    //  <<< 입력 처리 >>>

    //  마우스 드래그로 회전
    private void HandleDragInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) { return; }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            //  UI를 누를 때는 회전하지 않는다
            if (IsPointerOverUI()) { return; }
            CancelTransition();
            isDragging = true;
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (!isDragging) { return; }

        //  한 프레임 동안 마우스가 움직인 양
        Vector2 delta = mouse.delta.ReadValue();

        if (delta.sqrMagnitude > 0.0001f)
        {
            yaw += delta.x * rotateSpeed;
            pitch = Mathf.Clamp(pitch - delta.y * rotateSpeed, minPitch, maxPitch);
            UpdateCameraPosition();
        }
    }

    //  마우스 휠로 거리 줌
    private void HandleZoomInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || IsPointerOverUI()) { return; }

        //  휠을 위로 올리면 양수, 아래로 내리면 음수
        float scroll = mouse.scroll.ReadValue().y * 0.01f;

        if (Mathf.Abs(scroll) > 0.0001f)
        {
            CancelTransition();

            //  양수(휠 위로) → 확대 → 거리 감소
            currentDistance = Mathf.Clamp(currentDistance - scroll * zoomSpeed, minDistance, maxDistance);
            UpdateCameraPosition();
        }
    }

    //  방향키로 회전 (← → : 좌우로 돌기, ↑ ↓ : 위아래로 보기)
    private void HandleKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) { return; }

        float horizontal = 0f;
        float vertical = 0f;

        if (keyboard.leftArrowKey.isPressed) { horizontal += 1f; }
        if (keyboard.rightArrowKey.isPressed) { horizontal -= 1f; }
        if (keyboard.upArrowKey.isPressed) { vertical += 1f; }
        if (keyboard.downArrowKey.isPressed) { vertical -= 1f; }

        if (horizontal == 0f && vertical == 0f) { return; }

        CancelTransition();

        ///  Time.deltaTime을 곱해야 프레임 속도와 상관없이 "초당 keyboardRotateSpeed도"로 돈다
        float step = keyboardRotateSpeed * Time.deltaTime;
        yaw += horizontal * step;
        pitch = Mathf.Clamp(pitch + vertical * step, minPitch, maxPitch);
        UpdateCameraPosition();
    }


    //--------------- (4) ---------------
    //  <<< 프리셋 이동 >>>

    //  CameraViewController가 호출한다: 지정 지점으로 부드럽게 이동
    public void GoToView(Transform viewPoint)
    {
        if (viewPoint == null) { return; }

        CancelTransition();

        //  연습 버전 버그 수정: 결과를 저장해야 CancelTransition에서 멈출 수 있다
        transitionRoutine = StartCoroutine(TransitionTo(viewPoint.position, viewPoint.rotation));
    }

    private IEnumerator TransitionTo(Vector3 targetPosition, Quaternion targetRotation)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;
        float elapsed = 0f;

        while (elapsed < presetMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / presetMoveDuration);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;
        SyncOrbitFromCurrentTransform();
        transitionRoutine = null;
    }

    //  진행 중인 프리셋 이동을 멈춘다
    private void CancelTransition()
    {
        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
        }
    }


    //--------------- (5) ---------------
    //  <<< 위치 계산 >>>

    //  현재 yaw·pitch·거리로 카메라 위치를 계산해 적용한다
    private void UpdateCameraPosition()
    {
        if (target == null) { return; }

        Vector3 center = target.position + targetOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        //  기준점에서 뒤쪽으로 currentDistance만큼 떨어진 위치를 rotation만큼 돌린다
        Vector3 newPosition = center + rotation * new Vector3(0f, 0f, -currentDistance);

        //if (preventBelowFloor && newPosition.y < minCameraHeight)
        //{
        //    newPosition.y = minCameraHeight;
        //}

        if (limitCameraHeight)
        {
            newPosition.y = Mathf.Clamp(
                newPosition.y,
                minCameraHeight,
                maxCameraHeight
            );
        }

        transform.position = newPosition;
        transform.LookAt(center);
    }

    //  현재 카메라 위치·회전에서 yaw·pitch·거리를 거꾸로 계산한다
    private void SyncOrbitFromCurrentTransform()
    {
        if (target == null) { return; }

        Vector3 fromCenter = transform.position - (target.position + targetOffset);
        currentDistance = Mathf.Clamp(fromCenter.magnitude, minDistance, maxDistance);

        Quaternion lookRotation = Quaternion.LookRotation(-fromCenter.normalized);
        yaw = lookRotation.eulerAngles.y;
        pitch = Mathf.Clamp(NormalizeAngle(lookRotation.eulerAngles.x), minPitch, maxPitch);
    }

    //  0~360도를 -180~180도로 바꾼다 (350도 → -10도)
    private float NormalizeAngle(float angle)
    {
        if (angle > 180f) { angle -= 360f; }
        return angle;
    }

    //  마우스가 UI 위에 있는지 확인
    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}