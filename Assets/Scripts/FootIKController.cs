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
            return;
        }

        // IKを有効にする前に足の位置を取得する
        if (footRig.weight == 0f)
        {
            leftTarget.position = leftFoot.position;
            rightTarget.position = rightFoot.position;
        }

        UpdateFootIK(leftTarget);
        UpdateFootIK(rightTarget);

        footRig.weight = Mathf.MoveTowards(footRig.weight, 1f, Time.deltaTime * smoothSpeed);
    }

    private void UpdateFootIK(Transform target)
    {
        Vector3 origin = target.position + Vector3.up * rayHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayDistance, groundLayer))
        {
            // 足首の高さを考慮する
            Vector3 targetPosition = hit.point;
            targetPosition.y += footOffset;

            // Targetを滑らかに移動する
            target.position = Vector3.Lerp(target.position, targetPosition, Time.deltaTime * smoothSpeed);

            Debug.DrawRay(origin, Vector3.down * rayDistance, Color.red);
        }
    }
}
