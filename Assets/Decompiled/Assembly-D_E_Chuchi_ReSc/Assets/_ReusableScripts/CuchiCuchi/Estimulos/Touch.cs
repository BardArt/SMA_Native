using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public abstract class Touch : EstimuloTactil
	{
		protected sealed override bool allowDownCopy => true;

		public List<Collider> colliders { get; protected set; }

		public List<Rigidbody> rigids { get; protected set; }

		public Vector3 promedioPuntos => base.posicionGlobalDelEstimulo;

		public Vector3 promedioNormales => base.normalGlobalDelEstimulo;

		[Obsolete("", true)]
		public float maxMaxRelativeVelocity { get; protected set; }

		[Obsolete("", true)]
		public float maxTotalRelativeVelocity { get; protected set; }

		[Obsolete("", true)]
		public float maxMaxImpulse { get; protected set; }

		[Obsolete("", true)]
		public float maxTotalImpulse { get; protected set; }

		public float maxMaxEmulatedRelativeStepVelocity
		{
			get
			{
				return base.velocidadRelativaEmuladaMaxima;
			}
			protected set
			{
				base.velocidadRelativaEmuladaMaxima = value;
			}
		}

		public float maxTotalEmulatedRelativeStepVelocity
		{
			get
			{
				return base.velocidadRelativaEmuladaTotal;
			}
			protected set
			{
				base.velocidadRelativaEmuladaTotal = value;
			}
		}
	}
}
