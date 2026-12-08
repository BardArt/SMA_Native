using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Kalagaan
{
	public class VertExmotionBase : MonoBehaviour
	{
		[Serializable]
		public class Parameters
		{
			public bool usePaintDataFromMeshColors;
		}

		[Serializable]
		public class EditorParameters
		{
			public int lastSensorSelected;

			public bool m_showMaterialIDWireFrame;

			public bool m_hideUnselectedMaterialID;

			public float m_gradientFactor = 0.6f;
		}

		public enum eShaderProperty
		{
			KVM_NbSensors,
			KVM_SensorPosition,
			KVM_MotionDirection,
			KVM_RadiusCentripetalTorque,
			KVM_SquashStretch,
			KVM_Speed,
			KVM_MotionAxis,
			KVM_AxisXScale,
			KVM_AxisYScale,
			KVM_AxisZScale,
			KVM_Link,
			KVM_NormalCorrection,
			KVM_NormalSmooth,
			KVM_LinkVB,
			NB_PROPERTIES
		}

		public class GPUKernel
		{
			private int m_kernel;

			private ComputeShader m_cs;

			private int[] m_TGS;

			private int[] m_argOffset;

			public int id => m_kernel;

			public void Init(ComputeShader cs, string name)
			{
				m_cs = cs;
				m_kernel = cs.FindKernel(name);
				cs.GetKernelThreadGroupSizes(m_kernel, out var x, out var y, out var z);
				m_TGS = new int[3]
				{
					(int)x,
					(int)y,
					(int)z
				};
				m_argOffset = new int[3]
				{
					m_TGS[0],
					m_TGS[1],
					m_TGS[2]
				};
			}

			public void Dispatch(int UnityCount)
			{
				m_cs.Dispatch(id, Mathf.FloorToInt(UnityCount / m_TGS[0]) + 1, m_TGS[1], m_TGS[2]);
			}

			public void SetBuffer(string name, ComputeBuffer buff)
			{
				m_cs.SetBuffer(id, name, buff);
			}

			public void SetBuffer(string name, GraphicsBuffer buff)
			{
				m_cs.SetBuffer(id, name, buff);
			}
		}

		public static string version = "1.10.2";

		public string m_version = "1.10.2";

		public static int MAX_SENSOR = 20;

		private static Vector4 ShaderAxisScaleX = new Vector4(1f, 0f, 0f, 1f);

		private static Vector4 ShaderAxisScaleY = new Vector4(0f, 1f, 0f, 1f);

		private static Vector4 ShaderAxisScaleZ = new Vector4(0f, 0f, 1f, 1f);

		private static Vector4[] EmptySensorVectors;

		private static float[] EmptySensorLinks;

		private static readonly ProfilerMarker ShaderUpdateMarker = new ProfilerMarker("VertExmotion.UpdateShaders");

		private static readonly ProfilerMarker ShaderCleanupMarker = new ProfilerMarker("VertExmotion.CleanShaderProperties");

		public static CustomSampler ClaudeGpuScope = CustomSampler.Create("VertExmotion.VBufferUpdate", collectGpuData: true);

		public static bool ClaudeReuseShaderCleanup = true;

		public static bool ClaudeFastVertExmotion = true;

		public static bool ClaudeKill;

		public static bool ClaudeFastShaderPack = true;

		private static readonly List<VertExmotionBase> s_claudeAll = new List<VertExmotionBase>();

		public event Action<GraphicsBuffer, int> ClaudeAfterVertexDeform;

		[HideInInspector]
		public string className = "VertExmotion";

		public bool m_executeOnLateUpdate = true;

		public bool m_dontCheckShaderCompatibility;

		public bool m_useVertexBufferMode;

		public Parameters m_params = new Parameters();

		[HideInInspector]
		public EditorParameters m_editorParams = new EditorParameters();

		[HideInInspector]
		public MaterialPropertyBlock m_matPropBlk;

		private bool ShaderPropertiesCleared;

		[NonSerialized]
		public Mesh m_mesh;

		[NonSerialized]
		private Mesh m_runtimeMeshInstance;

		[HideInInspector]
		public List<VertExmotionSensorBase> m_VertExmotionSensors = new List<VertExmotionSensorBase>();

		[HideInInspector]
		public List<float> m_sensorsLinks = new List<float>();

		[HideInInspector]
		public Color32[] m_vertexColors;

		[HideInInspector]
		public Shader[] m_initialShaders;

		[HideInInspector]
		public bool m_shareMesh;

		[HideInInspector]
		public bool m_meshCopy;

		[HideInInspector]
		public Dictionary<string, List<string>> m_shaderParamNames = new Dictionary<string, List<string>>();

		private static Dictionary<Mesh, Mesh> m_meshPool = new Dictionary<Mesh, Mesh>();

		[HideInInspector]
		public bool m_showEditorPanel = true;

		public bool m_editMode = true;

		[HideInInspector]
		public Vector4[] m_shaderSensorPos;

		[HideInInspector]
		public Vector4[] m_shaderMotionDirection;

		[HideInInspector]
		public Vector4[] m_shaderRCT;

		[HideInInspector]
		public Vector4[] m_shaderSquashStrech;

		[HideInInspector]
		public Vector4[] m_shaderSpeed;

		[HideInInspector]
		public Vector4[] m_shaderMotionAxis;

		[HideInInspector]
		public Vector4[] m_shaderAxisScaleX;

		[HideInInspector]
		public Vector4[] m_shaderAxisScaleY;

		[HideInInspector]
		public Vector4[] m_shaderAxisScaleZ;

		[HideInInspector]
		public float[] m_shaderLink;

		public float m_normalCorrection;

		public float m_normalSmooth = 0.2f;

		public SkinnedMeshRenderer m_smr;

		public MeshFilter m_mf;

		public Renderer m_renderer;

		public static int[] m_shaderPropertyId;

		private int[] m_floatPID;

		private int[] m_vectorArrayPID;

		private int m_floatArrayPID;

		private Vector4[] m_linkVB;

		private ComputeShader m_csGB;

		private GraphicsBuffer m_gb;

		private GPUKernel m_GBKernel;

		private bool m_GBInitialized;

		private bool m_vbInitialized;

		private int lastFrameCount;

		private bool m_OnbeginFrameRegistered;

		private ComputeShader m_csBake;

		private ComputeBuffer m_vertexBuff;

		private ComputeBuffer m_normalBuff;

		private ComputeBuffer m_tangentBuff;

		private ComputeBuffer m_colorBuff;

		private Vector3[] m_originalVertice;

		private Vector3[] m_originalNormals;

		private bool m_bakeMeshInitialized;

		private int m_bakeKernel;

		private Vector4[] m_zeroShaderVectors;

		private float[] m_zeroShaderLinks;

		private bool m_shaderPropertiesClean;

		private Renderer m_cleanedRenderer;

		private bool m_gbKernelIsFast;

		private bool m_nonSkinnedHadSensors;

		private Color[] m_claudePaintOverride;

		private int m_claudeLastPackedCount;

		[HideInInspector]
		public List<VertExmotionSensorBase> Sensors => m_VertExmotionSensors;

		public Renderer renderer
		{
			get
			{
				if (m_renderer == null)
				{
					m_renderer = GetComponent<Renderer>();
				}
				return m_renderer;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void InitClaudeFastVertExmotion()
		{
			ApplyClaudeCliFlags(Environment.GetCommandLineArgs());
		}

		public static void ApplyClaudeCliFlags(string[] args)
		{
			if (args == null)
			{
				return;
			}
			for (int i = 0; i < args.Length; i++)
			{
				string text = args[i];
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (string.Equals(text, "--legacy-vertexmotion", StringComparison.OrdinalIgnoreCase))
				{
					ClaudeFastVertExmotion = false;
				}
				else if (string.Equals(text, "--fast-vertexmotion", StringComparison.OrdinalIgnoreCase))
				{
					ClaudeFastVertExmotion = true;
				}
				else if (string.Equals(text, "--kill-vertexmotion", StringComparison.OrdinalIgnoreCase))
				{
					ClaudeKill = true;
				}
			}
		}

		public static void ClaudeLive(List<VertExmotionBase> into)
		{
			if (into == null)
			{
				return;
			}
			into.Clear();
			for (int num = s_claudeAll.Count - 1; num >= 0; num--)
			{
				VertExmotionBase vertExmotionBase = s_claudeAll[num];
				if (vertExmotionBase == null)
				{
					s_claudeAll.RemoveAt(num);
				}
				else if (vertExmotionBase.gameObject.activeInHierarchy)
				{
					into.Add(vertExmotionBase);
				}
			}
			into.Sort((VertExmotionBase a, VertExmotionBase b) => a.GetEntityId().CompareTo(b.GetEntityId()));
		}

		public void ClaudeMeshChanged()
		{
			ReleaseBuffer(ref m_vertexBuff);
			ReleaseBuffer(ref m_normalBuff);
			ReleaseBuffer(ref m_tangentBuff);
			ReleaseBuffer(ref m_colorBuff);
			ReleaseBuffer(ref m_gb);
			m_claudePaintOverride = null;
			m_GBInitialized = false;
		}

		public void ClaudeSetPaintOverride(Color[] paint)
		{
			m_claudePaintOverride = paint;
			if (m_colorBuff != null && paint != null && paint.Length == m_colorBuff.count)
			{
				m_colorBuff.SetData(paint);
			}
		}

		private void Awake()
		{
			if (!s_claudeAll.Contains(this))
			{
				s_claudeAll.Add(this);
			}
			m_smr = GetComponent<SkinnedMeshRenderer>();
			m_mf = GetComponent<MeshFilter>();
			InitShaderParam();
			DisableMotion();
			Collider component = GetComponent<Collider>();
			if (component != null)
			{
				IgnoreCollision(component, ignore: true);
			}
			if (!SystemInfo.supportsComputeShaders && m_useVertexBufferMode)
			{
				Debug.LogWarning("VertExmotion : Compute shader not supported");
				m_useVertexBufferMode = false;
			}
			if (!m_params.usePaintDataFromMeshColors && Application.isPlaying)
			{
				ApplyMotionData();
			}
		}

		public static float GetScaleFactor(Transform t)
		{
			return (t.lossyScale.x + t.lossyScale.y + t.lossyScale.z) / 3f;
		}

		private void InitShaderParam()
		{
			if (m_shaderPropertyId == null)
			{
				m_shaderPropertyId = new int[14];
				m_shaderPropertyId[0] = Shader.PropertyToID("KVM_NbSensors");
				m_shaderPropertyId[1] = Shader.PropertyToID("KVM_SensorPosition");
				m_shaderPropertyId[2] = Shader.PropertyToID("KVM_MotionDirection");
				m_shaderPropertyId[3] = Shader.PropertyToID("KVM_RadiusCentripetalTorque");
				m_shaderPropertyId[4] = Shader.PropertyToID("KVM_SquashStretch");
				m_shaderPropertyId[5] = Shader.PropertyToID("KVM_Speed");
				m_shaderPropertyId[6] = Shader.PropertyToID("KVM_MotionAxis");
				m_shaderPropertyId[7] = Shader.PropertyToID("KVM_AxisXScale");
				m_shaderPropertyId[8] = Shader.PropertyToID("KVM_AxisYScale");
				m_shaderPropertyId[9] = Shader.PropertyToID("KVM_AxisZScale");
				m_shaderPropertyId[10] = Shader.PropertyToID("KVM_Link");
				m_shaderPropertyId[11] = Shader.PropertyToID("KVM_NormalCorrection");
				m_shaderPropertyId[12] = Shader.PropertyToID("KVM_NormalSmooth");
				m_shaderPropertyId[13] = Shader.PropertyToID("KVM_LinkVB");
			}
			int mAX_SENSOR = MAX_SENSOR;
			m_shaderSensorPos = new Vector4[mAX_SENSOR];
			m_shaderMotionDirection = new Vector4[mAX_SENSOR];
			m_shaderRCT = new Vector4[mAX_SENSOR];
			m_shaderSquashStrech = new Vector4[mAX_SENSOR];
			m_shaderSpeed = new Vector4[mAX_SENSOR];
			m_shaderMotionAxis = new Vector4[mAX_SENSOR];
			m_shaderAxisScaleX = new Vector4[mAX_SENSOR];
			m_shaderAxisScaleY = new Vector4[mAX_SENSOR];
			m_shaderAxisScaleZ = new Vector4[mAX_SENSOR];
			m_shaderLink = new float[mAX_SENSOR];
			for (int i = 0; i < m_shaderSensorPos.Length; i++)
			{
				m_shaderSensorPos[i] = Vector4.zero;
				m_shaderMotionDirection[i] = Vector4.zero;
				m_shaderRCT[i] = Vector4.zero;
				m_shaderSquashStrech[i] = Vector4.zero;
				m_shaderSpeed[i] = Vector4.zero;
				m_shaderMotionAxis[i] = Vector4.zero;
				m_shaderAxisScaleX[i] = new Vector4(1f, 0f, 0f, 1f);
				m_shaderAxisScaleY[i] = new Vector4(0f, 1f, 0f, 1f);
				m_shaderAxisScaleZ[i] = new Vector4(0f, 0f, 1f, 1f);
				m_shaderLink[i] = 0f;
			}
			m_matPropBlk ??= new MaterialPropertyBlock();
			renderer.GetPropertyBlock(m_matPropBlk);
			m_matPropBlk.SetFloat(m_shaderPropertyId[0], m_VertExmotionSensors.Count);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[1], m_shaderSensorPos);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[2], m_shaderMotionDirection);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[3], m_shaderRCT);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[4], m_shaderSquashStrech);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[5], m_shaderSpeed);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[6], m_shaderMotionAxis);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[7], m_shaderAxisScaleX);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[8], m_shaderAxisScaleY);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[9], m_shaderAxisScaleZ);
			m_matPropBlk.SetFloatArray(m_shaderPropertyId[10], m_shaderLink);
			renderer.SetPropertyBlock(m_matPropBlk);
			ShaderPropertiesCleared = false;
			m_shaderPropertiesClean = false;
			m_claudeLastPackedCount = MAX_SENSOR;
		}

		public Mesh GetMesh()
		{
			MeshFilter component = GetComponent<MeshFilter>();
			if ((bool)component)
			{
				if (Application.isPlaying)
				{
					return component.mesh;
				}
				return component.sharedMesh;
			}
			SkinnedMeshRenderer component2 = GetComponent<SkinnedMeshRenderer>();
			if ((bool)component2)
			{
				_ = Application.isPlaying;
				return component2.sharedMesh;
			}
			return null;
		}

		public void SetMesh(Mesh m)
		{
			MeshFilter component = GetComponent<MeshFilter>();
			if ((bool)component)
			{
				if (Application.isPlaying)
				{
					component.mesh = m;
				}
				else
				{
					component.sharedMesh = m;
				}
			}
			SkinnedMeshRenderer component2 = GetComponent<SkinnedMeshRenderer>();
			if ((bool)component2)
			{
				component2.sharedMesh = m;
			}
		}

		public void InitMesh()
		{
			if (renderer == null)
			{
				return;
			}
			Material[] array = ((!Application.isPlaying) ? renderer.sharedMaterials : renderer.materials);
			if (m_initialShaders == null || m_initialShaders.Length != array.Length)
			{
				m_initialShaders = new Shader[array.Length];
				for (int i = 0; i < m_initialShaders.Length; i++)
				{
					m_initialShaders[i] = array[i].shader;
				}
			}
			if (m_mesh != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(m_mesh);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_mesh);
				}
			}
			m_meshCopy = false;
			MeshFilter component = GetComponent<MeshFilter>();
			if ((bool)component)
			{
				if (Application.isPlaying)
				{
					m_mesh = component.mesh;
				}
				else
				{
					m_mesh = component.sharedMesh;
				}
			}
			SkinnedMeshRenderer component2 = GetComponent<SkinnedMeshRenderer>();
			if ((bool)component2)
			{
				if (Application.isPlaying)
				{
					m_mesh = component2.sharedMesh;
				}
				else if (component2.sharedMesh != null)
				{
					m_mesh = UnityEngine.Object.Instantiate(component2.sharedMesh);
					component2.BakeMesh(m_mesh);
					m_meshCopy = true;
				}
			}
			DisableMotion();
		}

		public void ApplyMotionData()
		{
			MeshFilter component = GetComponent<MeshFilter>();
			if ((bool)component && Application.isPlaying)
			{
				if (m_shareMesh)
				{
					Mesh sharedMesh = component.sharedMesh;
					if (!m_meshPool.ContainsKey(sharedMesh))
					{
						component.mesh.colors32 = m_vertexColors;
						m_meshPool.Add(sharedMesh, component.mesh);
					}
					else
					{
						component.mesh = m_meshPool[sharedMesh];
					}
				}
				else
				{
					component.mesh.colors32 = m_vertexColors;
					m_runtimeMeshInstance = component.mesh;
				}
			}
			SkinnedMeshRenderer component2 = GetComponent<SkinnedMeshRenderer>();
			if ((bool)component2 && m_vertexColors != null && m_vertexColors.Length == component2.sharedMesh.vertexCount)
			{
				if (Application.isPlaying)
				{
					component2.sharedMesh = UnityEngine.Object.Instantiate(component2.sharedMesh);
				}
				component2.sharedMesh.colors32 = m_vertexColors;
				m_runtimeMeshInstance = component2.sharedMesh;
			}
		}

		public void InitVertices()
		{
			InitMesh();
			if (m_mesh == null || (m_vertexColors != null && m_vertexColors.Length != 0 && m_vertexColors.Length == m_mesh.colors.Length))
			{
				return;
			}
			if (m_mesh.colors.Length == 0)
			{
				if (m_vertexColors == null || m_vertexColors.Length != m_mesh.vertexCount)
				{
					m_vertexColors = new Color32[m_mesh.vertices.Length];
				}
				m_mesh.colors32 = m_vertexColors;
			}
			else
			{
				m_vertexColors = m_mesh.colors32;
			}
		}

		public void Update()
		{
			if (!m_executeOnLateUpdate)
			{
				UpdateShaders();
			}
		}

		public void LateUpdate()
		{
			if (m_executeOnLateUpdate)
			{
				UpdateShaders();
			}
		}

		public void UpdateShaders()
		{
			using (ShaderUpdateMarker.Auto())
			{
				UpdateShadersCore();
			}
		}

		private void UpdateShadersCore()
		{
			if (ClaudeKill || !Application.isPlaying)
			{
				return;
			}
			if (ClaudeFastShaderPack)
			{
				int num = 0;
				for (int i = 0; i < m_VertExmotionSensors.Count && num < MAX_SENSOR; i++)
				{
					VertExmotionSensorBase vertExmotionSensorBase = m_VertExmotionSensors[i];
					if (vertExmotionSensorBase == null)
					{
						m_VertExmotionSensors.RemoveAt(i--);
						continue;
					}
					Transform t = vertExmotionSensorBase.transform;
					float scaleFactor = GetScaleFactor(t);
					Vector3 position = t.position;
					m_shaderSensorPos[num] = new Vector4(position.x, position.y, position.z, vertExmotionSensorBase.m_layerID);
					Vector3 motionDirection = vertExmotionSensorBase.m_motionDirection;
					m_shaderMotionDirection[num] = new Vector4(motionDirection.x, motionDirection.y, motionDirection.z, vertExmotionSensorBase.m_params.power);
					m_shaderRCT[num] = new Vector4(vertExmotionSensorBase.m_envelopRadius * scaleFactor, vertExmotionSensorBase.m_centripetalForce * scaleFactor, vertExmotionSensorBase.m_motionTorqueForce, 0f);
					m_shaderSquashStrech[num].x = vertExmotionSensorBase.m_params.fx.squash;
					m_shaderSquashStrech[num].y = vertExmotionSensorBase.m_stretch;
					m_shaderSpeed[num] = vertExmotionSensorBase.m_speedStrech;
					m_shaderMotionAxis[num] = vertExmotionSensorBase.m_torqueAxis;
					Vector3 scale = vertExmotionSensorBase.m_params.scale;
					if (scale.x == 1f && scale.y == 1f && scale.z == 1f)
					{
						m_shaderAxisScaleX[num] = ShaderAxisScaleX;
						m_shaderAxisScaleY[num] = ShaderAxisScaleY;
						m_shaderAxisScaleZ[num] = ShaderAxisScaleZ;
					}
					else
					{
						Vector3 right = t.right;
						m_shaderAxisScaleX[num] = new Vector4(right.x, right.y, right.z, scale.x);
						Vector3 up = t.up;
						m_shaderAxisScaleY[num] = new Vector4(up.x, up.y, up.z, scale.y);
						Vector3 forward = t.forward;
						m_shaderAxisScaleZ[num] = new Vector4(forward.x, forward.y, forward.z, scale.z);
					}
					m_shaderLink[num] = ((num < m_sensorsLinks.Count) ? m_sensorsLinks[num] : 0f);
					num++;
				}
				int num2 = Math.Min(m_claudeLastPackedCount, MAX_SENSOR);
				for (int j = num; j < num2; j++)
				{
					m_shaderSensorPos[j] = Vector4.zero;
					m_shaderMotionDirection[j] = Vector4.zero;
					m_shaderRCT[j] = Vector4.zero;
					m_shaderSquashStrech[j] = Vector4.zero;
					m_shaderSpeed[j] = Vector4.zero;
					m_shaderMotionAxis[j] = Vector4.zero;
					m_shaderAxisScaleX[j] = ShaderAxisScaleX;
					m_shaderAxisScaleY[j] = ShaderAxisScaleY;
					m_shaderAxisScaleZ[j] = ShaderAxisScaleZ;
					m_shaderLink[j] = 0f;
				}
				m_claudeLastPackedCount = num;
			}
			else
			{
				for (int k = 0; k < MAX_SENSOR; k++)
				{
					if (k < m_VertExmotionSensors.Count)
					{
						if (m_VertExmotionSensors[k] == null)
						{
							m_VertExmotionSensors.RemoveAt(k--);
							continue;
						}
						m_shaderSensorPos[k] = m_VertExmotionSensors[k].transform.position;
						m_shaderSensorPos[k].w = m_VertExmotionSensors[k].m_layerID;
						m_shaderMotionDirection[k] = m_VertExmotionSensors[k].m_motionDirection;
						m_shaderMotionDirection[k].w = m_VertExmotionSensors[k].m_params.power;
						Vector4 zero = Vector4.zero;
						zero.x = m_VertExmotionSensors[k].m_envelopRadius * GetScaleFactor(m_VertExmotionSensors[k].transform);
						zero.y = m_VertExmotionSensors[k].m_centripetalForce * GetScaleFactor(m_VertExmotionSensors[k].transform);
						zero.z = m_VertExmotionSensors[k].m_motionTorqueForce;
						m_shaderRCT[k] = zero;
						m_shaderSquashStrech[k].x = m_VertExmotionSensors[k].m_params.fx.squash;
						m_shaderSquashStrech[k].y = m_VertExmotionSensors[k].m_stretch;
						m_shaderSpeed[k] = m_VertExmotionSensors[k].m_speedStrech;
						m_shaderMotionAxis[k] = m_VertExmotionSensors[k].m_torqueAxis;
						Vector3 right2 = m_VertExmotionSensors[k].transform.right;
						m_shaderAxisScaleX[k].x = right2.x;
						m_shaderAxisScaleX[k].y = right2.y;
						m_shaderAxisScaleX[k].z = right2.z;
						m_shaderAxisScaleX[k].w = m_VertExmotionSensors[k].m_params.scale.x;
						right2 = m_VertExmotionSensors[k].transform.up;
						m_shaderAxisScaleY[k].x = right2.x;
						m_shaderAxisScaleY[k].y = right2.y;
						m_shaderAxisScaleY[k].z = right2.z;
						m_shaderAxisScaleY[k].w = m_VertExmotionSensors[k].m_params.scale.y;
						right2 = m_VertExmotionSensors[k].transform.forward;
						m_shaderAxisScaleZ[k].x = right2.x;
						m_shaderAxisScaleZ[k].y = right2.y;
						m_shaderAxisScaleZ[k].z = right2.z;
						m_shaderAxisScaleZ[k].w = m_VertExmotionSensors[k].m_params.scale.z;
						if (k < m_sensorsLinks.Count)
						{
							m_shaderLink[k] = m_sensorsLinks[k];
						}
						else
						{
							m_shaderLink[k] = 0f;
						}
					}
					else
					{
						m_shaderSensorPos[k] = Vector4.zero;
						m_shaderMotionDirection[k] = Vector4.zero;
						m_shaderRCT[k] = Vector4.zero;
						m_shaderSquashStrech[k] = Vector4.zero;
						m_shaderSpeed[k] = Vector4.zero;
						m_shaderMotionAxis[k] = Vector4.zero;
						m_shaderAxisScaleX[k] = ShaderAxisScaleX;
						m_shaderAxisScaleY[k] = ShaderAxisScaleY;
						m_shaderAxisScaleZ[k] = ShaderAxisScaleZ;
					}
				}
				m_claudeLastPackedCount = MAX_SENSOR;
			}
			if (!m_useVertexBufferMode)
			{
				m_matPropBlk ??= new MaterialPropertyBlock();
				renderer.GetPropertyBlock(m_matPropBlk);
				m_matPropBlk.SetFloat(m_shaderPropertyId[0], m_VertExmotionSensors.Count);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[1], m_shaderSensorPos);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[2], m_shaderMotionDirection);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[3], m_shaderRCT);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[4], m_shaderSquashStrech);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[5], m_shaderSpeed);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[6], m_shaderMotionAxis);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[7], m_shaderAxisScaleX);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[8], m_shaderAxisScaleY);
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[9], m_shaderAxisScaleZ);
				m_matPropBlk.SetFloatArray(m_shaderPropertyId[10], m_shaderLink);
				m_matPropBlk.SetFloat(m_shaderPropertyId[11], m_normalCorrection);
				m_matPropBlk.SetFloat(m_shaderPropertyId[12], m_normalSmooth);
				renderer.SetPropertyBlock(m_matPropBlk);
				ShaderPropertiesCleared = false;
				m_shaderPropertiesClean = false;
			}
			else if (ClaudeReuseShaderCleanup)
			{
				if (!m_shaderPropertiesClean || m_cleanedRenderer != renderer || m_zeroShaderVectors == null || m_zeroShaderVectors.Length != MAX_SENSOR)
				{
					CleanShaderProperties();
				}
			}
			else if (!ShaderPropertiesCleared)
			{
				CleanShaderProperties();
			}
		}

		public void DisableMotion()
		{
			CleanShaderProperties();
		}

		public void CleanShaderProperties()
		{
			using (ShaderCleanupMarker.Auto())
			{
				CleanShaderPropertiesCore();
			}
		}

		private void CleanShaderPropertiesCore()
		{
			if (m_shaderPropertyId == null)
			{
				InitShaderParam();
			}
			if (ClaudeReuseShaderCleanup)
			{
				if (m_zeroShaderVectors == null || m_zeroShaderVectors.Length != MAX_SENSOR)
				{
					m_zeroShaderVectors = new Vector4[MAX_SENSOR];
					m_zeroShaderLinks = new float[MAX_SENSOR];
				}
				m_matPropBlk ??= new MaterialPropertyBlock();
				renderer.GetPropertyBlock(m_matPropBlk);
				m_matPropBlk.SetFloat(m_shaderPropertyId[0], 0f);
				for (int i = (int)eShaderProperty.KVM_SensorPosition; i < (int)eShaderProperty.KVM_Link; i++)
				{
					m_matPropBlk.SetVectorArray(m_shaderPropertyId[i], m_zeroShaderVectors);
				}
				m_matPropBlk.SetFloatArray(m_shaderPropertyId[10], m_zeroShaderLinks);
				renderer.SetPropertyBlock(m_matPropBlk);
				ShaderPropertiesCleared = true;
				m_shaderPropertiesClean = true;
				m_cleanedRenderer = renderer;
				return;
			}
			if (EmptySensorVectors == null || EmptySensorVectors.Length != MAX_SENSOR)
			{
				EmptySensorVectors = new Vector4[MAX_SENSOR];
				EmptySensorLinks = new float[MAX_SENSOR];
			}
			m_matPropBlk ??= new MaterialPropertyBlock();
			renderer.GetPropertyBlock(m_matPropBlk);
			m_matPropBlk.SetFloat(m_shaderPropertyId[0], 0f);
			for (int j = (int)eShaderProperty.KVM_SensorPosition; j < (int)eShaderProperty.KVM_Link; j++)
			{
				m_matPropBlk.SetVectorArray(m_shaderPropertyId[j], EmptySensorVectors);
			}
			m_matPropBlk.SetFloatArray(m_shaderPropertyId[10], EmptySensorLinks);
			renderer.SetPropertyBlock(m_matPropBlk);
			ShaderPropertiesCleared = true;
		}

		public void SetTimeScale(float timeScale)
		{
			for (int i = 0; i < m_VertExmotionSensors.Count; i++)
			{
				m_VertExmotionSensors[i].timeScale = timeScale;
			}
		}

		public VertExmotionSensorBase CreateSensor()
		{
			return CreateSensor("VertExmotion Sensor");
		}

		public VertExmotionSensorBase CreateSensor(string name)
		{
			GameObject obj = new GameObject(name);
			VertExmotionSensorBase vertExmotionSensorBase = obj.AddComponent<VertExmotionSensorBase>();
			obj.transform.parent = base.transform;
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
			vertExmotionSensorBase.m_parent = base.transform;
			return vertExmotionSensorBase;
		}

		public void AddSensor(VertExmotionSensorBase sensor)
		{
			if (!(sensor == null))
			{
				while (m_sensorsLinks.Count < Sensors.Count)
				{
					m_sensorsLinks.Add(0f);
				}
				Sensors.Add(sensor);
				m_sensorsLinks.Add(0f);
			}
		}

		public void AddSensor(VertExmotionSensorBase sensor, bool linked)
		{
			if (sensor == null)
			{
				return;
			}
			if (m_sensorsLinks.Count > Sensors.Count)
			{
				m_sensorsLinks.RemoveRange(Sensors.Count, m_sensorsLinks.Count - Sensors.Count);
			}
			while (m_sensorsLinks.Count < Sensors.Count)
			{
				m_sensorsLinks.Add(0f);
			}
			if (linked && Sensors.Count > 0)
			{
				int index = m_sensorsLinks.Count - 1;
				if (m_sensorsLinks[index] == 0f)
				{
					m_sensorsLinks[index] = 1f;
				}
				if (m_sensorsLinks[index] == -1f)
				{
					m_sensorsLinks[index] = 2f;
				}
				m_sensorsLinks.Add(-1f);
			}
			else
			{
				m_sensorsLinks.Add(0f);
			}
			Sensors.Add(sensor);
		}

		public void RemoveSensor(VertExmotionSensorBase sensor)
		{
			int num = Sensors.FindIndex((VertExmotionSensorBase s) => s == sensor);
			if (num == -1)
			{
				return;
			}
			while (m_sensorsLinks.Count < Sensors.Count)
			{
				m_sensorsLinks.Add(0f);
			}
			Sensors.RemoveAt(num);
			if (m_sensorsLinks.Count > 0)
			{
				switch ((int)m_sensorsLinks[num])
				{
				case 1:
					if (m_sensorsLinks.Count > num + 1)
					{
						m_sensorsLinks[num + 1] = 1f;
					}
					break;
				case -1:
					if (num > 0)
					{
						if (m_sensorsLinks[num - 1] == 1f)
						{
							m_sensorsLinks[num - 1] = 0f;
						}
						else if (m_sensorsLinks[num - 1] == 2f)
						{
							m_sensorsLinks[num - 1] = -1f;
						}
					}
					break;
				}
			}
			m_sensorsLinks.RemoveAt(num);
		}

		public void Link(VertExmotionSensorBase sensor)
		{
			Link(Sensors.IndexOf(sensor));
		}

		public void Link(int sensorId)
		{
			if (sensorId > Sensors.Count || sensorId < 0)
			{
				return;
			}
			while (m_sensorsLinks.Count < Sensors.Count)
			{
				m_sensorsLinks.Add(0f);
			}
			if (sensorId <= 0)
			{
				return;
			}
			int index = sensorId - 1;
			switch ((int)m_sensorsLinks[sensorId])
			{
			case 0:
				if ((int)m_sensorsLinks[index] == -1)
				{
					m_sensorsLinks[index] = 2f;
				}
				else
				{
					m_sensorsLinks[index] = 1f;
				}
				m_sensorsLinks[sensorId] = -1f;
				break;
			case 1:
				if ((int)m_sensorsLinks[index] == -1)
				{
					m_sensorsLinks[index] = 2f;
				}
				else
				{
					m_sensorsLinks[index] = 2f;
				}
				m_sensorsLinks[sensorId] = 2f;
				break;
			}
		}

		public void UnLink(VertExmotionSensorBase sensor)
		{
			UnLink(Sensors.IndexOf(sensor));
		}

		public void UnLink(int sensorId)
		{
			if (sensorId > Sensors.Count || sensorId < 0)
			{
				return;
			}
			while (m_sensorsLinks.Count < Sensors.Count)
			{
				m_sensorsLinks.Add(0f);
			}
			if (sensorId <= 0)
			{
				return;
			}
			int index = sensorId - 1;
			switch ((int)m_sensorsLinks[sensorId])
			{
			case -1:
				if ((int)m_sensorsLinks[index] == 1)
				{
					m_sensorsLinks[index] = 0f;
				}
				else
				{
					m_sensorsLinks[index] = -1f;
				}
				break;
			case 2:
			{
				if ((int)m_sensorsLinks[index] == 1)
				{
					m_sensorsLinks[index] = 0f;
				}
				else
				{
					m_sensorsLinks[index] = -1f;
				}
				int num = sensorId + 1;
				if (num < m_sensorsLinks.Count)
				{
					m_sensorsLinks[num] = 1f;
				}
				break;
			}
			}
			m_sensorsLinks[sensorId] = 0f;
		}

		public static bool ClassExists(string className)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type[] types = assemblies[i].GetTypes();
				for (int j = 0; j < types.Length; j++)
				{
					if (types[j].Name == className)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static Type ClassType(string className)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type[] types = assemblies[i].GetTypes();
				foreach (Type type in types)
				{
					if (type.Name == className)
					{
						return type;
					}
				}
			}
			return null;
		}

		private void OnDisable()
		{
			CleanShaderProperties();
			if (m_OnbeginFrameRegistered)
			{
				RenderPipelineManager.beginContextRendering -= OnBeginFrameRendering;
				m_OnbeginFrameRegistered = false;
			}
		}

		private void ReleaseBuffer(ref ComputeBuffer Buffer)
		{
			if (Buffer != null)
			{
				Buffer.Release();
			}
			Buffer = null;
		}

		private void ReleaseBuffer(ref GraphicsBuffer Buffer)
		{
			if (Buffer != null)
			{
				Buffer.Release();
			}
			Buffer = null;
		}

		private void OnDestroy()
		{
			s_claudeAll.Remove(this);
			DisableMotion();
			if (m_mesh != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(m_mesh);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_mesh);
				}
			}
			if (m_runtimeMeshInstance != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(m_runtimeMeshInstance);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_runtimeMeshInstance);
				}
			}
			if (m_csGB != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(m_csGB);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_csGB);
				}
				m_csGB = null;
			}
			if (m_csBake != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(m_csBake);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(m_csBake);
				}
				m_csBake = null;
			}
			ReleaseBuffer(ref m_vertexBuff);
			ReleaseBuffer(ref m_normalBuff);
			ReleaseBuffer(ref m_tangentBuff);
			ReleaseBuffer(ref m_colorBuff);
			ReleaseBuffer(ref m_gb);
		}

		public void IgnoreFrame()
		{
			for (int i = 0; i < m_VertExmotionSensors.Count; i++)
			{
				m_VertExmotionSensors[i].IgnoreFrame();
			}
		}

		public void ResetMotion()
		{
			for (int i = 0; i < m_VertExmotionSensors.Count; i++)
			{
				m_VertExmotionSensors[i].ResetMotion();
			}
		}

		public void IgnoreCollision(Collider collider, bool ignore)
		{
			for (int i = 0; i < m_VertExmotionSensors.Count; i++)
			{
				m_VertExmotionSensors[i].IgnoreCollision(collider, ignore);
			}
		}

		private void UpdateComputeShaderArray(ref ComputeShader cs)
		{
			cs.SetFloat(m_shaderPropertyId[0], m_VertExmotionSensors.Count);
			cs.SetVectorArray(m_shaderPropertyId[1], m_shaderSensorPos);
			cs.SetVectorArray(m_shaderPropertyId[2], m_shaderMotionDirection);
			cs.SetVectorArray(m_shaderPropertyId[3], m_shaderRCT);
			cs.SetVectorArray(m_shaderPropertyId[4], m_shaderSquashStrech);
			cs.SetVectorArray(m_shaderPropertyId[5], m_shaderSpeed);
			cs.SetVectorArray(m_shaderPropertyId[6], m_shaderMotionAxis);
			cs.SetVectorArray(m_shaderPropertyId[7], m_shaderAxisScaleX);
			cs.SetVectorArray(m_shaderPropertyId[8], m_shaderAxisScaleY);
			cs.SetVectorArray(m_shaderPropertyId[9], m_shaderAxisScaleZ);
			if (m_linkVB == null)
			{
				m_linkVB = new Vector4[m_shaderLink.Length];
				for (int i = 0; i < m_shaderLink.Length; i++)
				{
					m_linkVB[i] = new Vector4(m_shaderLink[i], 0f, 0f, 0f);
				}
				cs.SetVectorArray(m_shaderPropertyId[13], m_linkVB);
			}
			cs.SetFloat(m_shaderPropertyId[12], m_normalSmooth);
			cs.SetFloat(m_shaderPropertyId[11], m_normalCorrection);
		}

		private Mesh GetMeshRef()
		{
			if (m_mf != null)
			{
				return m_mf.sharedMesh;
			}
			if (m_smr != null)
			{
				return m_smr.sharedMesh;
			}
			return null;
		}

		private void InitVertexBuffer()
		{
			if (m_mf != null)
			{
				m_mf.sharedMesh.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
			}
			m_vbInitialized = true;
		}

		private void GetVertexBuffer(ref GraphicsBuffer vb, out int nbVertex)
		{
			nbVertex = 0;
			if (vb != null)
			{
				vb.Dispose();
			}
			if (m_smr != null)
			{
				vb = m_smr.GetVertexBuffer();
				nbVertex = m_smr.sharedMesh.vertexCount;
			}
			if (m_mf != null)
			{
				if (!m_vbInitialized)
				{
					InitVertexBuffer();
				}
				if (Application.isPlaying)
				{
					vb = m_mf.sharedMesh.GetVertexBuffer(0);
					nbVertex = m_mf.sharedMesh.vertexCount;
				}
			}
		}

		private void SelectGBKernel()
		{
			if (m_csGB == null)
			{
				return;
			}
			string name = ((ClaudeFastVertExmotion || !m_csGB.HasKernel("CSMainLegacy")) ? "CSMain" : "CSMainLegacy");
			m_GBKernel = new GPUKernel();
			m_GBKernel.Init(m_csGB, name);
			m_gbKernelIsFast = ClaudeFastVertExmotion;
		}

		public void VBufferInit()
		{
			Mesh meshRef = GetMeshRef();
			if (meshRef == null)
			{
				Debug.Log("Undefined mesh");
				return;
			}
			if (m_csGB == null)
			{
				m_csGB = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>("VertExmotionVBUpdate"));
			}
			if (m_csGB != null)
			{
				SelectGBKernel();
			}
			ReleaseBuffer(ref m_vertexBuff);
			ReleaseBuffer(ref m_normalBuff);
			ReleaseBuffer(ref m_tangentBuff);
			ReleaseBuffer(ref m_colorBuff);
			int vertexCount = meshRef.vertexCount;
			m_vertexBuff = new ComputeBuffer(vertexCount, Marshal.SizeOf(typeof(Vector3)));
			m_normalBuff = new ComputeBuffer(vertexCount, Marshal.SizeOf(typeof(Vector3)));
			m_tangentBuff = new ComputeBuffer(vertexCount, Marshal.SizeOf(typeof(Vector4)));
			m_colorBuff = new ComputeBuffer(vertexCount, Marshal.SizeOf(typeof(Color)));
			m_vertexBuff.SetData(meshRef.vertices);
			m_normalBuff.SetData(meshRef.normals);
			Vector4[] tangents = meshRef.tangents;
			m_tangentBuff.SetData((tangents != null && tangents.Length == vertexCount) ? tangents : new Vector4[vertexCount]);
			Color[] colors = ((m_claudePaintOverride != null && m_claudePaintOverride.Length == vertexCount) ? m_claudePaintOverride : meshRef.colors);
			m_colorBuff.SetData((colors != null && colors.Length == vertexCount) ? colors : new Color[vertexCount]);
			m_GBKernel.SetBuffer("_vertexBuf", m_vertexBuff);
			m_GBKernel.SetBuffer("_normalBuf", m_normalBuff);
			m_GBKernel.SetBuffer("_tangentBuf", m_tangentBuff);
			m_GBKernel.SetBuffer("_colorBuf", m_colorBuff);
			m_csGB.SetBool("_skinnedMesh", m_smr != null);
			m_csGB.SetInt("_VertexCount", vertexCount);
			m_gb = null;
			m_GBInitialized = true;
		}

		public void VBufferUpdate()
		{
			if (ClaudeKill || Time.frameCount == lastFrameCount)
			{
				return;
			}
			lastFrameCount = Time.frameCount;
			if (!Application.isPlaying || !m_useVertexBufferMode)
			{
				return;
			}
			if (ClaudeFastVertExmotion && m_VertExmotionSensors.Count == 0 && this.ClaudeAfterVertexDeform == null && (m_smr != null || !m_nonSkinnedHadSensors))
			{
				return;
			}
			if (!m_GBInitialized)
			{
				VBufferInit();
			}
			if (m_csGB == null)
			{
				return;
			}
			if (m_gbKernelIsFast != ClaudeFastVertExmotion)
			{
				SelectGBKernel();
				m_GBKernel.SetBuffer("_vertexBuf", m_vertexBuff);
				m_GBKernel.SetBuffer("_normalBuf", m_normalBuff);
				m_GBKernel.SetBuffer("_tangentBuf", m_tangentBuff);
				m_GBKernel.SetBuffer("_colorBuf", m_colorBuff);
			}
			int nbVertex = 0;
			GetVertexBuffer(ref m_gb, out nbVertex);
			if (m_gb != null)
			{
				m_nonSkinnedHadSensors = m_VertExmotionSensors.Count > 0;
				ClaudeGpuScope?.Begin();
				try
				{
					UpdateComputeShaderArray(ref m_csGB);
					m_GBKernel.SetBuffer("_VertexBuffer", m_gb);
					m_csGB.SetInt("_VertexBufferStride", m_gb.stride);
					if (m_smr == null)
					{
						m_csGB.SetMatrix("_ObjectToWorld", base.transform.localToWorldMatrix);
						m_csGB.SetMatrix("_WorldToObject", base.transform.worldToLocalMatrix);
					}
					else
					{
						m_csGB.SetMatrix("_ObjectToWorld", m_smr.rootBone.localToWorldMatrix);
						m_csGB.SetMatrix("_WorldToObject", m_smr.rootBone.worldToLocalMatrix);
					}
					m_GBKernel.Dispatch(nbVertex);
					this.ClaudeAfterVertexDeform?.Invoke(m_gb, nbVertex);
				}
				finally
				{
					ClaudeGpuScope?.End();
				}
			}
		}

		private void OnBecameInvisible()
		{
			if (m_OnbeginFrameRegistered)
			{
				RenderPipelineManager.beginContextRendering -= OnBeginFrameRendering;
				m_OnbeginFrameRegistered = false;
			}
		}

		private void OnBecameVisible()
		{
			if (!m_OnbeginFrameRegistered)
			{
				RenderPipelineManager.beginContextRendering += OnBeginFrameRendering;
				m_OnbeginFrameRegistered = true;
			}
		}

		private void OnEnable()
		{
			if (!m_OnbeginFrameRegistered)
			{
				RenderPipelineManager.beginContextRendering += OnBeginFrameRendering;
				m_OnbeginFrameRegistered = true;
			}
		}

		private void OnBeginFrameRendering(ScriptableRenderContext context, List<Camera> cameras)
		{
			VBufferUpdate();
		}

		private void OnWillRenderObject()
		{
			VBufferUpdate();
		}

		public void BakeMeshInit()
		{
			if (m_csBake == null)
			{
				m_csBake = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>("VertExmotionBakeMesh"));
			}
			if (m_csBake != null)
			{
				m_bakeKernel = m_csBake.FindKernel("CSMain");
			}
			if (m_vertexBuff == null)
			{
				ReleaseBuffer(ref m_vertexBuff);
				ReleaseBuffer(ref m_normalBuff);
				ReleaseBuffer(ref m_tangentBuff);
				ReleaseBuffer(ref m_colorBuff);
				m_vertexBuff = new ComputeBuffer(m_mesh.vertexCount, Marshal.SizeOf(typeof(Vector3)));
				m_normalBuff = new ComputeBuffer(m_mesh.vertexCount, Marshal.SizeOf(typeof(Vector3)));
				m_tangentBuff = new ComputeBuffer(m_mesh.vertexCount, Marshal.SizeOf(typeof(Vector4)));
				m_colorBuff = new ComputeBuffer(m_mesh.vertexCount, Marshal.SizeOf(typeof(Color)));
				m_csBake.SetBuffer(m_bakeKernel, "_vertexBuf", m_vertexBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_normalBuf", m_normalBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_tangentBuf", m_tangentBuff);
				m_csBake.SetBuffer(m_bakeKernel, "_colorBuf", m_colorBuff);
			}
			m_bakeMeshInitialized = true;
		}

		public Mesh BakeMesh()
		{
			if (!SystemInfo.supportsComputeShaders)
			{
				Debug.LogError("System doesn't support Compute shaders");
				return null;
			}
			if (m_smr != null)
			{
				if (m_mesh == null)
				{
					m_mesh = new Mesh();
					m_mesh.name = "VertExmotion_BakeMesh";
				}
				m_smr.BakeMesh(m_mesh);
			}
			else
			{
				if (!(m_mf != null))
				{
					return null;
				}
				if (m_mesh == null)
				{
					m_mesh = UnityEngine.Object.Instantiate(m_mf.sharedMesh);
					m_originalVertice = m_mesh.vertices;
					m_originalNormals = m_mesh.normals;
					m_mesh.name = "VertExmotion_BakeMesh";
				}
				else
				{
					m_mesh.vertices = m_originalVertice;
					m_mesh.normals = m_originalNormals;
				}
			}
			m_mesh.MarkDynamic();
			if (!m_bakeMeshInitialized)
			{
				BakeMeshInit();
			}
			if (m_csBake == null)
			{
				Debug.LogError("'VertExmotionBakeMesh.compute' not found");
				return null;
			}
			UpdateShaders();
			UpdateComputeShaderArray(ref m_csBake);
			Vector3[] vertices = m_mesh.vertices;
			Vector3[] normals = m_mesh.normals;
			Vector4[] tangents = m_mesh.tangents;
			Color[] colors = m_mesh.colors;
			m_vertexBuff.SetData(vertices);
			m_normalBuff.SetData(normals);
			m_tangentBuff.SetData(tangents);
			m_colorBuff.SetData(colors);
			m_csBake.SetMatrix("_ObjectToWorld", base.transform.localToWorldMatrix);
			m_csBake.SetMatrix("_WorldToObject", base.transform.worldToLocalMatrix);
			m_csBake.Dispatch(m_bakeKernel, Mathf.CeilToInt((float)m_mesh.vertexCount / 512f), 1, 1);
			m_vertexBuff.GetData(vertices);
			m_normalBuff.GetData(normals);
			m_mesh.vertices = vertices;
			m_mesh.normals = normals;
			return m_mesh;
		}
	}
}
