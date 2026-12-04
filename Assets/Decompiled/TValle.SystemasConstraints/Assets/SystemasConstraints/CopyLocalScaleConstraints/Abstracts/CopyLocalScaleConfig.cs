using System;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts
{
	[Serializable]
	public class CopyLocalScaleConfig
	{
		[Header("Q axis copiar")]
		public bool3 uses = new bool3(x: true, y: true, z: true);

		public bool copyX
		{
			get
			{
				return uses.x;
			}
			set
			{
				uses.x = value;
			}
		}

		public bool copyY
		{
			get
			{
				return uses.y;
			}
			set
			{
				uses.y = value;
			}
		}

		public bool copyZ
		{
			get
			{
				return uses.z;
			}
			set
			{
				uses.z = value;
			}
		}
	}
}
