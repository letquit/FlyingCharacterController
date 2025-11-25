using System;
using UnityEngine;

/// <summary>
/// 飞行控制器类，用于控制角色在Unity中的飞行行为
/// </summary>
public class FlyController : MonoBehaviour
{
    public float moveSpeed;
    public float maxFloatHeight = 10;
    public float minFloatHeight;

    public Camera freeLookCamera;
    private float currentHeight;
    private Animator anim;
    private float xRotation;

    /// <summary>
    /// 初始化飞行控制器，在游戏对象启动时调用
    /// 设置初始高度、获取动画组件并锁定鼠标光标
    /// </summary>
    private void Start()
    {
        currentHeight = transform.position.y;
        anim = GetComponent<Animator>();
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// 每帧更新飞行控制逻辑
    /// 处理输入检测、角色移动和高度限制
    /// </summary>
    private void Update()
    {
        // 获取摄像机的X轴旋转角度
        xRotation = freeLookCamera.transform.rotation.eulerAngles.x;
        
        // 检测W键输入来控制飞行
        if (Input.GetKey(KeyCode.W))
        {
            MoveCharacter();
        }
        else
        {
            DisableMovement();
        }

        // 限制当前高度在最小和最大飞行高度之间
        currentHeight = Mathf.Clamp(transform.position.y, currentHeight, maxFloatHeight);
        transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);
    }
    
    /// <summary>
    /// 执行角色飞行移动逻辑
    /// 根据摄像机方向控制角色移动和旋转，并更新动画状态
    /// </summary>
    private void MoveCharacter()
    {
        // 获取摄像机前方水平方向向量，用于设置角色朝向
        Vector3 cameraForward = new Vector3(freeLookCamera.transform.forward.x, 0, freeLookCamera.transform.forward.z);
        transform.rotation = Quaternion.LookRotation(cameraForward);
        transform.Rotate(new Vector3(xRotation, 0, 0), Space.Self);
        
        // 激活飞行动画
        anim.SetBool("isFlying", true);

        // 计算飞行方向并向角色位置应用移动
        Vector3 forward = freeLookCamera.transform.forward;
        Vector3 flyDirection = forward.normalized;
        
        // 更新当前高度并限制在允许范围内
        currentHeight += flyDirection.y * moveSpeed * Time.deltaTime;
        currentHeight = Mathf.Clamp(currentHeight, minFloatHeight, maxFloatHeight);
        
        // 应用位置变化
        transform.position += flyDirection * moveSpeed * Time.deltaTime;
        transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);
    }
    
    /// <summary>
    /// 禁用角色移动时的处理逻辑
    /// 停止飞行动画并将角色旋转重置为默认状态
    /// </summary>
    private void DisableMovement()
    {
        // 停止飞行动画
        anim.SetBool("isFlying", false);
        // 重置角色旋转，只保留Y轴旋转
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
        
    }
}