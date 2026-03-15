using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    private Animator animator;
    [Header("移动")]
    public float moveSpeed = 5f;          // 最大移动速度
    public float acceleration = 10f;      // 加速度
    public float rotationSpeed = 360f;    // 转向速度 (度/秒)

    private CharacterController controller;
    private Vector3 currentVelocity;

    void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A D
        float v = Input.GetAxisRaw("Vertical");   // W S

        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        if (inputDir.magnitude > 0.01f)
        {
            // 1. 计算目标旋转
            Quaternion targetRotation = Quaternion.LookRotation(inputDir);

            // 2. 平滑旋转
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // 3. 加速移动
            Vector3 targetVelocity = inputDir * moveSpeed;
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                targetVelocity,
                acceleration * Time.deltaTime
            );
        }
        else
        {
            // 没输入时减速
            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                Vector3.zero,
                acceleration * Time.deltaTime
            );
        }
        if(PlayerAttack.instance.isAttack)
        {
            currentVelocity /= 2;
        }
        // 4. 移动角色
        if(currentVelocity.magnitude > 0.5f)
        {
            animator.SetBool("Move", true);
        }
        else
        {
            animator.SetBool("Move", false);
        }
        controller.Move(currentVelocity * Time.deltaTime);
    }
    public void step()
    {
        
    }
}