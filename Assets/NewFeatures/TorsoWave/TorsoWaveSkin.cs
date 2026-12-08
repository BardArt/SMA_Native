using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using Assets.NewFeatures.GluteWave;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Kalagaan;
using UnityEngine;

namespace Assets.NewFeatures.TorsoWave
{
	public sealed class TorsoWaveSkin : MonoBehaviour
	{
		public struct TissueWeights
		{
			public Vector3 left;

			public Vector3 right;

			public Vector3 belly;
		}

		public static readonly List<TorsoWaveSkin> Live = new List<TorsoWaveSkin>();

		private static ComputeShader shader;

		private static int kernel;

		private SkinnedMeshRenderer skin;

		private VertExmotionBase vtm;

		private TorsoWaveSkin body;

		private Mesh paintedMesh;

		private ComputeBuffer weightsBuffer;

		private TissueWeights[] weights;

		private int[] paintedRegionVerts;

		private Bounds paintedBounds;

		private bool hasPaintedBounds;

		private Coroutine painting;

		private Transform chest;

		private Transform abdomen;

		private readonly Vector3[] anchors = new Vector3[3];

		private readonly Vector3[] lastAnchor = new Vector3[3];

		private readonly Vector3[] smoothVelocity = new Vector3[3];

		private readonly Vector4[] displacement = new Vector4[9];

		private int surfaceFrame = -1;

		private int lastStep = -1;

		private float lastTime = -1f;

		private float lastBindTime = -100f;

		private readonly ManualCollision[] collisions = new ManualCollision[2];

		private readonly Action<ManualCollision>[] handlers = new Action<ManualCollision>[2];

		private readonly Vector3[] pendingVelocity = new Vector3[2];

		private readonly Vector3[] contactNormal = new Vector3[2];

		private readonly float[] contactTime = new float[2] { -100f, -100f };

		public readonly float[] ContactForce = new float[2];

		public readonly GluteWaveSolver[] Solvers = new GluteWaveSolver[3]
		{
			new GluteWaveSolver(),
			new GluteWaveSolver(),
			new GluteWaveSolver()
		};

		public readonly int[] Painted = new int[3];

		public string Note { get; private set; } = "initializing";

		public int LastDispatchFrame { get; private set; } = -1;

		public float YSpeed { get; private set; } = -1f;

		public float ResponseGain { get; private set; } = 1f;

		public bool IsBody => body == this;

		public bool Ready => weightsBuffer != null && body != null && body.weightsBuffer != null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void Install()
		{
			Live.Clear();
			shader = null;
			ClaudeAmbientFleshSensors.PrepareTorsoWave = Prepare;
		}

		public static bool Prepare(ClaudeAmbientFleshSensors target, ClaudeAmbientFleshSensors source)
		{
			if (target == null || source == null || !TorsoWaveConfig.Enabled || !SystemInfo.supportsComputeShaders)
			{
				return false;
			}
			if (shader == null)
			{
				shader = Resources.Load<ComputeShader>("TorsoWave");
				if (shader == null || !shader.HasKernel("CSMain"))
				{
					return false;
				}
				kernel = shader.FindKernel("CSMain");
			}
			TorsoWaveSkin torsoWaveSkin = source.GetComponent<TorsoWaveSkin>();
			if (torsoWaveSkin == null)
			{
				torsoWaveSkin = source.gameObject.AddComponent<TorsoWaveSkin>();
				torsoWaveSkin.Initialize(torsoWaveSkin);
			}
			TorsoWaveSkin torsoWaveSkin2 = ((target == source) ? torsoWaveSkin : target.GetComponent<TorsoWaveSkin>());
			if (torsoWaveSkin2 == null)
			{
				torsoWaveSkin2 = target.gameObject.AddComponent<TorsoWaveSkin>();
				torsoWaveSkin2.Initialize(torsoWaveSkin);
			}
			if (!torsoWaveSkin2.isActiveAndEnabled || torsoWaveSkin2.skin == null)
			{
				return false;
			}
			if (torsoWaveSkin2.paintedMesh != torsoWaveSkin2.skin.sharedMesh)
			{
				torsoWaveSkin2.Repaint();
			}
			if (!torsoWaveSkin2.Ready || !TorsoWaveConfig.BreastsEnabled)
			{
				return false;
			}
			return torsoWaveSkin.Painted[0] + torsoWaveSkin.Painted[1] > 0;
		}

