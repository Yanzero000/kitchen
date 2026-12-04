using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : KitchenObjectHolder
{
    public static Player Instance { get; private set; }

    [SerializeField] private float moveSpeed = 7;
    [SerializeField] private float rotateSpeed = 10;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask counterLayerMask;
    [SerializeField] private float interactDistance = 2f;

    private bool isWalking = false;
    private BaseCounter selectedCounter;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
        gameInput.OnOperateAction += GameInput_OnOperateAction;
    }

    private void OnDestroy()
    {
        // 静态引用不清理，切回主菜单后旧引用还在，容易在下次进游戏时出问题
        if (Instance == this) Instance = null;
        if (gameInput != null)
        {
            gameInput.OnInteractAction -= GameInput_OnInteractAction;
            gameInput.OnOperateAction -= GameInput_OnOperateAction;
        }
    }


    private void Update()
    {
        if (gameInput == null) return;
        HandleInteraction();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }
    public bool IsWalking
    {
        get
        {
            return isWalking;
        }
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        selectedCounter?.Interact(this);
    }

    private void GameInput_OnOperateAction(object sender, System.EventArgs e)
    {
        selectedCounter?.InteractOperate(this);
    }

    private void HandleMovement()
    {
        Vector3 direction = gameInput.GetMovementDirectionNormalized();

        isWalking = direction != Vector3.zero;

        // 移动和旋转拆开：位置永远按输入位移（每帧只算一次），旋转只在有输入时才处理
        if (isWalking)
        {
            // 输入已归一化，但斜向移动时也要保持水平面内移动
            Vector3 moveDir = new Vector3(direction.x, 0f, direction.z);
            if (moveDir.sqrMagnitude > 0.0001f)
            {
                moveDir.Normalize();
                transform.position += moveDir * Time.deltaTime * moveSpeed;
                RotateTowards(moveDir);
            }
        }
    }

    /// <summary>
    /// 把角色朝向平滑转向目标方向。
    /// 原实现的 bug：transform.forward = Slerp(forward, direction, dt*rotateSpeed)，
    /// Slerp 的 t 是"插值比例"而不是"旋转步长"，并且每帧都以当前朝向为新起点，
    /// 于是永远差一点点、永远转不完，导致松手后角色原地不停自转。
    /// </summary>
    private void RotateTowards(Vector3 targetDir)
    {
        Vector3 currentForward = transform.forward;
        currentForward.y = 0f;
        if (currentForward.sqrMagnitude < 0.0001f)
        {
            currentForward = targetDir;
        }
        currentForward.Normalize();

        // 已经基本对齐，直接吸附并退出，彻底消除抖动和无限自转
        if (Vector3.Angle(currentForward, targetDir) < 0.5f)
        {
            transform.rotation = Quaternion.LookRotation(targetDir, Vector3.up);
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(targetDir, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * 90f * Time.deltaTime); // rotateSpeed 仍然按"倍率"理解，10 倍 => 900°/s
    }

    private void HandleInteraction()
    {
        // 射线起点抬到玩家胸口高度。玩家根部在 y=0，原代码从脚底往前打，
        // 很容易擦地或打不到台面碰撞体（台面 BoxCollider 中心 y≈0.63、高 1.34）。
        Vector3 rayOrigin = transform.position + Vector3.up * 0.6f;

        // 用 QueryTriggerInteraction.Ignore 避免被触发器（指示箭头、进度条 UI 等）挡住。
        if (Physics.Raycast(rayOrigin, transform.forward, out RaycastHit hitinfo,
                interactDistance, counterLayerMask, QueryTriggerInteraction.Ignore))
        {
            if (hitinfo.transform.TryGetComponent<BaseCounter>(out BaseCounter counter))
            {
                SetSelectedCounter(counter);
            }
            else
            {
                // 命中的可能是子碰撞体，往父级再找一次 BaseCounter
                SetSelectedCounter(hitinfo.transform.GetComponentInParent<BaseCounter>());
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    public void SetSelectedCounter(BaseCounter counter)
    {
        if (counter != selectedCounter)
        {
            selectedCounter?.CancelSelect();
            counter?.SelectCounter();

            this.selectedCounter = counter;
        }
    }
}
