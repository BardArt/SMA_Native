using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.PhysicsScripts;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Kalagaan;
using UnityEngine;

namespace Assets.NewFeatures.GluteWave
{
	public sealed class GluteWaveSkin : MonoBehaviour
	{
		public struct TissueWeights
		{
			public Vector3 left;

			public Vector3 right;
		}

		public static readonly List<GluteWaveSkin> Live = new List<GluteWaveSkin>();

		public static Func<Transform, float> StrokeRateProvider;

		private static ComputeShader shader;

		private static int kernel;

		private VertExmotionBase vtm;

		private SkinnedMeshRenderer skin;

		private GluteWaveSkin body;

		private Mesh paintedMesh;

		private ComputeBuffer weightsBuffer;

		private TissueWeights[] weights;

		private int[] paintedRegionVerts;

		private Bounds paintedBounds;

		private bool hasPaintedBounds;

		private Transform pelvis;

		private readonly Vector3[] anchors = new Vector3[2];

		private readonly Vector3[] lastAnchor = new Vector3[2];

		private readonly Vector3[] smoothVelocity = new Vector3[2];

		public readonly GluteWaveSolver[] Solvers = new GluteWaveSolver[2]
		{
			new GluteWaveSolver(),
			new GluteWaveSolver()
		};

		private readonly Vector4[] displacement = new Vector4[6];

		public readonly GluteContactResponse[] Contacts = new GluteContactResponse[2]
		{
			new GluteContactResponse(),
			new GluteContactResponse()
		};

		public readonly float[] ContactDepth = new float[2];

		public readonly float[] ContactForceNewtons = new float[2];

		public readonly float[] ContactImpulse = new float[2];

		private readonly float[] pendingContactVelocity = new float[2];

		public readonly float[] ContactTime = new float[2] { -100f, -100f };

		private readonly ManualCollision[] collisions = new ManualCollision[2];

		private readonly Action<ManualCollision>[] contactHandlers = new Action<ManualCollision>[2];

		private readonly Vector3[] contactPointLocal = new Vector3[2];

		private readonly Vector3[] contactDirectionLocal = new Vector3[2];

		private readonly Vector4[] contactCenterRadius = new Vector4[2];

		private readonly Vector4[] contactDirectionDepth = new Vector4[2];

		private readonly Vector4[] contactUpBulge = new Vector4[2];

		private float lastBindTime = -100f;

		private float lastTime = -1f;

		private int lastStep = -1;

		private int surfaceFrame = -1;

		private Coroutine painting;

		public string Note { get; private set; } = "initializing";

		public int PaintedVertices { get; private set; }

		public int LastDispatchFrame { get; private set; } = -1;

		public int ResetCount { get; private set; }

		public float YSpeed { get; private set; } = -1f;

		public float ResponseGain { get; private set; } = 1f;

		public bool IsBody => body == this;

		public bool Ready => weightsBuffer != null && body != null && body.weightsBuffer != null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void Install()
		{
			Live.Clear();
			shader = null;
			ClaudeAmbientFleshSensors.PrepareGluteWave = Prepare;
		}

		public static bool Prepare(ClaudeAmbientFleshSensors target, ClaudeAmbientFleshSensors source)
		{
			if (target == null || source == null || !GluteWaveConfig.Enabled || !SystemInfo.supportsComputeShaders)
			{
				return false;
			}
			if (shader == null)
			{
				shader = Resources.Load<ComputeShader>("GluteWave");
				if (shader == null || !shader.HasKernel("CSMain"))
				{
					return false;
				}
				kernel = shader.FindKernel("CSMain");
			}
			GluteWaveSkin gluteWaveSkin = source.GetComponent<GluteWaveSkin>();
			if (gluteWaveSkin == null)
			{
				gluteWaveSkin = source.gameObject.AddComponent<GluteWaveSkin>();
				gluteWaveSkin.Initialize(gluteWaveSkin);
			}
			GluteWaveSkin gluteWaveSkin2 = ((target == source) ? gluteWaveSkin : target.GetComponent<GluteWaveSkin>());
			if (gluteWaveSkin2 == null)
			{
				gluteWaveSkin2 = target.gameObject.AddComponent<GluteWaveSkin>();
				gluteWaveSkin2.Initialize(gluteWaveSkin);
			}
			if (!gluteWaveSkin2.isActiveAndEnabled || gluteWaveSkin2.skin == null)
			{
				return false;
			}
			if (gluteWaveSkin2.paintedMesh != gluteWaveSkin2.skin.sharedMesh)
			{
				gluteWaveSkin2.Repaint();
			}
			return gluteWaveSkin2.Ready;
		}

