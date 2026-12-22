using UnityEngine;
using UnityEngine.Animations.Rigging;

public class FootIKController : MonoBehaviour
{
    [Header("足のボーン")]
    [SerializeField] private Transform leftFoot;
    [SerializeField] private Transform rightFoot;

    [Header("IK Target")]
    [SerializeField] private Transform leftTarget;
    [SerializeField] private Transform rightTarget;

    [Header("腰の設定")]
    [SerializeField] private Transform hips;
    [SerializeField] private Transform pelvisTarget;
    [SerializeField] private float maxPelvisDrop = 0.3f;

    [Header("Rig")]
    [SerializeField] private Rig footRig;

    [Header("Raycastの設定")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayHeight = 0.5f;
    [SerializeField] private float rayDistance = 1.5f;

    [Header("IKの設定")]
    [SerializeField] private float footOffset = 0.1f;
    [SerializeField] private float smoothSpeed = 10f;

    private CharacterController controller;
    private Vector3 initialPelvisPosition;
    private float pelvisOffset;

    private Quaternion leftBaseRotation;
    private Quaternion rightBaseRotation;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        footRig.weight = 0f;
    }

    private void LateUpdate()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        // 移動中や空中ではIKを無効にする
        if (velocity.magnitude > 0.1f || !controller.isGrounded)
        {
            footRig.weight = 0f;
            pelvisOffset = 0f;
            return;
        }

        // IKを有効にする前に足の位置を取得する
        if (footRig.weight == 0f)
        {
            leftTarget.position = leftFoot.position;
            rightTarget.position = rightFoot.position;

            leftTarget.rotation = leftFoot.rotation;
            rightTarget.rotation = rightFoot.rotation;

            leftBaseRotation = leftFoot.rotation;
            rightBaseRotation = rightFoot.rotation;

            initialPelvisPosition = transform.InverseTransformPoint(hips.position);
        }

        // 左右の足の高さを補正
        bool leftHit = UpdateFootIK(leftTarget, leftBaseRotation);
        bool rightHit = UpdateFootIK(rightTarget, rightBaseRotation);

        // 腰の高さを補正
        if (leftHit && rightHit)
        {
            UpdatePelvis();
        }

        footRig.weight = Mathf.MoveTowards(footRig.weight, 1f, Time.deltaTime * smoothSpeed);
    }

    private bool UpdateFootIK(Transform target, Quaternion baseRotation)
    {
        Vector3 origin = target.position + Vector3.up * rayHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayDistance, groundLayer))
        {
            // 足首の高さを考慮する
            Vector3 targetPosition = hit.point;
            targetPosition.y += footOffset;

            // Targetを滑らかに移動する
            target.position = Vector3.Lerp(target.position, targetPosition, Time.deltaTime * smoothSpeed);

            // 地面の傾斜に合わせた回転
            Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            Quaternion targetRotation = slopeRotation * baseRotation;

            // 足の角度を滑らかに変更
            target.rotation = Quaternion.Slerp(target.rotation, targetRotation, Time.deltaTime * smoothSpeed);

            Debug.DrawLine(origin, hit.point, Color.green);

            return true;
        }
        Debug.DrawRay(origin, Vector3.down * rayDistance, Color.red);

        return false;
    }

    private void UpdatePelvis()
    {
        // 左右の足の高さの差を取得
        float heightDifference = Mathf.Abs(leftTarget.position.y - rightTarget.position.y);

        // 腰を下げる量を制限する
        float targetOffset = Mathf.Min(heightDifference, maxPelvisDrop);

        pelvisOffset = Mathf.Lerp(pelvisOffset, targetOffset, Time.deltaTime * smoothSpeed);

        Vector3 pelvisPosition = transform.TransformPoint(initialPelvisPosition);

        pelvisPosition.y -= pelvisOffset;

        pelvisTarget.position = pelvisPosition;
    }
}