		public void Initialize(TorsoWaveSkin owner)
		{
			body = owner;
			skin = GetComponent<SkinnedMeshRenderer>();
			vtm = GetComponent<VertExmotionBase>();
			if (vtm != null)
			{
				vtm.ClaudeAfterVertexDeform += Deform;
			}
			Live.Add(this);
			Repaint();
		}

		public void ClaudeMeshChanged()
		{
			if (skin != null)
			{
				Repaint();
			}
		}

		private void OnEnable()
		{
			if (skin != null && weightsBuffer == null)
			{
				Repaint();
			}
		}

		public void Repaint()
		{
			if (painting != null)
			{
				StopCoroutine(painting);
				painting = null;
			}
			if (weightsBuffer != null)
			{
				weightsBuffer.Release();
				weightsBuffer = null;
			}
			if (skin == null)
			{
				paintedMesh = null;
				Array.Clear(Painted, 0, Painted.Length);
				Note = "no skin";
				return;
			}
			paintedMesh = skin.sharedMesh;
			Array.Clear(Painted, 0, Painted.Length);
			if (paintedMesh == null)
			{
				Note = "no mesh";
			}
			else if (IsBody)
			{
				BuildBodyWeights();
			}
			else if (isActiveAndEnabled)
			{
				painting = StartCoroutine(BuildGarmentWeights());
			}
		}