		public void Initialize(GluteWaveSkin source)
		{
			body = source;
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
				PaintedVertices = 0;
				Note = "no skin";
				return;
			}
			paintedMesh = skin.sharedMesh;
			PaintedVertices = 0;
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
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			for (int i = 0; i < bones.Length; i++)
			{
				if (!(bones[i] == null))
				{
					string text = bones[i].name;
					if (text == "DEF_Glute.L")
					{
						num = i;
					}
					if (text == "DEF_Glute.R")
					{
						num2 = i;
					}
					if (text == "CC_Base_Pelvis")
					{
						num3 = i;
					}
				}
			}
			BoneWeight[] boneWeights = paintedMesh.boneWeights;
			Matrix4x4[] bindposes = paintedMesh.bindposes;
			Vector3[] vertices = paintedMesh.vertices;
			if (num < 0 || num2 < 0 || num3 < 0 || num3 >= bindposes.Length || boneWeights.Length != vertices.Length)
			{
				Note = "missing glute weights or pelvis";
				return;
			}
			pelvis = bones[num3];
			anchors[0] = pelvis.InverseTransformPoint(bones[num].position);
			anchors[1] = pelvis.InverseTransformPoint(bones[num2].position);
			float[] array = new float[2]
			{
				float.PositiveInfinity,
				float.PositiveInfinity
			};
			float[] array2 = new float[2]
			{
				float.NegativeInfinity,
				float.NegativeInfinity
			};
			for (int j = 0; j < vertices.Length; j++)
			{
				float z = bindposes[num3].MultiplyPoint3x4(vertices[j]).z;
				for (int k = 0; k < 2; k++)
				{
					int index = ((k == 0) ? num : num2);
					if (BoneInfluence(boneWeights[j], index) > 0.1f)
					{
						if (z < array[k])
						{
							array[k] = z;
						}
						if (z > array2[k])
						{
							array2[k] = z;
						}
					}
				}
			}
			if (float.IsInfinity(array[0]) || float.IsInfinity(array[1]))
			{
				Note = "empty glute weights";
				return;
			}
			weights = new TissueWeights[vertices.Length];
			for (int l = 0; l < vertices.Length; l++)
			{
				float z2 = bindposes[num3].MultiplyPoint3x4(vertices[l]).z;
				float num4 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(BoneInfluence(boneWeights[l], num) / 0.8f));
				float num5 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(BoneInfluence(boneWeights[l], num2) / 0.8f));
				float num6 = Mathf.Max(1f, num4 + num5);
				float topToBottom = 1f - Mathf.InverseLerp(array[0], array2[0], z2);
				float topToBottom2 = 1f - Mathf.InverseLerp(array[1], array2[1], z2);
				weights[l].left = GluteWaveSolver.Weights(topToBottom, num4 / num6);
				weights[l].right = GluteWaveSolver.Weights(topToBottom2, num5 / num6);
			}
			paintedRegionVerts = CollectPaintedRegionVertices(weights, paintedMesh.triangles);
			surfaceFrame = -1;
			UploadWeights();
			ResetMotion();
		}

		private static bool HasAnyWeight(in TissueWeights w)
		{
			return w.left.sqrMagnitude > 0f || w.right.sqrMagnitude > 0f;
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

		private static float BoneInfluence(BoneWeight w, int index)
		{
			float num = 0f;
			if (w.boneIndex0 == index)
			{
				num += w.weight0;
			}
			if (w.boneIndex1 == index)
			{
				num += w.weight1;
			}
			if (w.boneIndex2 == index)
			{
				num += w.weight2;
			}
			if (w.boneIndex3 == index)
			{
				num += w.weight3;
			}
			return num;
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
					Note = "ready (away from glutes)";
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
			weightsBuffer = new ComputeBuffer(weights.Length, 24);
			weightsBuffer.SetData(weights);
			PaintedVertices = 0;
			for (int i = 0; i < weights.Length; i++)
			{
				if (weights[i].left.sqrMagnitude + weights[i].right.sqrMagnitude > 1E-06f)
				{
					PaintedVertices++;
				}
			}
			Note = "ready";
		}

		public void ResetMotion()
		{
			ResetCount++;
			lastTime = -1f;
			lastStep = -1;
			for (int i = 0; i < 2; i++)
			{
				Solvers[i].Reset();
				smoothVelocity[i] = Vector3.zero;
				Contacts[i].Reset();
				ContactDepth[i] = 0f;
				ContactTime[i] = -100f;
				ContactForceNewtons[i] = 0f;
				pendingContactVelocity[i] = 0f;
				ContactImpulse[i] = 0f;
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
			NalgaSkin[] componentsInChildren = transform.root.GetComponentsInChildren<NalgaSkin>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				NalgaSkin nalgaSkin = componentsInChildren[i];
				int index;
				if (nalgaSkin.side == Side.L)
				{
					index = 0;
				}
				else
				{
					if (nalgaSkin.side != Side.R)
					{
						continue;
					}
					index = 1;
				}
				if (nalgaSkin.manualCollision != null && collisions[index] == null)
				{
					collisions[index] = nalgaSkin.manualCollision;
					Action<ManualCollision> action = delegate(ManualCollision contact)
					{
						if (!(pelvis == null))
						{
							ContactDepth[index] = contact.lastContactDepth;
							ContactForceNewtons[index] = contact.lastContactForceNewtons;
							ContactImpulse[index] = Mathf.Max(0f, Vector3.Dot(contact.lastContactDirection, contact.lastContactImpulse));
							pendingContactVelocity[index] += Mathf.Max(0f, Vector3.Dot(contact.lastContactDirection, contact.lastContactVelocityChange));
							ContactTime[index] = Time.time;
							contactPointLocal[index] = pelvis.InverseTransformPoint(contact.ultimaPuntoAplicada);
							contactDirectionLocal[index] = pelvis.InverseTransformDirection(contact.lastContactDirection);
						}
					};
					contactHandlers[index] = action;
					collisions[index].afterCollision += action;
				}
			}
		}

		private void AdvanceContact(int side, float dt)
		{
			float targetDent = 0f;
			if (GluteWaveConfig.ContactEnabled && Time.time - ContactTime[side] < 0.08f)
			{
				targetDent = ((!GluteWaveConfig.ContactForceDriven) ? (ContactDepth[side] * GluteWaveConfig.ContactStrength) : (GluteContactResponse.CompressionFromForce(ContactForceNewtons[side], GluteWaveConfig.ContactHalfForce, GluteWaveConfig.ContactStrength) * GluteWaveConfig.ContactHold));
			}
			if (dt > 0f && GluteWaveConfig.ContactEnabled && GluteWaveConfig.ContactForceDriven)
			{
				Contacts[side].ApplyImpulse(pendingContactVelocity[side] * GluteWaveConfig.ContactImpact);
			}
			pendingContactVelocity[side] = 0f;
			Contacts[side].Step(targetDent, dt, GluteWaveConfig.ContactBulge);
			Vector3 vector = pelvis.TransformPoint(contactPointLocal[side]);
			Vector3 normalized = pelvis.TransformDirection(contactDirectionLocal[side]).normalized;
			Vector3 forward = pelvis.forward;
			contactCenterRadius[side] = new Vector4(vector.x, vector.y, vector.z, GluteWaveConfig.ContactRadius);
			contactDirectionDepth[side] = new Vector4(normalized.x, normalized.y, normalized.z, Contacts[side].Dent);
			contactUpBulge[side] = new Vector4(forward.x, forward.y, forward.z, Contacts[side].Bulge);
		}

		private void Advance()
		{
			if (lastStep == Time.frameCount || pelvis == null)
			{
				return;
			}
			BindContacts();
			float num = ((lastTime < 0f) ? 0f : (Time.time - lastTime));
			bool flag = num <= 0f || num > 0.25f;
			float num2 = ((StrokeRateProvider != null) ? StrokeRateProvider(transform) : (-1f));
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
			for (int i = 0; i < 2; i++)
			{
				Vector3 vector = pelvis.TransformPoint(anchors[i]);
				Vector3 vector2 = vector - lastAnchor[i];
				bool flag2 = vector2.magnitude > 0.25f && (num <= 0f || vector2.magnitude / num > 10f);
				if (flag || flag2)
				{
					Solvers[i].Reset();
					smoothVelocity[i] = Vector3.zero;
					ResetCount++;
					Contacts[i].Reset();
				}
				else
				{
					Vector3 b = vector2 / num;
					Vector3 vector3 = smoothVelocity[i];
					float t = Mathf.Clamp01(1f - Mathf.Exp((0f - num) / Mathf.Max(0.02f, GluteWaveConfig.VelocitySmooth)));
					smoothVelocity[i] = Vector3.Lerp(vector3, b, t);
					Vector3 acceleration = (smoothVelocity[i] - vector3) / num;
					Solvers[i].Step(acceleration, num, GluteWaveConfig.Strength, GluteWaveConfig.Coupling, GluteWaveConfig.Damping, GluteWaveConfig.MaxDisplacement);
				}
				lastAnchor[i] = vector;
				for (int j = 0; j < 3; j++)
				{
					Vector3 vector4 = Solvers[i].Position[j];
					displacement[i * 3 + j] = new Vector4(vector4.x, vector4.y, vector4.z, 0f);
				}
				AdvanceContact(i, (flag || flag2) ? 0f : num);
			}
			lastTime = Time.time;
			lastStep = Time.frameCount;
		}

		private void Deform(GraphicsBuffer buffer, int count)
		{
			if (!isActiveAndEnabled || !GluteWaveConfig.Enabled || !ClaudeAmbientFleshSensors.Enabled || !Ready || body == null || body.pelvis == null || skin == null || skin.rootBone == null || weights == null || count != weights.Length || shader == null || PaintedVertices == 0)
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
			shader.SetVectorArray("_ContactCenterRadius", body.contactCenterRadius);
			shader.SetVectorArray("_ContactDirectionDepth", body.contactDirectionDepth);
			shader.SetVectorArray("_ContactUpBulge", body.contactUpBulge);
			Vector3 vector = -body.pelvis.up;
			shader.SetVector("_Posterior", new Vector4(vector.x, vector.y, vector.z, 0f));
			shader.SetMatrix("_WorldToBuffer", skin.rootBone.worldToLocalMatrix);
			shader.SetMatrix("_BufferToWorld", skin.rootBone.localToWorldMatrix);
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
				if (collisions[i] != null && contactHandlers[i] != null)
				{
					collisions[i].afterCollision -= contactHandlers[i];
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
