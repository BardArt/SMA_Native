using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;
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

		private void Awake()
		{
			m_smr = GetComponent<SkinnedMeshRenderer>();
			m_mf = GetComponent<MeshFilter>();
			m_matPropBlk = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(m_matPropBlk);
			CleanShaderProperties();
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
			if (m_matPropBlk == null)
			{
				m_matPropBlk = new MaterialPropertyBlock();
				renderer.GetPropertyBlock(m_matPropBlk);
			}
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
			if (!Application.isPlaying)
			{
				return;
			}
			if (m_matPropBlk == null)
			{
				m_matPropBlk = new MaterialPropertyBlock();
			}
			renderer.GetPropertyBlock(m_matPropBlk);
			for (int i = 0; i < MAX_SENSOR; i++)
			{
				if (i < m_VertExmotionSensors.Count)
				{
					if (m_VertExmotionSensors[i] == null)
					{
						m_VertExmotionSensors.RemoveAt(i--);
						continue;
					}
					m_shaderSensorPos[i] = m_VertExmotionSensors[i].transform.position;
					m_shaderSensorPos[i].w = m_VertExmotionSensors[i].m_layerID;
					m_shaderMotionDirection[i] = m_VertExmotionSensors[i].m_motionDirection;
					m_shaderMotionDirection[i].w = m_VertExmotionSensors[i].m_params.power;
					Vector4 zero = Vector4.zero;
					zero.x = m_VertExmotionSensors[i].m_envelopRadius * GetScaleFactor(m_VertExmotionSensors[i].transform);
					zero.y = m_VertExmotionSensors[i].m_centripetalForce * GetScaleFactor(m_VertExmotionSensors[i].transform);
					zero.z = m_VertExmotionSensors[i].m_motionTorqueForce;
					m_shaderRCT[i] = zero;
					m_shaderSquashStrech[i].x = m_VertExmotionSensors[i].m_params.fx.squash;
					m_shaderSquashStrech[i].y = m_VertExmotionSensors[i].m_stretch;
					m_shaderSpeed[i] = m_VertExmotionSensors[i].m_speedStrech;
					m_shaderMotionAxis[i] = m_VertExmotionSensors[i].m_torqueAxis;
					Vector3 right = m_VertExmotionSensors[i].transform.right;
					m_shaderAxisScaleX[i].x = right.x;
					m_shaderAxisScaleX[i].y = right.y;
					m_shaderAxisScaleX[i].z = right.z;
					m_shaderAxisScaleX[i].w = m_VertExmotionSensors[i].m_params.scale.x;
					right = m_VertExmotionSensors[i].transform.up;
					m_shaderAxisScaleY[i].x = right.x;
					m_shaderAxisScaleY[i].y = right.y;
					m_shaderAxisScaleY[i].z = right.z;
					m_shaderAxisScaleY[i].w = m_VertExmotionSensors[i].m_params.scale.y;
					right = m_VertExmotionSensors[i].transform.forward;
					m_shaderAxisScaleZ[i].x = right.x;
					m_shaderAxisScaleZ[i].y = right.y;
					m_shaderAxisScaleZ[i].z = right.z;
					m_shaderAxisScaleZ[i].w = m_VertExmotionSensors[i].m_params.scale.z;
					if (i < m_sensorsLinks.Count)
					{
						m_shaderLink[i] = m_sensorsLinks[i];
					}
					else
					{
						m_shaderLink[i] = 0f;
					}
				}
				else
				{
					m_shaderSensorPos[i] = Vector4.zero;
					m_shaderMotionDirection[i] = Vector4.zero;
					m_shaderRCT[i] = Vector4.zero;
					m_shaderSquashStrech[i] = Vector4.zero;
					m_shaderSpeed[i] = Vector4.zero;
					m_shaderMotionAxis[i] = Vector4.zero;
					m_shaderAxisScaleX[i] = ShaderAxisScaleX;
					m_shaderAxisScaleY[i] = ShaderAxisScaleY;
					m_shaderAxisScaleZ[i] = ShaderAxisScaleZ;
				}
			}
			if (!m_useVertexBufferMode)
			{
				if (m_matPropBlk == null)
				{
					CleanShaderProperties();
				}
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
			}
			else if (m_matPropBlk != null)
			{
				CleanShaderProperties();
				m_matPropBlk = null;
			}
		}

		public void DisableMotion()
		{
			CleanShaderProperties();
		}

		public void CleanShaderProperties()
		{
			if (m_shaderPropertyId == null)
			{
				InitShaderParam();
			}
			m_matPropBlk = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(m_matPropBlk);
			m_matPropBlk.SetFloat(m_shaderPropertyId[0], 0f);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[1], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[2], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[3], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[4], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[5], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[6], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[7], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[8], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetVectorArray(m_shaderPropertyId[9], new Vector4[MAX_SENSOR]);
			m_matPropBlk.SetFloatArray(m_shaderPropertyId[10], new float[MAX_SENSOR]);
			renderer.SetPropertyBlock(m_matPropBlk);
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
				m_GBKernel = new GPUKernel();
				m_GBKernel.Init(m_csGB, "CSMain");
			}
			m_vertexBuff = new ComputeBuffer(meshRef.vertexCount, Marshal.SizeOf(typeof(Vector3)));
			m_normalBuff = new ComputeBuffer(meshRef.vertexCount, Marshal.SizeOf(typeof(Vector3)));
			m_tangentBuff = new ComputeBuffer(meshRef.vertexCount, Marshal.SizeOf(typeof(Vector4)));
			m_colorBuff = new ComputeBuffer(meshRef.vertexCount, Marshal.SizeOf(typeof(Color)));
			m_vertexBuff.SetData(meshRef.vertices);
			m_normalBuff.SetData(meshRef.normals);
			m_tangentBuff.SetData(meshRef.tangents);
			m_colorBuff.SetData(meshRef.colors);
			m_GBKernel.SetBuffer("_vertexBuf", m_vertexBuff);
			m_GBKernel.SetBuffer("_normalBuf", m_normalBuff);
			m_GBKernel.SetBuffer("_tangentBuf", m_tangentBuff);
			m_GBKernel.SetBuffer("_colorBuf", m_colorBuff);
			m_csGB.SetBool("_skinnedMesh", m_smr != null);
			m_csGB.SetInt("_VertexCount", meshRef.vertexCount);
			m_gb = null;
			m_GBInitialized = true;
		}

		public void VBufferUpdate()
		{
			if (Time.frameCount == lastFrameCount)
			{
				return;
			}
			lastFrameCount = Time.frameCount;
			if (!Application.isPlaying || !m_useVertexBufferMode)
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
			int nbVertex = 0;
			GetVertexBuffer(ref m_gb, out nbVertex);
			if (m_gb != null)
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
