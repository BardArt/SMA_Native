using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Physics.ConCollisionable.Abstracts
{
	public abstract class SonidosConstantesOnStay<TSonidoConstanteConFlag> : ReproductorDeSonidosConstantes<TSonidoConstanteConFlag> where TSonidoConstanteConFlag : class, ISonidoConstanteConFlag
	{
		private IColisionableContraRigidbodies m_collisonable;

		public override int updateEvent1Index => 15;

		public event RegistrandoDeColisionDeSonidoHandler registrandoColision;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_collisonable = GetComponentInParent<IColisionableContraRigidbodies>();
			if (m_collisonable == null)
			{
				throw new ArgumentNullException("m_historial", "m_historial null reference.");
			}
			m_collisonable.collisionStayBase += M_collisonable_collisionStayBase;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_collisonable != null)
			{
				m_collisonable.collisionStayBase -= M_collisonable_collisionStayBase;
			}
		}

		private void M_collisonable_collisionStayBase(ColisionBasicaV2 obj)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			Component component = ((!(obj.rigidbodyChocandonos != null)) ? ((Component)obj.colliderChocandonos) : ((Component)obj.rigidbodyChocandonos));
			SonidoMods mods = SonidoMods.@default;
			AbortarArg abortarArg = default(AbortarArg);
			SonidoProductor other = component?.GetComponent<SonidoProductor>();
			if (!(other == null))
			{
				this.registrandoColision?.Invoke(obj, ref other, ref mods, ref abortarArg, this);
				if (!abortarArg.abortado)
				{
					RegistrarPedido(other, obj.point.ObtenerVectorGlobal(), obj.velocidadMagEmuladaRelativa, mods, null);
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			AfterRegistro();
		}
	}
}
