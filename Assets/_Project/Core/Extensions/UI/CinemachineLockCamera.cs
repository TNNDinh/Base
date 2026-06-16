using Cinemachine;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Extensions.UI
{
    /// <summary>
    /// Lock camera cho thư viện Cinemachine
    /// </summary>
    [ExecuteInEditMode]
    [SaveDuringPlay]
    [AddComponentMenu("")]
    public class CinemachineLockCamera : CinemachineExtension
    {
        public bool IsLock_X;
        [ShowIf("IsLock_X", true)]
        public float m_XPosition;

        public bool IsLock_Y;
        [ShowIf("IsLock_Y", true)]
        public float m_YPosition;

        public bool IsLock_Z;
        [ShowIf("IsLock_Z", true)]
        public float m_ZPosition;

        protected override void PostPipelineStageCallback(
            CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage == CinemachineCore.Stage.Body)
            {

                var pos = state.RawPosition;
                if (IsLock_X)
                {
                    pos.x = m_XPosition;
                }
                if (IsLock_Y)
                {
                    pos.y = m_YPosition;
                }
                if (IsLock_Z)
                {
                    pos.z = m_ZPosition;
                }
                state.RawPosition = pos;
            }
        }
    }
}
