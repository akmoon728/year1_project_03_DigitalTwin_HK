using UnityEngine;

/*
//  자동 회전 전용 카메라. 켜져 있는 동안 차량 주위를 일정 속도로 돈다.
//  CameraViewController의 AUTO ROTATE 버튼이 켜고 끈다.
*/

public class TurntableCamera : MonoBehaviour
{
    //--------------- (1) ---------------
    //  <<< 변수 >>>

    [Header("기준점")]
    [Tooltip("회전의 중심이 되는 대상 (차량 중심)")]
    public Transform target;

    [Tooltip("target에서 실제 기준점까지의 보정값")]
    public Vector3 targetOffset;

    [Header("궤도")]
    [Tooltip("차량 중심에서 카메라까지의 거리")]
    public float distance = 7f;

    [Tooltip("내려다보는 각도 (0 = 수평)")]
    public float pitch = 15f;

    [Tooltip("초당 회전 각도 (음수면 반대 방향)")]
    public float rotateSpeed = 20f;

    private float yaw;


    //--------------- (2) ---------------
    //  <<< 함수 >>>

    private void Awake()
    {
        if (target == null)
        {
            Debug.LogError($"[TurntableCamera] {name}: target이(가) 연결되지 않았습니다.", this);
            enabled = false;
            return;
        }

        //  처음 놓인 위치를 기준으로 시작 각도를 잡는다
        Vector3 fromCenter = transform.position - (target.position + targetOffset);
        yaw = Quaternion.LookRotation(-fromCenter).eulerAngles.y;
    }

    ///  LateUpdate: 모든 Update가 끝난 뒤 실행된다. 카메라는 보통 여기서 움직인다.
    private void LateUpdate()
    {
        yaw += rotateSpeed * Time.deltaTime;

        Vector3 center = target.position + targetOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        transform.position = center + rotation * new Vector3(0f, 0f, -distance);
        transform.LookAt(center);
    }
}