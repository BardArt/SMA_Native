using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	public class SistemaLocalDePuntosElasticosDeInternal : SystemaLocalConUsuarios<SistemaLocalDePuntosElasticosDeInternal, SistemaLocalDePuntosElasticosDeInternal.IUser>
	{
		private const int InlineReadLimit = 32;

		[Serializable]
		public class ConfigElastic
		{
			[Range(1f, 10f)]
			public int loops = 2;

			public float rootSmoothTime = 0.1f;

			public float previusSmoothTime = 0.1f;

			public float nextSmoothTime = 0.1f;

			public float collisionForce = 20f;
		}

		public interface IUser : IUserDeSystemaLocal<SistemaLocalDePuntosElasticosDeInternal>, IUserDeSystema<SistemaLocalDePuntosElasticosDeInternal>, IUserDeSystema, IUserDeSystemaLocal
		{
			float worldRadius { get; }
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		public struct CollidePointsJob : IJob
		{
			[ReadOnly]
			public NativeReference<float>.ReadOnly fixedDeltaTime;

			[ReadOnly]
			public NativeReference<int>.ReadOnly iterationsCount;

			[ReadOnly]
			public NativeReference<float>.ReadOnly collisionForce;

			[ReadOnly]
			public NativeArray<int4>.ReadOnly holeIndex_HolePrevNext;

			[ReadOnly]
			public NativeArray<int>.ReadOnly nextIndexDePointIndex;

			[ReadOnly]
			public NativeArray<float>.ReadOnly worldRadius;

			public NativeArray<float3> currentNextWorldPosition;

			public NativeArray<float3> currentPointWorldPosition;

			public void Execute()
			{
				float num = fixedDeltaTime.Value / (float)iterationsCount.Value;
				float stepVel = collisionForce.Value * num;
				for (int num2 = currentPointWorldPosition.Length - 1; num2 >= 0; num2--)
				{
					int num3 = holeIndex_HolePrevNext[num2][0];
					for (int num4 = num2 - 1; num4 >= 0; num4--)
					{
						int num5 = holeIndex_HolePrevNext[num4][0];
						if (num3 != num5)
						{
							bool num6 = holeIndex_HolePrevNext[num2][3] != 0;
							bool flag = holeIndex_HolePrevNext[num4][3] != 0;
							int num7 = nextIndexDePointIndex[num2];
							int num8 = nextIndexDePointIndex[num4];
							float3 p0a = currentPointWorldPosition[num2];
							float3 p1a = ((!num6) ? p0a : ((num7 >= 0) ? currentPointWorldPosition[num7] : currentNextWorldPosition[num2]));
							float3 p0b = currentPointWorldPosition[num4];
							float3 p1b = ((!flag) ? p0b : ((num8 >= 0) ? currentPointWorldPosition[num8] : currentNextWorldPosition[num4]));
							SolveCapsuleCapsule_Burst(stepVel, ref p0a, ref p1a, worldRadius[num2], ref p0b, ref p1b, worldRadius[num4]);
							currentPointWorldPosition[num2] = p0a;
							currentPointWorldPosition[num4] = p0b;
							if (num7 >= 0)
							{
								currentPointWorldPosition[num7] = p1a;
							}
							if (num8 >= 0)
							{
								currentPointWorldPosition[num8] = p1b;
							}
						}
					}
				}
			}

			public static void SolveCapsuleCapsule_Burst(float stepVel, ref float3 p0a, ref float3 p1a, float radiusA, ref float3 p0b, ref float3 p1b, float radiusB)
			{
				SolveCapsuleCapsule(ref p0a, ref p1a, radiusA, ref p0b, ref p1b, radiusB, stepVel);
			}

			private static void ClosestPtSegmentSegment(float3 p1, float3 q1, float3 p2, float3 q2, out float3 c1, out float3 c2)
			{
				float3 @float = q1 - p1;
				float3 float2 = q2 - p2;
				float3 y = p1 - p2;
				float num = math.dot(@float, @float);
				float num2 = math.dot(float2, float2);
				float num3 = math.dot(float2, y);
				if (num <= 1E-06f && num2 <= 1E-06f)
				{
					c1 = p1;
					c2 = p2;
					return;
				}
				float num4;
				float num5;
				if (num <= 1E-06f)
				{
					num4 = 0f;
					num5 = math.clamp(num3 / num2, 0f, 1f);
				}
				else
				{
					float num6 = math.dot(@float, y);
					if (num2 <= 1E-06f)
					{
						num5 = 0f;
						num4 = math.clamp((0f - num6) / num, 0f, 1f);
					}
					else
					{
						float num7 = math.dot(@float, float2);
						float num8 = num * num2 - num7 * num7;
						num4 = ((num8 == 0f) ? 0f : math.clamp((num7 * num3 - num6 * num2) / num8, 0f, 1f));
						num5 = (num7 * num4 + num3) / num2;
						if (num5 < 0f)
						{
							num5 = 0f;
							num4 = math.clamp((0f - num6) / num, 0f, 1f);
						}
						else if (num5 > 1f)
						{
							num5 = 1f;
							num4 = math.clamp((num7 - num6) / num, 0f, 1f);
						}
					}
				}
				c1 = p1 + @float * num4;
				c2 = p2 + float2 * num5;
			}

			private static void SolveCapsuleCapsule(ref float3 p0a, ref float3 p1a, float radiusA, ref float3 p0b, ref float3 p1b, float radiusB, float stepVel)
			{
				ClosestPtSegmentSegment(p0a, p1a, p0b, p1b, out var c, out var c2);
				float3 @float = c2 - c;
				float num = math.lengthsq(@float);
				float num2 = radiusA + radiusB;
				float num3 = num2 * num2;
				if (!(num >= num3) && !(num < 1E-10f))
				{
					float num4 = math.sqrt(num);
					float3 float2 = @float / num4;
					float num5 = num2 - num4;
					float3 float3 = float2 * (num5 * 0.5f * stepVel);
					p0a -= float3;
					p1a -= float3;
					p0b += float3;
					p1b += float3;
				}
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		public struct ElasticPointsJob : IJobParallelForTransform, IJobParallelFor
		{
			[ReadOnly]
			public NativeReference<float>.ReadOnly fixedDeltaTime;

			[ReadOnly]
			public NativeReference<int>.ReadOnly iterationsCount;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly elasticTimesPrevNextRoot;

			[ReadOnly]
			public NativeArray<int4>.ReadOnly holeIndex_HolePrevNext;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly defaultPositionFromPrev;

			public NativeArray<float3> currentPositionFromPrev;

			public NativeArray<float3> currentVelocityFromPrev;

			[ReadOnly]
			public NativeArray<float4x4>.ReadOnly currentMatrixFromPrev;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly defaultPositionFromNext;

			public NativeArray<float3> currentPositionFromNext;

			public NativeArray<float3> currentVelocityFromNext;

			[ReadOnly]
			public NativeArray<float4x4>.ReadOnly currentMatrixFromNext;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly defaultPositionFromRoot;

			public NativeArray<float3> currentPositionFromRoot;

			public NativeArray<float3> currentVelocityFromRoot;

			[ReadOnly]
			public NativeArray<float4x4>.ReadOnly currentMatrixFromRoot;

			public NativeArray<float3> currentPointWorldPosition;

			public void Execute(int i, TransformAccess transform)
			{
				float deltaTime = fixedDeltaTime.Value / (float)iterationsCount.Value;
				bool prevInstanceIDExist = holeIndex_HolePrevNext[i][2] != 0;
				bool nextInstanceIDExist = holeIndex_HolePrevNext[i][3] != 0;
				float3 CurrentPointWorldPosition = transform.position;
				ExecuteElastic(i, ref CurrentPointWorldPosition, deltaTime, prevInstanceIDExist, nextInstanceIDExist);
				transform.position = CurrentPointWorldPosition;
			}

			public void Execute(int i)
			{
				float deltaTime = fixedDeltaTime.Value / (float)iterationsCount.Value;
				bool prevInstanceIDExist = holeIndex_HolePrevNext[i][2] != 0;
				bool nextInstanceIDExist = holeIndex_HolePrevNext[i][3] != 0;
				float3 CurrentPointWorldPosition = currentPointWorldPosition[i];
				ExecuteElastic(i, ref CurrentPointWorldPosition, deltaTime, prevInstanceIDExist, nextInstanceIDExist);
				currentPointWorldPosition[i] = CurrentPointWorldPosition;
			}

			private void ExecuteElastic(int i, ref float3 CurrentPointWorldPosition, float deltaTime, bool prevInstanceIDExist, bool nextInstanceIDExist)
			{
				if (prevInstanceIDExist)
				{
					Procesar(i, elasticTimesPrevNextRoot[i].x, deltaTime, ref CurrentPointWorldPosition, currentMatrixFromPrev, defaultPositionFromPrev, currentPositionFromPrev, currentVelocityFromPrev);
				}
				if (nextInstanceIDExist)
				{
					Procesar(i, elasticTimesPrevNextRoot[i].y, deltaTime, ref CurrentPointWorldPosition, currentMatrixFromNext, defaultPositionFromNext, currentPositionFromNext, currentVelocityFromNext);
				}
				Procesar(i, elasticTimesPrevNextRoot[i].z, deltaTime, ref CurrentPointWorldPosition, currentMatrixFromRoot, defaultPositionFromRoot, currentPositionFromRoot, currentVelocityFromRoot);
			}

			private static void Procesar(int i, float elasticTime, float deltaTime, ref float3 currentPointWorldPosition, NativeArray<float4x4>.ReadOnly currentMatrix, NativeArray<float3>.ReadOnly defaultFromPosition, NativeArray<float3> currentFromPosition, NativeArray<float3> currentVelocity)
			{
				float4x4 float4x = currentMatrix[i];
				float3 current = math.transform(math.inverse(float4x), currentPointWorldPosition);
				float3 currentVelocity2 = currentVelocity[i];
				if (!math.all(math.isfinite(currentVelocity2)))
				{
					currentVelocity2 = float3.zero;
				}
				float3 target = defaultFromPosition[i];
				current = SmoothDamp(current, target, ref currentVelocity2, elasticTime, float.PositiveInfinity, deltaTime);
				currentVelocity[i] = currentVelocity2;
				currentFromPosition[i] = current;
				currentPointWorldPosition = math.transform(float4x, current);
			}

			private static float3 SmoothDamp(float3 current, float3 target, ref float3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				smoothTime = math.max(0.0001f, smoothTime);
				float num4 = 2f / smoothTime;
				float num5 = num4 * deltaTime;
				float num6 = 1f / (1f + num5 + 0.48f * num5 * num5 + 0.235f * num5 * num5 * num5);
				float num7 = current.x - target.x;
				float num8 = current.y - target.y;
				float num9 = current.z - target.z;
				float3 @float = target;
				float num10 = maxSpeed * smoothTime;
				float num11 = num10 * num10;
				float num12 = num7 * num7 + num8 * num8 + num9 * num9;
				if (num12 > num11)
				{
					float num13 = math.sqrt(num12);
					num7 = num7 / num13 * num10;
					num8 = num8 / num13 * num10;
					num9 = num9 / num13 * num10;
				}
				target.x = current.x - num7;
				target.y = current.y - num8;
				target.z = current.z - num9;
				float num14 = (currentVelocity.x + num4 * num7) * deltaTime;
				float num15 = (currentVelocity.y + num4 * num8) * deltaTime;
				float num16 = (currentVelocity.z + num4 * num9) * deltaTime;
				currentVelocity.x = (currentVelocity.x - num4 * num14) * num6;
				currentVelocity.y = (currentVelocity.y - num4 * num15) * num6;
				currentVelocity.z = (currentVelocity.z - num4 * num16) * num6;
				num = target.x + (num7 + num14) * num6;
				num2 = target.y + (num8 + num15) * num6;
				num3 = target.z + (num9 + num16) * num6;
				float num17 = @float.x - current.x;
				float num18 = @float.y - current.y;
				float num19 = @float.z - current.z;
				float num20 = num - @float.x;
				float num21 = num2 - @float.y;
				float num22 = num3 - @float.z;
				if (num17 * num20 + num18 * num21 + num19 * num22 > 0f)
				{
					num = @float.x;
					num2 = @float.y;
					num3 = @float.z;
					currentVelocity.x = (num - @float.x) / deltaTime;
					currentVelocity.y = (num2 - @float.y) / deltaTime;
					currentVelocity.z = (num3 - @float.z) / deltaTime;
				}
				return new float3(num, num2, num3);
			}
		}

		public ConfigElastic configElastic = new ConfigElastic();

		private SystemData m_SystemData = new SystemData();

		private UserData m_userData = new UserData();

		private InternalData m_InternalData = new InternalData();

		private TransformsData m_TransformsData = new TransformsData();

		private ElasticFromRootData m_ElasticFromRootData = new ElasticFromRootData();

		private ElasticFromPrevData m_ElasticFromPrevData = new ElasticFromPrevData();

		private ElasticFromNextData m_ElasticFromNextData = new ElasticFromNextData();

		private VagInternals m_vag;

		private AnusInternals m_anus;

		public event Action OnIteration;

		protected override IEnumerator Initiating()
		{
			throw new NotSupportedException();
		}

		protected override void FastInitiating()
		{
			m_vag = this.GetComponentEnRoot<VagInternals>();
			m_anus = this.GetComponentEnRoot<AnusInternals>();
		}

		protected override void Initiated()
		{
			m_SystemData.Init();
			m_InternalData.Init(m_vag, m_anus);
			m_ElasticFromRootData.Init();
			m_ElasticFromPrevData.Init();
			m_ElasticFromNextData.Init();
		}

		public void ScheduleAndCompleteIterations()
		{
			((ISystemaSchedulable)this).Schedule(default(JobHandle));
			((ISystemaSchedulable)this).Complete();
		}

		public void UpdateInitialData(IUser user, HoleInternal owner, Transform Root, Transform Prev, Transform Punto, Transform Next, Vector3 defaultPositionFromRoot, Vector3 defaultPositionFromPrev, Vector3 defaultPositionFromNext)
		{
			int index = ObtenerIndexDeUsuario(user);
			m_TransformsData.UpdateUserTransforms(m_InternalData, index, owner.root, Root, Prev, Punto, Next);
			m_ElasticFromRootData.UpdateUserDefaultPosition(index, defaultPositionFromRoot);
			m_ElasticFromPrevData.UpdateUserDefaultPosition(index, defaultPositionFromPrev);
			m_ElasticFromNextData.UpdateUserDefaultPosition(index, defaultPositionFromNext);
		}

		public void UpdateConfigData(IUser user, float elasticTimesPrev, float elasticTimesNext, float elasticTimesRoot)
		{
			int index = ObtenerIndexDeUsuario(user);
			m_userData.UpdateUserData(index, elasticTimesPrev * configElastic.previusSmoothTime, elasticTimesNext * configElastic.nextSmoothTime, elasticTimesRoot * configElastic.rootSmoothTime);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (wasInitiated)
			{
				m_SystemData.Dispose();
				m_userData.Dispose();
				m_InternalData.Dispose();
				m_TransformsData.Dispose();
				m_ElasticFromRootData.Dispose();
				m_ElasticFromPrevData.Dispose();
				m_ElasticFromNextData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_userData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_TransformsData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_ElasticFromRootData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_ElasticFromPrevData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_ElasticFromNextData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
		}

		protected override JobHandle OnSchedulingFirstTimeUsers(NativeArray<int>.ReadOnly firstTimeUsersIndexes, JobHandle dependsOn)
		{
			for (int i = 0; i < firstTimeUsersIndexes.Length; i++)
			{
				m_TransformsData.UpdateNextIndexDeIndex(firstTimeUsersIndexes[i]);
			}
			return dependsOn;
		}

		protected override JobHandle OnScheduling(JobHandle dependsOn)
		{
			m_SystemData.UpdateData(this);
			m_InternalData.UpdateData();
			return dependsOn;
		}

		protected override JobHandle OnSchedule(int arrayLength, int innerloopBatchCount, JobHandle dependsOn)
		{
			int loops = configElastic.loops;
			bool readInline = arrayLength <= InlineReadLimit;
			if (readInline && loops > 0)
			{
				dependsOn.Complete();
			}
			for (int i = 0; i < loops; i++)
			{
				NativeArray<EntityId>.ReadOnly readOnly = ObtenerUsers();
				for (int j = 0; j < readOnly.Length; j++)
				{
					IUser user = ObtenerUsuario(readOnly[j]);
					m_userData.UpdateUserData(j, user.worldRadius);
				}
				if (readInline)
				{
					m_TransformsData.ReadPositionsNow();
					m_ElasticFromPrevData.UpdateDataNow(m_InternalData, m_TransformsData);
					m_ElasticFromNextData.UpdateDataNow(m_InternalData, m_TransformsData);
					m_ElasticFromRootData.UpdateDataNow(m_InternalData, m_TransformsData);
				}
				else
				{
					var positions = JobHandle.CombineDependencies(
						m_TransformsData.GetPointsCurrentPositions(dependsOn),
						m_TransformsData.GetNextCurrentPositions(dependsOn));
					var matrices = JobHandle.CombineDependencies(
						m_ElasticFromPrevData.UpdateData(dependsOn, m_InternalData, m_TransformsData),
						m_ElasticFromNextData.UpdateData(dependsOn, m_InternalData, m_TransformsData),
						m_ElasticFromRootData.UpdateData(dependsOn, m_InternalData, m_TransformsData));
					JobHandle.CombineDependencies(positions, matrices).Complete();
				}
				ElasticPointsJob jobData = new ElasticPointsJob
				{
					fixedDeltaTime = m_SystemData.fixedDeltaTime.AsReadOnly(),
					iterationsCount = m_SystemData.iterations.AsReadOnly(),
					elasticTimesPrevNextRoot = m_userData.elasticTimesPrevNextRoot.AsReadOnly(),
					holeIndex_HolePrevNext = m_TransformsData.holeIndex_HolePrevNext.AsReadOnly(),
					defaultPositionFromPrev = m_ElasticFromPrevData.defaultPositionFromOther.AsReadOnly(),
					currentPositionFromPrev = m_ElasticFromPrevData.currentPositionFromOther,
					currentVelocityFromPrev = m_ElasticFromPrevData.currentVelocityFromOther,
					currentMatrixFromPrev = m_ElasticFromPrevData.currentMatrixFromOther.AsReadOnly(),
					defaultPositionFromNext = m_ElasticFromNextData.defaultPositionFromOther.AsReadOnly(),
					currentPositionFromNext = m_ElasticFromNextData.currentPositionFromOther,
					currentVelocityFromNext = m_ElasticFromNextData.currentVelocityFromOther,
					currentMatrixFromNext = m_ElasticFromNextData.currentMatrixFromOther.AsReadOnly(),
					defaultPositionFromRoot = m_ElasticFromRootData.defaultPositionFromOther.AsReadOnly(),
					currentPositionFromRoot = m_ElasticFromRootData.currentPositionFromOther,
					currentVelocityFromRoot = m_ElasticFromRootData.currentVelocityFromOther,
					currentMatrixFromRoot = m_ElasticFromRootData.currentMatrixFromOther.AsReadOnly(),
					currentPointWorldPosition = m_TransformsData.currentPuntoWorldPosition
				};
				IJobParallelForExtensions.Run(jobData, m_TransformsData.puntosAccess.length);
				new CollidePointsJob
				{
					fixedDeltaTime = m_SystemData.fixedDeltaTime.AsReadOnly(),
					iterationsCount = m_SystemData.iterations.AsReadOnly(),
					collisionForce = m_SystemData.collisionForce.AsReadOnly(),
					holeIndex_HolePrevNext = m_TransformsData.holeIndex_HolePrevNext.AsReadOnly(),
					currentNextWorldPosition = m_TransformsData.currentNextWorldPosition,
					nextIndexDePointIndex = m_TransformsData.nextIndexDePointIndex.AsReadOnly(),
					worldRadius = m_userData.worldRadius.AsReadOnly(),
					currentPointWorldPosition = m_TransformsData.currentPuntoWorldPosition
				}.Run();
				m_TransformsData.SetPointsCurrentPositions(default(JobHandle)).Complete();
				this.OnIteration?.Invoke();
			}
			return dependsOn;
		}

		protected override void OnScheduled(JobHandle dependsOn)
		{
		}

		protected override void OnCompleting()
		{
		}

		protected override void OnCompleted()
		{
		}
	}
}
