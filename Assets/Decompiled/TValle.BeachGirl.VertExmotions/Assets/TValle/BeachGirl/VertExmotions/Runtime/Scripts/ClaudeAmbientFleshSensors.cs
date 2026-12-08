using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public sealed class BodySnapshot
	{
		private BodySurfacePaint m_surface;

		private Color32[] m_colors;

		private Bounds m_paintedBounds;

		public Bounds PaintedBounds => m_paintedBounds;

		public static BodySnapshot Build(SkinnedMeshRenderer bodySmr, VertExmotionBase bodyVm)
		{
			if (bodySmr == null || bodySmr.sharedMesh == null)
			{
				return null;
			}
			int vertexCount = bodySmr.sharedMesh.vertexCount;
			Color32[] array = null;
			if (bodyVm != null && bodyVm.m_vertexColors != null && bodyVm.m_vertexColors.Length == vertexCount)
			{
				array = bodyVm.m_vertexColors;
			}
			else
			{
				array = bodySmr.sharedMesh.colors32;
				if (array == null || array.Length != vertexCount)
				{
					return null;
				}
			}
			BodySurfacePaint shared = BodySurfacePaint.GetShared(bodySmr);
			if (shared == null || shared.Vertices == null || shared.Vertices.Length != vertexCount)
			{
				return null;
			}
			Vector3[] vertices = shared.Vertices;
			BodySnapshot bodySnapshot = new BodySnapshot();
			bodySnapshot.m_colors = array;
			bool flag = false;
			for (int i = 0; i < vertexCount; i++)
			{
				if (array[i].g != 0)
				{
					if (!flag)
					{
						bodySnapshot.m_paintedBounds = new Bounds(vertices[i], Vector3.zero);
						flag = true;
					}
					else
					{
						bodySnapshot.m_paintedBounds.Encapsulate(vertices[i]);
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			bodySnapshot.m_paintedBounds.Expand(ClaudeAmbientFleshSensors.ClothPaintZero * 2f);
			bodySnapshot.m_surface = shared;
			return bodySnapshot;
		}

		public Color Sample(Vector3 worldPos)
		{
			if (!m_surface.TrySampleClosest(worldPos, ClaudeAmbientFleshSensors.ClothPaintFull, ClaudeAmbientFleshSensors.ClothPaintZero, ClaudeAmbientFleshSensors.ClothSwayScale, out var i0, out var i1, out var i2, out var bary, out var fade))
			{
				return Color.clear;
			}
			Color32 c = m_colors[i0];
			Color32 c2 = m_colors[i1];
			Color32 c3 = m_colors[i2];
			const float inv255 = 1f / 255f;
			float r = ((float)c.r * inv255 * bary.x + (float)c2.r * inv255 * bary.y + (float)c3.r * inv255 * bary.z) * fade;
			float g = ((float)c.g * inv255 * bary.x + (float)c2.g * inv255 * bary.y + (float)c3.g * inv255 * bary.z) * fade;
			float b = ((float)c.b * inv255 * bary.x + (float)c2.b * inv255 * bary.y + (float)c3.b * inv255 * bary.z) * fade;
			float a = (float)c.a * inv255 * bary.x + (float)c2.a * inv255 * bary.y + (float)c3.a * inv255 * bary.z;
			return new Color(r, g, b, a);
		}
	}

	public sealed class ClaudeAmbientFleshSensors : MonoBehaviour
	{
		public static bool ClaudeAmbientEnabled = true;

		public static bool Enabled
		{
			get => ClaudeAmbientEnabled;
			set => ClaudeAmbientEnabled = value;
		}

		public static Func<ClaudeAmbientFleshSensors, ClaudeAmbientFleshSensors, bool> PrepareGluteWave;

		public static Func<ClaudeAmbientFleshSensors, ClaudeAmbientFleshSensors, bool> PrepareTorsoWave;

		public static Func<ClaudeAmbientFleshSensors, bool> BreastsCovered;

		public static float DroopCoverRampSeconds = 0.25f;

		public static float BaseRadius = 0.18f;

		public static float RadiusMul = 1f;

		public static float MotionFactor = 0.14f;

		public static float MaxDistance = 0.03f;

		public static float Inflate = 0f;

		public static float Squash = 0.11f;

		public static float Stretch = 0.075f;

		public static float StretchMinSpeed = 0.05f;

		public static float Damping = 2f;

		public static float Bouncing = 1f;

		public static float VelocityHighPass = 0.15f;

		public static string GluteMatch = "def_glute";

		public static float GluteMotionMul = 1.4f;

		public static float GluteMaxDistMul = 1.6f;

		public static float GluteSquashMul = 1.4f;

		public static float GluteRadiusMul = 1f;

		public static float BreastDroop = 0f;

		public static string DroopMatch = "def_pecho";

		public static float NormalCorrection = 0f;

		public static bool BodyUsesGpuPath = true;

		public static float TorqueAmp = 0.025f;

		public static float TorqueMax = 3.5f;

		public static int SensorLayerID = 0;

		public static int BreastSensorLayerID = 1;

		public static string[] BoneMatch = new string[2] { "def_pecho", "def_glute" };

		public static string[] BoneExclude = new string[2] { "pechobase", ".001" };

		public static string BodySkinName = "CC_Base_Body";

		public static float ClothSwayScale = 1f;

		public static float ClothPaintFull = 0.04f;

		public static float ClothPaintZero = 0.10f;

		public static int ClothPaintVertsPerFrame = 10000;

		public static bool GarmentAmbientEnabled = true;

		private static readonly List<ClaudeAmbientFleshSensors> s_all = new List<ClaudeAmbientFleshSensors>();

		private static readonly HashSet<Transform> s_ignoredRoots = new HashSet<Transform>();

		private static int s_version;

		private static readonly List<VertExmotionBase> s_liveScratch = new List<VertExmotionBase>();

		private VertExmotionBase m_vm;

		private readonly List<VertExmotionSensorBase> m_sensors = new List<VertExmotionSensorBase>();

		private readonly List<string> m_boneNames = new List<string>();

		private readonly List<bool> m_isDroop = new List<bool>();

		private readonly List<bool> m_isGlute = new List<bool>();

		private bool m_built;

		private ClaudeAmbientFleshSensors m_sharedBody;

		private bool m_lastTorsoWave;

		private float m_droopScale = 1f;

		private string m_paintStatus = "";

		private BodySnapshot m_snapshot;

		private int m_snapshotFrame = -1;

		private Coroutine m_paintCoroutine;

		public static IReadOnlyList<ClaudeAmbientFleshSensors> All => s_all;

		public static int Version => s_version;

		public static int instanceCount => s_all.Count;

		public static int totalSensors
		{
			get
			{
				int num = 0;
				for (int i = 0; i < s_all.Count; i++)
				{
					ClaudeAmbientFleshSensors claudeAmbientFleshSensors = s_all[i];
					if (claudeAmbientFleshSensors != null)
					{
						num += claudeAmbientFleshSensors.m_sensors.Count;
					}
				}
				return num;
			}
		}

		public bool IsGarment => m_sharedBody != null;

		public string paintStatus => m_paintStatus;

		public VertExmotionBase TargetVertExmotion => m_vm;

		public ClaudeAmbientFleshSensors SharedBody => m_sharedBody;

		public IReadOnlyList<VertExmotionSensorBase> Sensors => m_sensors;

		public static bool IsRootIgnored(Transform root)
		{
			return root != null && s_ignoredRoots.Contains(root);
		}

		public static void ResetIgnoredRoots()
		{
			s_ignoredRoots.Clear();
		}

		public static void SetRootIgnored(Transform root, bool ignored)
		{
			if (root == null)
			{
				return;
			}
			if (!ignored)
			{
				s_ignoredRoots.Remove(root);
				return;
			}
			s_ignoredRoots.Add(root);
			for (int num = s_all.Count - 1; num >= 0; num--)
			{
				ClaudeAmbientFleshSensors claudeAmbientFleshSensors = s_all[num];
				if (claudeAmbientFleshSensors != null && claudeAmbientFleshSensors.transform.root == root)
				{
					UnityEngine.Object.Destroy(claudeAmbientFleshSensors);
				}
			}
		}

		public static Bounds WorldBounds(SkinnedMeshRenderer smr)
		{
			return BodySurfacePaint.WorldBounds(smr);
		}

		public static void CollectAllSensors(List<VertExmotionSensorBase> into)
		{
			if (into == null)
			{
				return;
			}
			for (int i = 0; i < s_all.Count; i++)
			{
				ClaudeAmbientFleshSensors claudeAmbientFleshSensors = s_all[i];
				if (claudeAmbientFleshSensors == null || claudeAmbientFleshSensors.IsGarment)
				{
					continue;
				}
				for (int j = 0; j < claudeAmbientFleshSensors.m_sensors.Count; j++)
				{
					VertExmotionSensorBase vertExmotionSensorBase = claudeAmbientFleshSensors.m_sensors[j];
					if (vertExmotionSensorBase != null)
					{
						into.Add(vertExmotionSensorBase);
					}
				}
			}
		}

		public static ClaudeAmbientFleshSensors FindBodyFor(Transform t)
		{
			if (t == null)
			{
				return null;
			}
			Transform root = t.root;
			for (int i = 0; i < s_all.Count; i++)
			{
				ClaudeAmbientFleshSensors claudeAmbientFleshSensors = s_all[i];
				if (claudeAmbientFleshSensors != null && claudeAmbientFleshSensors.m_built && claudeAmbientFleshSensors.m_sharedBody == null && claudeAmbientFleshSensors.transform.root == root)
				{
					return claudeAmbientFleshSensors;
				}
			}
			return null;
		}

		public static int AttachAll()
		{
			VertExmotionBase.ClaudeLive(s_liveScratch);
			int num = 0;
			// Pass 1: attach body skins first
			for (int i = 0; i < s_liveScratch.Count; i++)
			{
				VertExmotionBase vertExmotionBase = s_liveScratch[i];
				if (vertExmotionBase == null || IsRootIgnored(vertExmotionBase.transform.root))
				{
					continue;
				}
				if (vertExmotionBase.GetComponent<ClaudeAmbientFleshSensors>() != null)
				{
					continue;
				}
				if (string.IsNullOrEmpty(BodySkinName) || vertExmotionBase.name.IndexOf(BodySkinName, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				ClaudeAmbientFleshSensors claudeAmbientFleshSensors = vertExmotionBase.gameObject.AddComponent<ClaudeAmbientFleshSensors>();
				if (claudeAmbientFleshSensors.Build(vertExmotionBase))
				{
					claudeAmbientFleshSensors.Reconcile();
					num++;
				}
				else
				{
					UnityEngine.Object.Destroy(claudeAmbientFleshSensors);
				}
			}
			// Pass 2: attach garments sharing their character's body sensors
			if (GarmentAmbientEnabled)
			{
				for (int j = 0; j < s_liveScratch.Count; j++)
				{
					VertExmotionBase vertExmotionBase2 = s_liveScratch[j];
					if (vertExmotionBase2 == null || IsRootIgnored(vertExmotionBase2.transform.root))
					{
						continue;
					}
					if (vertExmotionBase2.GetComponent<ClaudeAmbientFleshSensors>() != null)
					{
						continue;
					}
					ClaudeAmbientFleshSensors claudeAmbientFleshSensors2 = FindBodyFor(vertExmotionBase2.transform);
					if (claudeAmbientFleshSensors2 == null)
					{
						continue;
					}
					SkinnedMeshRenderer component = vertExmotionBase2.GetComponent<SkinnedMeshRenderer>();
					if (component == null || component.sharedMesh == null)
					{
						continue;
					}
					ClaudeAmbientFleshSensors claudeAmbientFleshSensors3 = vertExmotionBase2.gameObject.AddComponent<ClaudeAmbientFleshSensors>();
					if (claudeAmbientFleshSensors3.BuildShared(vertExmotionBase2, claudeAmbientFleshSensors2))
					{
						claudeAmbientFleshSensors3.Reconcile();
						num++;
					}
					else
					{
						UnityEngine.Object.Destroy(claudeAmbientFleshSensors3);
					}
				}
			}
			return num;
		}

		public static string MatchedBonesReport()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < s_all.Count; i++)
			{
				ClaudeAmbientFleshSensors claudeAmbientFleshSensors = s_all[i];
				if (claudeAmbientFleshSensors == null)
				{
					continue;
				}
				stringBuilder.Append(claudeAmbientFleshSensors.name);
				stringBuilder.Append(claudeAmbientFleshSensors.IsGarment ? " [garment]" : " [body]");
				stringBuilder.Append(": ");
				for (int j = 0; j < claudeAmbientFleshSensors.m_boneNames.Count; j++)
				{
					if (j > 0) stringBuilder.Append(", ");
					stringBuilder.Append(claudeAmbientFleshSensors.m_boneNames[j]);
				}
				if (claudeAmbientFleshSensors.IsGarment && !string.IsNullOrEmpty(claudeAmbientFleshSensors.m_paintStatus))
				{
					stringBuilder.Append(" (paint=");
					stringBuilder.Append(claudeAmbientFleshSensors.m_paintStatus);
					stringBuilder.Append(')');
				}
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}

		public bool Build(VertExmotionBase vm)
		{
			m_vm = vm;
			if (m_vm == null)
			{
				return false;
			}
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			if (component == null || component.bones == null)
			{
				return false;
			}
			Transform[] bones = component.bones;
			HashSet<Transform> hashSet = new HashSet<Transform>();
			for (int i = 0; i < bones.Length; i++)
			{
				Transform transform = bones[i];
				if (transform == null || !hashSet.Add(transform))
				{
					continue;
				}
				string text = transform.name.ToLowerInvariant();
				if (!MatchesBone(text))
				{
					continue;
				}
				bool flag = !string.IsNullOrEmpty(DroopMatch) && text.Contains(DroopMatch);
				bool flag2 = !string.IsNullOrEmpty(GluteMatch) && text.Contains(GluteMatch);
				GameObject gameObject = new GameObject("ClaudeAmbientSensor_" + transform.name);
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				VertExmotionSensorBase vertExmotionSensorBase = gameObject.AddComponent<VertExmotionSensorBase>();
				vertExmotionSensorBase.m_parent = transform;
				ConfigureSensor(vertExmotionSensorBase, flag, flag2, suppressedByWave: false);
				m_sensors.Add(vertExmotionSensorBase);
				m_isDroop.Add(flag);
				m_isGlute.Add(flag2);
				m_boneNames.Add(transform.name);
			}
			m_built = m_sensors.Count > 0;
			if (m_built)
			{
				if (BodyUsesGpuPath && SystemInfo.supportsComputeShaders)
				{
					m_vm.m_useVertexBufferMode = true;
				}
				s_all.Add(this);
				s_version++;
			}
			return m_built;
		}

		public bool BuildShared(VertExmotionBase vm, ClaudeAmbientFleshSensors body)
		{
			if (vm == null || body == null || !body.m_built || body.m_sensors.Count == 0)
			{
				return false;
			}
			m_vm = vm;
			m_sharedBody = body;
			m_boneNames.Add("shared:" + body.gameObject.name);
			m_built = true;
			if (BodyUsesGpuPath && SystemInfo.supportsComputeShaders)
			{
				m_vm.m_useVertexBufferMode = true;
			}
			s_all.Add(this);
			s_version++;
			m_paintStatus = "painting";
			if (base.isActiveAndEnabled)
			{
				m_paintCoroutine = StartCoroutine(CopyBodyPaint());
			}
			return true;
		}

		private static bool MatchesBone(string lowerName)
		{
			bool flag = false;
			if (BoneMatch != null)
			{
				for (int i = 0; i < BoneMatch.Length; i++)
				{
					string text = BoneMatch[i];
					if (!string.IsNullOrEmpty(text) && lowerName.Contains(text))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			if (BoneExclude != null)
			{
				for (int j = 0; j < BoneExclude.Length; j++)
				{
					string text2 = BoneExclude[j];
					if (!string.IsNullOrEmpty(text2) && lowerName.Contains(text2))
					{
						return false;
					}
				}
			}
			return true;
		}

		private void ConfigureSensor(VertExmotionSensorBase sensor, bool isDroop, bool isGlute, bool suppressedByWave)
		{
			if (sensor == null)
			{
				return;
			}
			float num = BaseRadius * RadiusMul * (isGlute ? GluteRadiusMul : 1f);
			sensor.m_envelopRadius = num;
			sensor.m_layerID = (isDroop ? BreastSensorLayerID : SensorLayerID);
			VertExmotionSensorBase.Parameter p = sensor.m_params;
			float num2 = MaxDistance * (isGlute ? GluteMaxDistMul : 1f);
			float motionFactor = (suppressedByWave ? 0f : (MotionFactor * (isGlute ? GluteMotionMul : 1f)));
			p.translation.motionFactor = motionFactor;
			p.translation.outerMaxDistance = num2;
			p.translation.innerMaxDistance = num2;
			p.inflate = Inflate;
			p.fx.squash = (suppressedByWave ? 0f : (Squash * (isGlute ? GluteSquashMul : 1f)));
			p.fx.stretch = (suppressedByWave ? 0f : Stretch);
			p.fx.stretchMinSpeed = StretchMinSpeed;
			p.damping = Damping;
			p.bouncing = Bouncing;
			p.torque.amplitude = (suppressedByWave ? 0f : TorqueAmp);
			p.torque.max = TorqueMax;
			p.torque.damping = Damping;
			p.torque.bouncing = Bouncing;
			sensor.m_claudeVelocityHighPass = VelocityHighPass;
			float num3 = (isDroop ? (BreastDroop * m_droopScale) : 0f);
			p.translation.gravityInOut = new Vector2(num3, num3);
		}

		public BodySnapshot GetSnapshot()
		{
			if (m_snapshotFrame != Time.frameCount)
			{
				m_snapshot = BodySnapshot.Build(GetComponent<SkinnedMeshRenderer>(), m_vm);
				m_snapshotFrame = Time.frameCount;
			}
			return m_snapshot;
		}

		public void ClaudeMeshChanged()
		{
			if (m_built && m_sharedBody != null && base.isActiveAndEnabled)
			{
				if (m_paintCoroutine != null)
				{
					StopCoroutine(m_paintCoroutine);
				}
				m_paintStatus = "painting";
				m_paintCoroutine = StartCoroutine(CopyBodyPaint());
			}
		}

		private IEnumerator CopyBodyPaint()
		{
			yield return null;
			if (m_sharedBody == null || m_vm == null)
			{
				yield break;
			}
			SkinnedMeshRenderer smr = GetComponent<SkinnedMeshRenderer>();
			if (smr == null || smr.sharedMesh == null)
			{
				yield break;
			}
			int vertexCount = smr.sharedMesh.vertexCount;
			BodySnapshot snapshot = m_sharedBody.GetSnapshot();
			if (snapshot == null)
			{
				m_paintStatus = "body has no paint";
				yield break;
			}
			Bounds bounds = WorldBounds(smr);
			if (!bounds.Intersects(snapshot.PaintedBounds))
			{
				m_paintStatus = "0/" + vertexCount + " (away from painted skin)";
				yield break;
			}
			Vector3[] worldVerts = BodySurfacePaint.BakeWorld(smr);
			Color[] colors = new Color[worldVerts.Length];
			int paintedCount = 0;
			int frames = 1;
			int idx = 0;
			while (idx < worldVerts.Length)
			{
				int budget = Mathf.Max(ClothPaintVertsPerFrame, 1000);
				int end = Mathf.Min(worldVerts.Length, idx + budget);
				while (idx < end)
				{
					Color c = snapshot.Sample(worldVerts[idx]);
					colors[idx] = c;
					if (c.g > 0.0001f)
					{
						paintedCount++;
					}
					idx++;
				}
				if (idx < worldVerts.Length)
				{
					yield return null;
					frames++;
					if (m_vm == null || m_sharedBody == null)
					{
						yield break;
					}
				}
			}
			m_vm.ClaudeSetPaintOverride(colors);
			m_paintStatus = "surface " + paintedCount + "/" + worldVerts.Length + " in " + frames + "f";
			m_paintCoroutine = null;
		}

		public void Reconcile()
		{
			if (!m_built || m_vm == null || IsRootIgnored(base.transform.root))
			{
				return;
			}
			List<VertExmotionSensorBase> sensors = m_vm.Sensors;
			bool isGarment = m_sharedBody != null;
			ClaudeAmbientFleshSensors source = (isGarment ? m_sharedBody : this);
			bool flag = ClaudeAmbientEnabled && (!isGarment || GarmentAmbientEnabled);
			bool gluteWaveActive = flag && PrepareGluteWave != null && PrepareGluteWave(this, source);
			bool torsoWaveActive = flag && PrepareTorsoWave != null && PrepareTorsoWave(this, source);
			List<VertExmotionSensorBase> sourceSensors = source.m_sensors;
			if (flag)
			{
				m_vm.m_normalCorrection = NormalCorrection;
			}
			if (!isGarment)
			{
				bool covered = false;
				if (BreastsCovered != null)
				{
					try
					{
						covered = BreastsCovered(this);
					}
					catch (Exception ex)
					{
						Debug.LogWarning("[ClaudeAmbientFleshSensors] BreastsCovered failed: " + ex);
						BreastsCovered = null;
					}
				}
				float step = ((DroopCoverRampSeconds > 0f) ? (Time.deltaTime / DroopCoverRampSeconds) : 1f);
				float target = (covered ? 0f : 1f);
				m_droopScale = Mathf.MoveTowards(m_droopScale, target, step);
			}
			for (int i = 0; i < sourceSensors.Count; i++)
			{
				VertExmotionSensorBase vertExmotionSensorBase = sourceSensors[i];
				if (vertExmotionSensorBase == null)
				{
					continue;
				}
				bool isGlute = i < source.m_isGlute.Count && source.m_isGlute[i];
				if (flag && !(gluteWaveActive && isGlute))
				{
					if (!isGarment)
					{
						bool isDroop = i < m_isDroop.Count && m_isDroop[i];
						if (isDroop && torsoWaveActive != m_lastTorsoWave)
						{
							vertExmotionSensorBase.ClaudeResetAtCurrentPose();
						}
						ConfigureSensor(vertExmotionSensorBase, isDroop, isGlute, torsoWaveActive && isDroop);
					}
					if (!sensors.Contains(vertExmotionSensorBase))
					{
						m_vm.AddSensor(vertExmotionSensorBase);
					}
				}
				else if (sensors.Contains(vertExmotionSensorBase))
				{
					m_vm.RemoveSensor(vertExmotionSensorBase);
				}
			}
			if (!isGarment)
			{
				m_lastTorsoWave = torsoWaveActive;
			}
		}

		private void LateUpdate()
		{
			if (m_built)
			{
				Reconcile();
			}
		}

		private void OnDestroy()
		{
			s_all.Remove(this);
			s_version++;
			List<VertExmotionSensorBase> list = (IsGarment ? ((m_sharedBody != null) ? m_sharedBody.m_sensors : null) : m_sensors);
			if (m_vm != null && list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					VertExmotionSensorBase vertExmotionSensorBase = list[i];
					if (vertExmotionSensorBase != null)
					{
						m_vm.RemoveSensor(vertExmotionSensorBase);
					}
				}
			}
			if (!IsGarment)
			{
				for (int j = 0; j < m_sensors.Count; j++)
				{
					VertExmotionSensorBase vertExmotionSensorBase2 = m_sensors[j];
					if (vertExmotionSensorBase2 != null)
					{
						UnityEngine.Object.Destroy(vertExmotionSensorBase2.gameObject);
					}
				}
			}
			m_sensors.Clear();
		}
	}
}
