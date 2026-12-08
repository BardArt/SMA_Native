using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public struct AmbientPidState
	{
		public double errSum;
		public double error;
		public float lastInput;
		public float dtStepNext;
		public float delta;
	}

	public static class AmbientPidPort
	{
		public const float dtStep = 0.01f;
		public const float dtMax = 1f;

		public static float Clamp(float v, float a, float b)
		{
			return v < a ? a : (v > b ? b : v);
		}

		public static float Min(float a, float b)
		{
			return a < b ? a : b;
		}

		public static float Compute(ref AmbientPidState s, float input, float target, float kp, float ki, float limMin, float limMax, float dt, float timeScale)
		{
			if (dt == 0f || timeScale <= 0f)
			{
				return input;
			}
			if (dt > dtMax)
			{
				s.errSum = 0.0;
				return target;
			}
			dt *= timeScale;
			float num = ki * (float)s.errSum + kp * (float)s.error;
			target = Clamp(target, limMin, limMax);
			if (input + num * 2f > limMax)
			{
				target -= (float)s.errSum;
				s.errSum = 0.0;
			}
			if (input + num * 2f < limMin)
			{
				target += (float)s.errSum;
				s.errSum = 0.0;
			}
			dt += s.dtStepNext;
			s.dtStepNext = 0f;
			float num2 = Min(dtStep * timeScale, dtStep);
			while (dt >= num2)
			{
				float num3 = s.lastInput;
				s.error = (double)(target - num3) * (double)num2;
				s.errSum += s.error;
				if (ki == 0f)
				{
					s.errSum = 0.0;
				}
				s.delta = kp * (float)s.error + ki * (float)s.errSum;
				num3 = Clamp(num3 + s.delta, limMin, limMax);
				dt -= num2;
				s.lastInput = num3;
			}
			s.dtStepNext += dt;
			return s.lastInput + s.delta * (s.dtStepNext / num2);
		}
	}

	public struct AmbientParams
	{
		public float motionFactor;
		public float innerMaxDistance;
		public float outerMaxDistance;
		public float inflate;
		public float stretch;
		public float stretchMinSpeed;
		public float stretchMax;
		public float damping;
		public float bouncing;
		public float torqueAmplitude;
		public float torqueMax;
		public float torqueDamping;
		public float torqueBouncing;
		public float velocityHighPass;
		public float2 gravityInOut;
		public float globalSmooth;
		public float rotationAngle;
		public float3 rotationAxis;
		public float3 worldOffset;
		public float3 localOffset;
		public float timeScale;
		public float teleportDistance;
		public float teleportSpeed;
	}

	public struct AmbientState
	{
		public byte initialized;
		public float3 center;
		public float3 lastPosition;
		public float3 lastForward;
		public float3 lastRight;
		public float3 speed;
		public float3 lastSpeed;
		public float3 speedAvg;
		public float3 speedStretch;
		public float stretch;
		public float3 sensorDirection;
		public float3 motionDirection;
		public float3 lastMotionDirection;
		public float motionTorqueForce;
		public float3 torqueAxis;
		public float centripetalForce;
		public AmbientPidState pidX;
		public AmbientPidState pidY;
		public AmbientPidState pidZ;
		public AmbientPidState torqueForcePid;
		public AmbientPidState torqueAxisPidX;
		public AmbientPidState torqueAxisPidY;
		public AmbientPidState torqueAxisPidZ;
	}

	[BurstCompile]
	public struct AmbientSensorJob : IJobParallelForTransform
	{
		public float dt;
		public float3 gravity;

		[ReadOnly]
		public NativeArray<AmbientParams> Params;

		public NativeArray<AmbientState> State;

		public void Execute(int index, TransformAccess transform)
		{
			AmbientParams p = Params[index];
			AmbientState s = State[index];

			float3 pos = transform.position;
			quaternion rot = transform.rotation;
			float3 forward = math.mul(rot, new float3(0f, 0f, 1f));
			float3 right = math.mul(rot, new float3(1f, 0f, 0f));
			float3 lossyScale = transform.localToWorldMatrix.lossyScale;
			float scaleFactor = (lossyScale.x + lossyScale.y + lossyScale.z) / 3f;

			if (s.initialized == 0)
			{
				s.initialized = 1;
				s.lastPosition = pos;
				s.lastForward = forward;
				s.lastRight = right;
				s.speed = float3.zero;
				s.lastSpeed = float3.zero;
				s.speedAvg = float3.zero;
				s.speedStretch = float3.zero;
				s.stretch = 0f;
				s.sensorDirection = float3.zero;
				s.motionDirection = float3.zero;
				s.lastMotionDirection = float3.zero;
				s.motionTorqueForce = 0f;
				s.torqueAxis = float3.zero;
				s.pidX = default(AmbientPidState);
				s.pidY = default(AmbientPidState);
				s.pidZ = default(AmbientPidState);
				s.torqueForcePid = default(AmbientPidState);
				s.torqueAxisPidX = default(AmbientPidState);
				s.torqueAxisPidY = default(AmbientPidState);
				s.torqueAxisPidZ = default(AmbientPidState);
			}
			else if (p.velocityHighPass > 0f)
			{
				float dist = math.length(pos - s.lastPosition);
				if (dist > p.teleportDistance && (dt <= 0f || dist / dt > p.teleportSpeed))
				{
					s.lastPosition = pos;
					s.lastForward = forward;
					s.lastRight = right;
					s.speed = float3.zero;
					s.lastSpeed = float3.zero;
					s.speedAvg = float3.zero;
					s.speedStretch = float3.zero;
					s.stretch = 0f;
					s.sensorDirection = float3.zero;
					s.motionDirection = float3.zero;
					s.lastMotionDirection = float3.zero;
					s.motionTorqueForce = 0f;
					s.torqueAxis = float3.zero;
					s.pidX = default(AmbientPidState);
					s.pidY = default(AmbientPidState);
					s.pidZ = default(AmbientPidState);
					s.torqueForcePid = default(AmbientPidState);
					s.torqueAxisPidX = default(AmbientPidState);
					s.torqueAxisPidY = default(AmbientPidState);
					s.torqueAxisPidZ = default(AmbientPidState);
				}
			}

			s.center = pos;
			float scaledDt = dt * p.timeScale;
			if (scaledDt > 0f)
			{
				s.speed = (s.lastPosition - pos) / scaledDt;
			}
			if (p.velocityHighPass > 0f && dt > 0f)
			{
				float a = math.saturate(1f - math.exp(-dt / p.velocityHighPass));
				s.speedAvg = math.lerp(s.speedAvg, s.speed, a);
				s.speed -= s.speedAvg;
			}

			float speedMag = math.length(s.speed);
			float3 speedDir = speedMag > 1e-6f ? (s.speed / speedMag) : float3.zero;
			if (speedMag > p.stretchMinSpeed)
			{
				s.speedStretch = math.lerp(s.speedStretch, speedDir * (speedMag - p.stretchMinSpeed), math.saturate(dt * 2f * p.timeScale));
			}
			else
			{
				s.speedStretch = math.lerp(s.speedStretch, float3.zero, math.saturate(dt * 2f * p.timeScale));
			}
			float ssMag = math.length(s.speedStretch);
			if (ssMag > p.stretchMax && ssMag > 1e-6f)
			{
				s.speedStretch = (s.speedStretch / ssMag) * p.stretchMax;
			}

			float lastSpeedMag = math.length(s.lastSpeed);
			float3 lastSpeedDir = lastSpeedMag > 1e-6f ? (s.lastSpeed / lastSpeedMag) : float3.zero;
			if (math.dot(speedDir, lastSpeedDir) > 0f)
			{
				s.stretch = math.lerp(s.stretch, p.stretch, math.saturate(dt * 10f * p.timeScale));
			}
			else
			{
				s.stretch = math.lerp(s.stretch, 0f, math.saturate(dt * 1f * p.timeScale));
			}

			float sdMag = math.length(s.sensorDirection);
			float3 sdNorm = sdMag > 1e-6f ? (s.sensorDirection / sdMag) : float3.zero;
			float t = (math.dot(forward, sdNorm) + 1f) * 0.5f;
			float maxDist = math.lerp(p.innerMaxDistance, p.outerMaxDistance, t) * scaleFactor;
			float3 target = s.speed * p.motionFactor * 0.1f;
			float targetMag = math.length(target);
			if (targetMag > maxDist && targetMag > 1e-6f)
			{
				target = (target / targetMag) * maxDist;
			}

			s.sensorDirection.x = AmbientPidPort.Compute(ref s.pidX, s.sensorDirection.x, target.x, p.damping, p.bouncing, -maxDist, maxDist, dt, p.timeScale);
			s.sensorDirection.y = AmbientPidPort.Compute(ref s.pidY, s.sensorDirection.y, target.y, p.damping, p.bouncing, -maxDist, maxDist, dt, p.timeScale);
			s.sensorDirection.z = AmbientPidPort.Compute(ref s.pidZ, s.sensorDirection.z, target.z, p.damping, p.bouncing, -maxDist, maxDist, dt, p.timeScale);

			float angVel = 0f;
			if (dt > 0f)
			{
				float dotR = math.clamp(math.dot(math.normalizesafe(s.lastRight), math.normalizesafe(right)), -1f, 1f);
				angVel = math.degrees(math.acos(dotR)) / dt;
			}
			float torqueTarget = AmbientPidPort.Clamp(angVel * p.torqueAmplitude, -p.torqueMax, p.torqueMax);
			float torqueForce = AmbientPidPort.Compute(ref s.torqueForcePid, 0f, torqueTarget, p.torqueDamping, p.torqueBouncing, float.MinValue, float.MaxValue, dt, 1f);
			torqueForce = AmbientPidPort.Clamp(torqueForce, -p.torqueMax, p.torqueMax);

			float3 axisTarget = math.normalizesafe(math.cross(s.lastForward, forward) + math.cross(s.lastRight, right));
			float3 tAxis;
			tAxis.x = AmbientPidPort.Compute(ref s.torqueAxisPidX, 0f, axisTarget.x, p.torqueDamping, p.torqueBouncing, float.MinValue, float.MaxValue, dt, 1f);
			tAxis.y = AmbientPidPort.Compute(ref s.torqueAxisPidY, 0f, axisTarget.y, p.torqueDamping, p.torqueBouncing, float.MinValue, float.MaxValue, dt, 1f);
			tAxis.z = AmbientPidPort.Compute(ref s.torqueAxisPidZ, 0f, axisTarget.z, p.torqueDamping, p.torqueBouncing, float.MinValue, float.MaxValue, dt, 1f);
			torqueForce *= math.dot(tAxis, forward);

			s.lastForward = forward;
			s.lastRight = right;
			s.lastPosition = pos;
			s.lastSpeed = s.speed;

			float3 localOff = math.mul(rot, p.localOffset);
			s.motionDirection = s.sensorDirection + p.worldOffset + localOff;

			float3 gravTorqueAxis = float3.zero;
			float gravTorqueForce = 0f;
			float3 gravDisp = float3.zero;
			if (math.lengthsq(p.gravityInOut) > 0f)
			{
				float gMag = math.length(gravity);
				float3 gNorm = gMag > 1e-6f ? (gravity / gMag) : float3.zero;
				float d = math.dot(gNorm, forward);
				gravDisp = gNorm * math.lerp(p.gravityInOut.x, p.gravityInOut.y, (d + 1f) * 0.5f) * gMag;
				gravTorqueAxis = math.cross(gNorm, forward);
				gravTorqueForce = (1f - d * d) * math.lerp(d, 1f, d * d);
			}

			s.motionDirection += gravDisp * scaleFactor;
			s.centripetalForce = p.inflate;
			s.torqueAxis = tAxis + gravTorqueAxis + math.mul(rot, p.rotationAxis);
			s.motionTorqueForce = torqueForce + gravTorqueForce + p.rotationAngle;
			s.motionDirection = math.lerp(s.motionDirection, s.lastMotionDirection, math.saturate(dt * p.globalSmooth));
			s.lastMotionDirection = s.motionDirection;

			State[index] = s;
		}
	}
}
