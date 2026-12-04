using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime
{
	public sealed class DeteccionDePuntosDeApoyoGenerico : DeteccionDePuntosDeApoyoBase
	{
		public class WraperRagdoll : IRagdoll
		{
			private readonly Transform puppet;

			public WraperRagdoll(Transform Puppet)
			{
				if (Puppet == null)
				{
					throw new ArgumentNullException("Puppet", "Puppet null reference.");
				}
				puppet = Puppet;
			}

			public IReadOnlyList<Collider> GetCollidersDeMuscle(Transform bone)
			{
				return puppet.FindDeepChild(bone.name)?.GetComponentsInChildren<Collider>();
			}
		}

		[SerializeField]
		private Transform m_ragdollRoot;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_ragdollRoot == null)
			{
				throw new ArgumentNullException("m_ragdollRoot", "m_ragdollRoot null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			InstanciarCadenas();
		}

		protected override IRagdoll InstanciarWraper()
		{
			return new WraperRagdoll(m_ragdollRoot);
		}

		private void LateUpdate()
		{
			UpdateCadenas(ignoreCoolDown: false);
		}

		protected override bool ColliderEsHitValido(Collider self, Collider other, out bool esHitContraPropioCuerpo)
		{
			esHitContraPropioCuerpo = false;
			return true;
		}
	}
}
