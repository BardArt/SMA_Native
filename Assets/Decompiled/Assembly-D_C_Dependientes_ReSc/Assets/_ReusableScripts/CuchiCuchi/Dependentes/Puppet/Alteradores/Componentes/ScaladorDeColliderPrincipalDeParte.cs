using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores.Componentes
{
	public sealed class ScaladorDeColliderPrincipalDeParte<TAlteradorPorcentaje> : ScaladorLocalDeBone<TAlteradorPorcentaje> where TAlteradorPorcentaje : AlteradorPorcentaje
	{
		public class BoxMods
		{
			public ModificadorDeFloat sizeX;

			public ModificadorDeFloat sizeY;

			public ModificadorDeFloat sizeZ;
		}

		public class SphereMods
		{
			public ModificadorDeFloat radius;
		}

		public class CapsuleMods
		{
			public ModificadorDeFloat radius;

			public ModificadorDeFloat height;
		}

		[Obsolete]
		private class ColliderInfo
		{
			public Collider m_collider;

			private float m_defaultRadius;

			private float m_defaultAltura;

			private Vector3 m_defaultSize;

			private TipoDeCollider m_tipoDeCollider;

			private ScaladorDeColliderPrincipalDeParte<TAlteradorPorcentaje> m_parent;

			public void Init(ScaladorDeColliderPrincipalDeParte<TAlteradorPorcentaje> parent, Collider collider, Transform bone)
			{
				if (m_parent != null)
				{
					throw new InvalidOperationException();
				}
				if (parent == null)
				{
					throw new ArgumentNullException("parent", "parent null reference.");
				}
				m_parent = parent;
				if (collider == null)
				{
					throw new ArgumentNullException("collider", "collider null reference.");
				}
				m_collider = collider;
				m_tipoDeCollider = ScaladorDeColliderPrincipalDeParte<TAlteradorPorcentaje>.GetTipo(m_collider);
				switch (m_tipoDeCollider)
				{
				case TipoDeCollider.box:
					m_defaultSize = ((BoxCollider)m_collider).size;
					break;
				case TipoDeCollider.sphere:
					m_defaultRadius = ((CapsuleCollider)m_collider).radius;
					break;
				case TipoDeCollider.capsule:
					m_defaultRadius = ((CapsuleCollider)m_collider).radius;
					m_defaultAltura = ((CapsuleCollider)m_collider).height;
					break;
				default:
					throw new ArgumentOutOfRangeException(m_tipoDeCollider.ToString());
				}
			}

			public void Apply()
			{
				switch (m_tipoDeCollider)
				{
				case TipoDeCollider.box:
					ApplyToCollider((BoxCollider)m_collider);
					break;
				case TipoDeCollider.sphere:
					ApplyToCollider((SphereCollider)m_collider);
					break;
				case TipoDeCollider.capsule:
					ApplyToCollider((CapsuleCollider)m_collider);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_tipoDeCollider.ToString());
				}
			}

			private void ApplyToCollider(CapsuleCollider collider)
			{
				float num = Mathf.Lerp(1f, m_parent.DiferenciaModificador(), m_parent.m_musculoMod);
				collider.radius = m_defaultRadius * num;
				if (m_parent.cambiarAlturaDeCollider)
				{
					collider.height = m_defaultAltura * num;
				}
			}

			private void ApplyToCollider(SphereCollider collider)
			{
				float num = Mathf.Lerp(1f, m_parent.DiferenciaModificadorDelAxisMenor(), m_parent.m_musculoMod);
				collider.radius = m_defaultRadius * num;
			}

			private void ApplyToCollider(BoxCollider collider)
			{
				m_parent.DiferenciaModificadorDeAxis(out var xMod, out var yMod, out var zMod);
				xMod = Mathf.Lerp(1f, xMod, m_parent.m_musculoMod);
				yMod = Mathf.Lerp(1f, yMod, m_parent.m_musculoMod);
				zMod = Mathf.Lerp(1f, zMod, m_parent.m_musculoMod);
				collider.size = new Vector3(m_defaultSize.x * xMod, m_defaultSize.y * yMod, m_defaultSize.z * zMod);
			}
		}

		private BoxMods m_BoxMods;

		private SphereMods m_SphereMods;

		private CapsuleMods m_CapsuleMods;

		public bool cambiarAlturaDeCollider;

		private float m_musculoMod;

		private Muscle m_musculo;

		private PuppetPartMainColliderVolumer m_scaler;

		[Obsolete]
		private ColliderInfo m_main;

		private RootBone m_rootBone;

		public ScaladorDeColliderPrincipalDeParte(TAlteradorPorcentaje alterador, Transform transform, Muscle musculo, float musculoMod)
			: base(alterador, transform)
		{
			if (musculo == null)
			{
				throw new ArgumentNullException("musculo", "musculo null reference.");
			}
			m_musculoMod = musculoMod;
			m_musculo = musculo;
		}

		public void ScalarParte()
		{
			if (m_scaler == null)
			{
				return;
			}
			switch (m_scaler.tipo)
			{
			case TipoDeCollider.sphere:
				m_SphereMods.radius.valor.valor = Mathf.Lerp(1f, DiferenciaModificadorDelAxisMenor(), m_musculoMod);
				break;
			case TipoDeCollider.capsule:
			{
				float valor = Mathf.Lerp(1f, DiferenciaModificador(), m_musculoMod);
				m_CapsuleMods.radius.valor.valor = valor;
				if (cambiarAlturaDeCollider)
				{
					m_CapsuleMods.height.valor.valor = valor;
				}
				break;
			}
			case TipoDeCollider.box:
			{
				DiferenciaModificadorDeAxis(out var xMod, out var yMod, out var zMod);
				if (cambiarAlturaDeCollider)
				{
					m_BoxMods.sizeX.valor.valor = Mathf.Lerp(1f, xMod, m_musculoMod);
					m_BoxMods.sizeY.valor.valor = Mathf.Lerp(1f, yMod, m_musculoMod);
					m_BoxMods.sizeZ.valor.valor = Mathf.Lerp(1f, zMod, m_musculoMod);
				}
				else if (m_rootBone != null)
				{
					if (m_rootBone.forwardAxis != RootBone.ForwardAxis.x)
					{
						m_BoxMods.sizeX.valor.valor = Mathf.Lerp(1f, xMod, m_musculoMod);
					}
					if (m_rootBone.forwardAxis != RootBone.ForwardAxis.y)
					{
						m_BoxMods.sizeY.valor.valor = Mathf.Lerp(1f, yMod, m_musculoMod);
					}
					if (m_rootBone.forwardAxis != RootBone.ForwardAxis.z)
					{
						m_BoxMods.sizeZ.valor.valor = Mathf.Lerp(1f, zMod, m_musculoMod);
					}
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(m_scaler.tipo.ToString());
			}
		}

		protected sealed override void OnStart()
		{
			base.OnStart();
			if (m_musculo.colliders[0].transform != m_musculo.rigidbody.transform)
			{
				throw new InvalidOperationException();
			}
			m_scaler = m_musculo.rigidbody.GetComponent<PuppetPartMainColliderVolumer>();
			if (m_scaler == null)
			{
				throw new ArgumentNullException("m_scaler", "m_scaler null reference.");
			}
			if (!m_scaler.isStared)
			{
				throw new NotSupportedException("este start debe ser despues de PuppetPartMainColliderScaler start");
			}
			switch (m_scaler.tipo)
			{
			case TipoDeCollider.sphere:
				m_SphereMods = new SphereMods();
				m_SphereMods.radius = m_scaler.sphereModificable.radius.modificable.ObtenerModificadorNotNull(alterador.nombre);
				break;
			case TipoDeCollider.capsule:
				m_CapsuleMods = new CapsuleMods();
				m_CapsuleMods.radius = m_scaler.capsuleModificable.radius.modificable.ObtenerModificadorNotNull(alterador.nombre);
				m_CapsuleMods.height = m_scaler.capsuleModificable.height.modificable.ObtenerModificadorNotNull(alterador.nombre);
				break;
			case TipoDeCollider.box:
				m_BoxMods = new BoxMods();
				m_BoxMods.sizeX = m_scaler.boxModificable.sizeX.modificable.ObtenerModificadorNotNull(alterador.nombre);
				m_BoxMods.sizeY = m_scaler.boxModificable.sizeY.modificable.ObtenerModificadorNotNull(alterador.nombre);
				m_BoxMods.sizeZ = m_scaler.boxModificable.sizeZ.modificable.ObtenerModificadorNotNull(alterador.nombre);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_scaler.tipo.ToString());
			}
			m_rootBone = m_musculo?.target?.GetComponentInParent<RootBone>();
			if (m_rootBone == null)
			{
				throw new ArgumentNullException("m_rootBone", "m_rootBone null reference.");
			}
		}

		protected override void Destroyed(bool quitting)
		{
			base.Destroyed(quitting);
			try
			{
				m_BoxMods?.sizeX?.TryRemoverDeOwner();
				m_BoxMods?.sizeY?.TryRemoverDeOwner();
				m_BoxMods?.sizeZ?.TryRemoverDeOwner();
				m_SphereMods?.radius?.TryRemoverDeOwner();
				m_SphereMods?.radius?.TryRemoverDeOwner();
				m_CapsuleMods?.height?.TryRemoverDeOwner();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, alterador?.holder);
			}
		}

		[Obsolete]
		private static TipoDeCollider GetTipo(Collider collider)
		{
			if (collider is BoxCollider)
			{
				return TipoDeCollider.box;
			}
			if (collider is CapsuleCollider)
			{
				return TipoDeCollider.capsule;
			}
			if (collider is SphereCollider)
			{
				return TipoDeCollider.sphere;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
