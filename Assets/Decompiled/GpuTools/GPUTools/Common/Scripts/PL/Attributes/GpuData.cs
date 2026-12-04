using System;
using UnityEngine;

namespace GPUTools.Common.Scripts.PL.Attributes
{
	[AttributeUsage(AttributeTargets.Property)]
	public class GpuData : Attribute
	{
		public string Name { get; private set; }

		public int ID { get; private set; }

		public string NameLength { get; private set; }

		public int NameLengthID { get; private set; }

		public GpuData(string name)
		{
			Name = name;
			ID = Shader.PropertyToID(Name);
			NameLength = Name + "Length";
			NameLengthID = Shader.PropertyToID(NameLength);
		}
	}
}
