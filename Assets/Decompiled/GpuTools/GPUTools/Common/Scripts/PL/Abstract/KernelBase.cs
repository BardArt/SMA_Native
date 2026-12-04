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
		protected readonly int KernelId;

		protected readonly List<KeyValuePair<GpuData, object>> Props = new List<KeyValuePair<GpuData, object>>();

		public bool IsEnabled { get; set; }

		protected ComputeShader Shader { get; private set; }

		public KernelBase(string shaderPath, string kernelName)
		{
			Shader = Resources.Load<ComputeShader>(shaderPath);
			KernelId = Shader.FindKernel(kernelName);
			IsEnabled = true;
		}

		public virtual void Dispatch()
		{
			if (IsEnabled)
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
		}

		protected void BindAttributes()
		{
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
		}
	}
}
