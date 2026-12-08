using System;
using System.Collections.Generic;
using System.Reflection;
using GPUTools.Common.Scripts.PL.Attributes;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Common.Scripts.Utils;
using UnityEngine;

namespace GPUTools.Common.Scripts.PL.Abstract
{
	public class KernelBase : IPass
	{
		private enum PropKind : byte
		{
			None,
			Buffer,
			Texture,
			Int,
			Float,
			Vec3,
			Color,
			Bool,
			Matrix
		}

		private struct FastProp
		{
			public int id;

			public int lengthId;

			public PropKind kind;

			public IBufferWrapper buf;

			public Texture tex;

			public GpuValue<int> vInt;

			public GpuValue<float> vFloat;

			public GpuValue<Vector3> vVec3;

			public GpuValue<Color> vColor;

			public GpuValue<bool> vBool;

			public GpuValue<GpuMatrix4x4> vMat;

			public ComputeBuffer lastBuf;

			public int lastBufCount;

			public Texture lastTex;

			public int lastInt;

			public float lastFloat;

			public Vector3 lastVec3;

			public Color lastColor;

			public bool lastBool;
		}

		protected readonly int KernelId;

		protected readonly List<KeyValuePair<GpuData, object>> Props = new List<KeyValuePair<GpuData, object>>();

		public static bool ComputeDisabled;

		public static bool ClaudeFastKernelBind = true;

		private static readonly Dictionary<EntityId, KernelBase> s_lastBoundOwner = new Dictionary<EntityId, KernelBase>();

		private readonly EntityId m_shaderEntityId;

		private readonly bool m_hasShaderEntityId;

		private FastProp[] m_fastProps;

		public bool IsEnabled { get; set; }

		protected ComputeShader Shader { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetKernelBindStatics()
		{
			ClaudeFastKernelBind = true;
			s_lastBoundOwner.Clear();
			try
			{
				ApplyCliFlags(Environment.GetCommandLineArgs());
			}
			catch
			{
			}
		}

		public static void ApplyCliFlags(string[] args)
		{
			if (args == null)
			{
				return;
			}
			for (int i = 0; i < args.Length; i++)
			{
				string a = args[i];
				if (string.Equals(a, "-sma-legacy-kernel-bind", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "-sma-legacy-wave3", StringComparison.OrdinalIgnoreCase))
				{
					ClaudeFastKernelBind = false;
				}
			}
		}

		public KernelBase(string shaderPath, string kernelName)
		{
			Shader = Resources.Load<ComputeShader>(shaderPath);
			if (Shader != null)
			{
				KernelId = Shader.FindKernel(kernelName);
				m_shaderEntityId = Shader.GetEntityId();
				m_hasShaderEntityId = true;
			}
			else
			{
				KernelId = -1;
				m_shaderEntityId = default(EntityId);
				m_hasShaderEntityId = false;
			}
			IsEnabled = true;
		}

		public virtual void Dispatch()
		{
			if (!ComputeDisabled && KernelId >= 0 && IsEnabled)
			{
				if (Props.Count == 0)
				{
					CacheAttributes();
				}
				BindAttributes();
				Shader.Dispatch(KernelId, GetGroupsNumX(), GetGroupsNumY(), GetGroupsNumZ());
			}
		}

		public virtual void Dispose()
		{
			if (m_hasShaderEntityId && s_lastBoundOwner.TryGetValue(m_shaderEntityId, out var owner) && owner == this)
			{
				s_lastBoundOwner.Remove(m_shaderEntityId);
			}
		}

		public virtual int GetGroupsNumX()
		{
			return 1;
		}

		public virtual int GetGroupsNumY()
		{
			return 1;
		}

		public virtual int GetGroupsNumZ()
		{
			return 1;
		}

		protected virtual void CacheAttributes()
		{
			Props.Clear();
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (Attribute.IsDefined(propertyInfo, typeof(GpuData)))
				{
					GpuData key = (GpuData)Attribute.GetCustomAttribute(propertyInfo, typeof(GpuData));
					object value = propertyInfo.GetValue(this, null);
					Props.Add(new KeyValuePair<GpuData, object>(key, value));
				}
			}
			BuildFastProps();
		}

		private void BuildFastProps()
		{
			int count = Props.Count;
			m_fastProps = new FastProp[count];
			for (int i = 0; i < count; i++)
			{
				GpuData key = Props[i].Key;
				object value = Props[i].Value;
				FastProp fp = default(FastProp);
				fp.id = key.ID;
				fp.lengthId = key.NameLengthID;
				if (value is IBufferWrapper buf)
				{
					fp.kind = PropKind.Buffer;
					fp.buf = buf;
				}
				else if (value is Texture tex)
				{
					fp.kind = PropKind.Texture;
					fp.tex = tex;
				}
				else if (value is GpuValue<int> vInt)
				{
					fp.kind = PropKind.Int;
					fp.vInt = vInt;
				}
				else if (value is GpuValue<float> vFloat)
				{
					fp.kind = PropKind.Float;
					fp.vFloat = vFloat;
				}
				else if (value is GpuValue<Vector3> vVec3)
				{
					fp.kind = PropKind.Vec3;
					fp.vVec3 = vVec3;
				}
				else if (value is GpuValue<Color> vColor)
				{
					fp.kind = PropKind.Color;
					fp.vColor = vColor;
				}
				else if (value is GpuValue<bool> vBool)
				{
					fp.kind = PropKind.Bool;
					fp.vBool = vBool;
				}
				else if (value is GpuValue<GpuMatrix4x4> vMat)
				{
					fp.kind = PropKind.Matrix;
					fp.vMat = vMat;
				}
				m_fastProps[i] = fp;
			}
		}

