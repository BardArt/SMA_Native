using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.SoftBody
{
    public class SoftBodyJiggleDriver
    {
        public readonly Transform driven;
        public readonly Transform anchor;
        public Vector3 restLocalPos;
        public float smoothTime;

        private Vector3 m_worldVel;

        public SoftBodyJiggleDriver(Transform driven, Transform anchor, float smoothTime)
        {
            this.driven = driven;
            this.anchor = anchor;
            this.smoothTime = Mathf.Max(0.0001f, smoothTime);
            restLocalPos = anchor.InverseTransformPoint(driven.position);
        }

        public bool IsValid()
        {
            return driven != null && anchor != null;
        }

        public void Integrate(float dt)
        {
            Vector3 target = anchor.TransformPoint(restLocalPos);
            driven.position = Vector3.SmoothDamp(driven.position, target, ref m_worldVel, smoothTime, float.PositiveInfinity, dt);
        }
    }
}
