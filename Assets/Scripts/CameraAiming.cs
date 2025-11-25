using System;
using Cinemachine;
using UnityEngine;

/// <summary>
/// 相机瞄准控制类，用于控制Cinemachine自由视角相机的缩放和偏移功能
/// </summary>
public class CameraAiming : MonoBehaviour
{
    public CinemachineFreeLook freeLookCamera;
    public float zoomSpeed = 5f;
    public float startFOV;
    public float zoomedOutFOV;

    public float offSetStart;
    public float offSetEnd;

    private float targetFOV;
    private float targetOffset;
    private bool isZoomingOut;

    /// <summary>
    /// 初始化相机瞄准组件，在游戏开始时设置初始视野和偏移值
    /// </summary>
    private void Start()
    {
        targetFOV = startFOV;
        targetOffset = offSetStart;
    }
    
    /// <summary>
    /// 每帧更新相机的缩放和偏移状态，根据按键输入实现相机的平滑过渡效果
    /// </summary>
    private void Update()
    {
        // 检测是否按下W键进行缩放操作
        isZoomingOut = Input.GetKey(KeyCode.W);
        
        // 根据缩放状态设置目标视野和偏移值
        targetFOV = isZoomingOut ? zoomedOutFOV : startFOV;
        targetOffset = isZoomingOut ? offSetEnd : offSetStart;

        // 使用插值计算新的视野和偏移值，实现平滑过渡效果
        float newFOV = Mathf.Lerp(freeLookCamera.m_Orbits[1].m_Radius, targetFOV, Time.deltaTime * zoomSpeed);
        float newOffset =
            Mathf.Lerp(freeLookCamera.GetRig(1).GetCinemachineComponent<CinemachineComposer>().m_TrackedObjectOffset.x,
                targetOffset, Time.deltaTime * zoomSpeed);

        // 应用计算后的新视野和偏移值到相机组件
        CinemachineComposer composer = freeLookCamera.GetRig(1).GetCinemachineComponent<CinemachineComposer>();
        composer.m_TrackedObjectOffset.x = newOffset;
        freeLookCamera.m_Orbits[1].m_Radius = newFOV;
    }
}