		protected void BindAttributes()
		{
			if (ComputeDisabled || KernelId < 0)
			{
				return;
			}
			if (!ClaudeFastKernelBind)
			{
				if (m_hasShaderEntityId)
				{
					s_lastBoundOwner.Remove(m_shaderEntityId);
				}
				for (int i = 0; i < Props.Count; i++)
				{
					GpuData key = Props[i].Key;
					object value = Props[i].Value;
					if (value is IBufferWrapper)
					{
						ComputeBuffer computeBuffer = ((IBufferWrapper)value).ComputeBuffer;
						Shader.SetBuffer(KernelId, key.ID, computeBuffer);
						Shader.SetInt(key.NameLengthID, computeBuffer.count);
					}
					else if (value is Texture)
					{
						Shader.SetTexture(KernelId, key.ID, (Texture)value);
					}
					else if (value is GpuValue<int>)
					{
						Shader.SetInt(key.ID, ((GpuValue<int>)value).Value);
					}
					else if (value is GpuValue<float>)
					{
						Shader.SetFloat(key.ID, ((GpuValue<float>)value).Value);
					}
					else if (value is GpuValue<Vector3>)
					{
						Shader.SetVector(key.ID, ((GpuValue<Vector3>)value).Value);
					}
					else if (value is GpuValue<Color>)
					{
						Shader.SetVector(key.ID, ((GpuValue<Color>)value).Value.ToVector());
					}
					else if (value is GpuValue<bool>)
					{
						Shader.SetBool(key.ID, ((GpuValue<bool>)value).Value);
					}
					else if (value is GpuValue<GpuMatrix4x4>)
					{
						Shader.SetFloats(key.ID, ((GpuValue<GpuMatrix4x4>)value).Value.Values);
					}
				}
				return;
			}
			if (m_fastProps == null || m_fastProps.Length != Props.Count)
			{
				BuildFastProps();
			}
			bool sameOwner = m_hasShaderEntityId && s_lastBoundOwner.TryGetValue(m_shaderEntityId, out var owner) && owner == this;
			for (int j = 0; j < m_fastProps.Length; j++)
			{
				ref FastProp fp = ref m_fastProps[j];
				switch (fp.kind)
				{
				case PropKind.Buffer:
				{
					ComputeBuffer cb = fp.buf.ComputeBuffer;
					int cnt = cb.count;
					if (!sameOwner || fp.lastBuf != cb || fp.lastBufCount != cnt)
					{
						Shader.SetBuffer(KernelId, fp.id, cb);
						Shader.SetInt(fp.lengthId, cnt);
						fp.lastBuf = cb;
						fp.lastBufCount = cnt;
					}
					break;
				}
				case PropKind.Texture:
					if (!sameOwner || fp.lastTex != fp.tex)
					{
						Shader.SetTexture(KernelId, fp.id, fp.tex);
						fp.lastTex = fp.tex;
					}
					break;
				case PropKind.Int:
				{
					int v = fp.vInt.Value;
					if (!sameOwner || fp.lastInt != v)
					{
						Shader.SetInt(fp.id, v);
						fp.lastInt = v;
					}
					break;
				}
				case PropKind.Float:
				{
					float v = fp.vFloat.Value;
					if (!sameOwner || fp.lastFloat != v)
					{
						Shader.SetFloat(fp.id, v);
						fp.lastFloat = v;
					}
					break;
				}
				case PropKind.Vec3:
				{
					Vector3 v = fp.vVec3.Value;
					if (!sameOwner || fp.lastVec3.x != v.x || fp.lastVec3.y != v.y || fp.lastVec3.z != v.z)
					{
						Shader.SetVector(fp.id, v);
						fp.lastVec3 = v;
					}
					break;
				}
				case PropKind.Color:
				{
					Color v = fp.vColor.Value;
					if (!sameOwner || fp.lastColor.r != v.r || fp.lastColor.g != v.g || fp.lastColor.b != v.b || fp.lastColor.a != v.a)
					{
						Shader.SetVector(fp.id, v.ToVector());
						fp.lastColor = v;
					}
					break;
				}
				case PropKind.Bool:
				{
					bool v = fp.vBool.Value;
					if (!sameOwner || fp.lastBool != v)
					{
						Shader.SetBool(fp.id, v);
						fp.lastBool = v;
					}
					break;
				}
				case PropKind.Matrix:
					Shader.SetFloats(fp.id, fp.vMat.Value.Values);
					break;
				}
			}
			if (m_hasShaderEntityId)
			{
				s_lastBoundOwner[m_shaderEntityId] = this;
			}
		}
	}
}