		private void BuildBodyWeights()
		{
			Transform[] bones = skin.bones;
			int num = Array.FindIndex(bones, (Transform x) => x != null && x.name == "CC_Base_Pelvis");
			int num2 = Array.FindIndex(bones, (Transform x) => x != null && x.name == "CC_Base_Spine02");
			int num3 = Array.FindIndex(bones, (Transform x) => x != null && x.name == "CC_Base_Spine01");
			int num4 = Array.FindIndex(bones, (Transform x) => x != null && x.name == "DEF_Pecho.L");
			int num5 = Array.FindIndex(bones, (Transform x) => x != null && x.name == "DEF_Pecho.R");
			Vector3[] vertices = paintedMesh.vertices;
			BoneWeight[] boneWeights = paintedMesh.boneWeights;
			Matrix4x4[] bindposes = paintedMesh.bindposes;
			if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0 || bindposes.Length != bones.Length || boneWeights.Length != vertices.Length)
			{
				Note = "missing torso rig/weights";
				return;
			}
			chest = bones[num2];
			abdomen = bones[num3];
			anchors[0] = chest.InverseTransformPoint(bones[num4].position);
			anchors[1] = chest.InverseTransformPoint(bones[num5].position);
			anchors[2] = Vector3.zero;
			int[] array = new int[bones.Length];
			for (int i = 0; i < bones.Length; i++)
			{
				array[i] = TorsoWaveMask.Region((bones[i] == null) ? null : bones[i].name);
			}
			Vector3[] array2 = new Vector3[vertices.Length];
			Vector3[] array3 = new Vector3[vertices.Length];
			float[] array4 = new float[2]
			{
				float.PositiveInfinity,
				float.PositiveInfinity
			};
			float[] array5 = new float[2]
			{
				float.NegativeInfinity,
				float.NegativeInfinity
			};
			for (int j = 0; j < vertices.Length; j++)
			{
				array3[j] = bindposes[num].MultiplyPoint3x4(vertices[j]);
				array2[j] = TorsoWaveMask.Influences(boneWeights[j], array);
				for (int k = 0; k < 2; k++)
				{
					if (array2[j][k] > 0.1f)
					{
						float z = array3[j].z;
						if (z < array4[k])
						{
							array4[k] = z;
						}
						if (z > array5[k])
						{
							array5[k] = z;
						}
					}
				}
			}
			if (float.IsInfinity(array4[0]) || float.IsInfinity(array4[1]))
			{
				Note = "empty breast weights";
				return;
			}
			Vector3 point = bindposes[num2].inverse.MultiplyPoint3x4(Vector3.zero);
			Vector3 vector = bindposes[num].MultiplyPoint3x4(point);
			weights = new TissueWeights[vertices.Length];
			for (int l = 0; l < vertices.Length; l++)
			{
				Vector3 point2 = array3[l];
				Vector3 vector2 = array2[l];
				float num6 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(vector2.x / 0.8f));
				float num7 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(vector2.y / 0.8f));
				float num8 = Mathf.Max(1f, num6 + num7);
				num6 /= num8;
				num7 /= num8;
				weights[l].left = GluteWaveSolver.Weights(1f - Mathf.InverseLerp(array4[0], array5[0], point2.z), num6);
				weights[l].right = GluteWaveSolver.Weights(1f - Mathf.InverseLerp(array4[1], array5[1], point2.z), num7);
				weights[l].belly = TorsoWaveMask.Belly(point2, vector.z, vector.y, vector2.z, num6 + num7);
			}
			paintedRegionVerts = CollectPaintedRegionVertices(weights, paintedMesh.triangles);
			surfaceFrame = -1;
			UploadWeights();
			ResetMotion();
		}

		private static bool HasAnyWeight(in TissueWeights w)
		{
			return w.left.sqrMagnitude > 0f || w.right.sqrMagnitude > 0f || w.belly.sqrMagnitude > 0f;
		}

		private static int[] CollectPaintedRegionVertices(TissueWeights[] tissueWeights, int[] triangles)
		{
			bool[] array = new bool[tissueWeights.Length];
			int num = 0;
			for (int i = 0; i + 2 < triangles.Length; i += 3)
			{
				int num2 = triangles[i];
				int num3 = triangles[i + 1];
				int num4 = triangles[i + 2];
				if (HasAnyWeight(in tissueWeights[num2]) || HasAnyWeight(in tissueWeights[num3]) || HasAnyWeight(in tissueWeights[num4]))
				{
					if (!array[num2])
					{
						array[num2] = true;
						num++;
					}
					if (!array[num3])
					{
						array[num3] = true;
						num++;
					}
					if (!array[num4])
					{
						array[num4] = true;
						num++;
					}
				}
			}
			int[] array2 = new int[num];
			int num5 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j])
				{
					array2[num5++] = j;
				}
			}
			return array2;
		}

		private IEnumerator BuildGarmentWeights()
		{
			Note = "sampling body surface";
			yield return null;
			if (body == null || !body.Ready || skin == null || skin.sharedMesh == null || skin.sharedMesh != paintedMesh)
			{
				Note = ((body == null || !body.Ready) ? "body not ready" : "no mesh");
				painting = null;
				yield break;
			}
			BodySurfacePaint shared = body.GetBodySurface(out Bounds bounds, out bool anyPainted);
			TissueWeights[] bodyWeights = body.weights;
			if (shared == null || bodyWeights == null || shared.Vertices.Length != bodyWeights.Length)
			{
				Note = "body surface unavailable";
				painting = null;
				yield break;
			}
			if (!anyPainted || !BodySurfacePaint.WorldBounds(skin).Intersects(bounds))
			{
				int vertexCount = skin.sharedMesh.vertexCount;
				if (vertexCount > 0)
				{
					weights = new TissueWeights[vertexCount];
					UploadWeights();
					Note = "ready (away from torso)";
				}
				else
				{
					Note = "empty mesh";
				}
				painting = null;
				yield break;
			}
			Vector3[] vertices = BodySurfacePaint.BakeWorld(skin);
			weights = new TissueWeights[vertices.Length];
			int sampled = 0;
			for (int i = 0; i < vertices.Length; i++)
			{
				if (bounds.Contains(vertices[i]))
				{
					if (shared.TrySampleClosest(vertices[i], 0.04f, 0.1f, 1f, out int i0, out int i1, out int i2, out Vector3 bary, out float fade))
					{
						TissueWeights tissueWeights = bodyWeights[i0];
						TissueWeights tissueWeights2 = bodyWeights[i1];
						TissueWeights tissueWeights3 = bodyWeights[i2];
						weights[i].left = (tissueWeights.left * bary.x + tissueWeights2.left * bary.y + tissueWeights3.left * bary.z) * fade;
						weights[i].right = (tissueWeights.right * bary.x + tissueWeights2.right * bary.y + tissueWeights3.right * bary.z) * fade;
						weights[i].belly = (tissueWeights.belly * bary.x + tissueWeights2.belly * bary.y + tissueWeights3.belly * bary.z) * fade;
					}
					sampled++;
					if (sampled % 3000 == 0)
					{
						yield return null;
						if (body == null || skin == null || skin.sharedMesh != paintedMesh)
						{
							painting = null;
							yield break;
						}
					}
				}
			}
			UploadWeights();
			painting = null;
		}

		private BodySurfacePaint GetBodySurface(out Bounds bounds, out bool anyPainted)
		{
			BodySurfacePaint shared = BodySurfacePaint.GetShared(skin);
			if (shared == null || weights == null || shared.Vertices == null || shared.Vertices.Length != weights.Length)
			{
				bounds = default(Bounds);
				anyPainted = false;
				return null;
			}
			int frameCount = Time.frameCount;
			if (surfaceFrame != frameCount)
			{
				Vector3[] vertices = shared.Vertices;
				Bounds bounds2 = default(Bounds);
				bool flag = false;
				if (paintedRegionVerts != null)
				{
					for (int i = 0; i < paintedRegionVerts.Length; i++)
					{
						Vector3 vector = vertices[paintedRegionVerts[i]];
						if (!flag)
						{
							bounds2 = new Bounds(vector, Vector3.zero);
							flag = true;
						}
						else
						{
							bounds2.Encapsulate(vector);
						}
					}
					if (flag)
					{
						bounds2.Expand(0.2f);
					}
				}
				paintedBounds = bounds2;
				hasPaintedBounds = flag;
				surfaceFrame = frameCount;
			}
			bounds = paintedBounds;
			anyPainted = hasPaintedBounds;
			return shared;
		}

		private void UploadWeights()
		{
			weightsBuffer = new ComputeBuffer(weights.Length, 36);
			weightsBuffer.SetData(weights);
			for (int i = 0; i < weights.Length; i++)
			{
				if (weights[i].left.sqrMagnitude > 1E-06f)
				{
					Painted[0]++;
				}
				if (weights[i].right.sqrMagnitude > 1E-06f)
				{
					Painted[1]++;
				}
				if (weights[i].belly.sqrMagnitude > 1E-06f)
				{
					Painted[2]++;
				}
			}
			Note = "ready";
		}

		public void ResetMotion()
		{
			lastTime = -1f;
			lastStep = -1;
			for (int i = 0; i < 3; i++)
			{
				Solvers[i].Reset();
				smoothVelocity[i] = Vector3.zero;
			}
			for (int j = 0; j < 2; j++)
			{
				pendingVelocity[j] = Vector3.zero;
				ContactForce[j] = 0f;
				contactTime[j] = -100f;
			}
		}

		private void BindContacts()
		{
			if (collisions[0] != null && collisions[1] != null)
			{
				return;
			}
			if (Time.time - lastBindTime < 1f)
			{
				return;
			}
			lastBindTime = Time.time;
			BaseDeTetaSkin[] componentsInChildren = transform.root.GetComponentsInChildren<BaseDeTetaSkin>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				BaseDeTetaSkin baseDeTetaSkin = componentsInChildren[i];
				int index;
				if (baseDeTetaSkin.side == Side.L)
				{
					index = 0;
				}
				else
				{
					if (baseDeTetaSkin.side != Side.R)
					{
						continue;
					}
					index = 1;
				}
				if (baseDeTetaSkin.manualCollision != null && collisions[index] == null)
				{
					collisions[index] = baseDeTetaSkin.manualCollision;
					Action<ManualCollision> action = delegate(ManualCollision contact)
					{
						if (!(chest == null))
						{
							Vector3 lastContactDirection = contact.lastContactDirection;
							Vector3 vector = ((lastContactDirection.magnitude > 1E-05f) ? lastContactDirection.normalized : Vector3.zero);
							float num = Mathf.Max(0f, Vector3.Dot(vector, contact.lastContactVelocityChange));
							pendingVelocity[index] += vector * num;
							contactNormal[index] = chest.InverseTransformDirection(vector);
							ContactForce[index] = contact.lastContactForceNewtons;
							contactTime[index] = Time.time;
						}
					};
					handlers[index] = action;
					collisions[index].afterCollision += action;
				}
			}
		}

		private void Advance()
		{
			if (lastStep == Time.frameCount || chest == null || abdomen == null)
			{
				return;
			}
			BindContacts();
			float num = ((lastTime < 0f) ? 0f : (Time.time - lastTime));
			bool flag = num <= 0f || num > 0.25f;
			float num2 = ((GluteWaveSkin.StrokeRateProvider != null) ? GluteWaveSkin.StrokeRateProvider(transform) : (-1f));
			YSpeed = num2;
			float num3 = GluteWaveConfig.GainForYSpeed(num2);
			if (flag)
			{
				ResponseGain = num3;
			}
			else
			{
				ResponseGain = Mathf.Lerp(ResponseGain, num3, Mathf.Clamp01(1f - Mathf.Exp((0f - num) / 0.15f)));
			}
			for (int i = 0; i < 3; i++)
			{
				bool flag2 = ((i < 2) ? TorsoWaveConfig.BreastsEnabled : TorsoWaveConfig.BellyEnabled);
				Transform transform = ((i < 2) ? chest : abdomen);
				Vector3 vector = transform.TransformPoint(anchors[i]);
				Vector3 vector2 = vector - lastAnchor[i];
				bool flag3 = vector2.magnitude > 0.25f && (num <= 0f || vector2.magnitude / num > 10f);
				if (!flag && !flag3 && flag2)
				{
					Vector3 b = vector2 / num;
					Vector3 vector3 = smoothVelocity[i];
					float t = Mathf.Clamp01(1f - Mathf.Exp((0f - num) / Mathf.Max(0.02f, TorsoWaveConfig.VelocitySmooth)));
					smoothVelocity[i] = Vector3.Lerp(vector3, b, t);
					Vector3 acceleration = (smoothVelocity[i] - vector3) / num;
					if (i < 2)
					{
						acceleration -= pendingVelocity[i] * (TorsoWaveConfig.ContactImpact / num);
						if (Time.time - contactTime[i] < 0.08f)
						{
							Vector3 vector4 = chest.TransformDirection(contactNormal[i]);
							float num4 = GluteContactResponse.CompressionFromForce(ContactForce[i], 10f, 1f);
							acceleration -= vector4 * (num4 * 100f);
						}
					}
					if (i < 2)
					{
						Solvers[i].Step(acceleration, num, TorsoWaveConfig.BreastStrength, 90f, TorsoWaveConfig.BreastDamping, TorsoWaveConfig.BreastLimit);
					}
					else
					{
						Solvers[i].Step(acceleration, num, TorsoWaveConfig.BellyStrength, 65f, TorsoWaveConfig.BellyDamping, TorsoWaveConfig.BellyLimit);
					}
				}
				else
				{
					Solvers[i].Reset();
					smoothVelocity[i] = Vector3.zero;
				}
				if (i < 2)
				{
					pendingVelocity[i] = Vector3.zero;
				}
				lastAnchor[i] = vector;
				for (int j = 0; j < 3; j++)
				{
					Vector3 vector5 = ((i < 2) ? TorsoWaveConfig.WaveDisplacement(Solvers[i].Position[j], TorsoWaveConfig.BreastWaveGain, TorsoWaveConfig.BreastLimit) : TorsoWaveConfig.WaveDisplacement(Solvers[i].Position[j], TorsoWaveConfig.BellyWaveGain, TorsoWaveConfig.BellyLimit));
					displacement[i * 3 + j] = new Vector4(vector5.x, vector5.y, vector5.z, 0f);
				}
			}
			lastTime = Time.time;
			lastStep = Time.frameCount;
		}

		private void Deform(GraphicsBuffer buffer, int count)
		{
			if (!isActiveAndEnabled || !TorsoWaveConfig.Enabled || !ClaudeAmbientFleshSensors.Enabled || !Ready || body == null || skin == null || skin.rootBone == null || shader == null || weights == null || count != weights.Length || Painted[0] + Painted[1] + Painted[2] == 0)
			{
				return;
			}
			body.Advance();
			shader.SetBuffer(kernel, "_VertexBuffer", buffer);
			shader.SetBuffer(kernel, "_Weights", weightsBuffer);
			shader.SetInt("_VertexCount", count);
			shader.SetInt("_Stride", buffer.stride);
			shader.SetFloat("_ResponseGain", body.ResponseGain);
			shader.SetVectorArray("_Displacement", body.displacement);
			shader.SetMatrix("_WorldToBuffer", skin.rootBone.worldToLocalMatrix);
			shader.Dispatch(kernel, (count + 63) / 64, 1, 1);
			LastDispatchFrame = Time.frameCount;
		}

		private void OnDestroy()
		{
			if (vtm != null)
			{
				vtm.ClaudeAfterVertexDeform -= Deform;
			}
			for (int i = 0; i < 2; i++)
			{
				if (collisions[i] != null && handlers[i] != null)
				{
					collisions[i].afterCollision -= handlers[i];
				}
			}
			if (weightsBuffer != null)
			{
				weightsBuffer.Release();
				weightsBuffer = null;
			}
			Live.Remove(this);
		}
	}
}
