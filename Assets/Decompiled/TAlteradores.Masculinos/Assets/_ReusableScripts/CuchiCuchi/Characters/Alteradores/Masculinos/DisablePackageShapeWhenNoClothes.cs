using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos
{
	public class DisablePackageShapeWhenNoClothes : CustomMonobehaviour
	{
		private IRopaManager m_manager;

		private CoroutineCapsule m_checkRutina;

		[SerializeField]
		private ModificadorDeFloat m_modificadorDePackageShape;

		private ControlladorDeMaleShapes m_ControlladorDeMaleShapes;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_manager = this.GetComponentEnRoot<IRopaManager>();
			if (m_manager == null)
			{
				throw new ArgumentNullException("m_manager", "m_manager null reference.");
			}
			m_ControlladorDeMaleShapes = this.GetComponentEnRoot<ControlladorDeMaleShapes>();
			if (m_ControlladorDeMaleShapes == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMaleShapes", "m_ControlladorDeMaleShapes null reference.");
			}
			if (!m_ControlladorDeMaleShapes.isAwaken)
			{
				m_ControlladorDeMaleShapes.ManualAwake();
			}
			m_checkRutina = new CoroutineCapsule(CheckCoverRutina(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_modificadorDePackageShape = m_ControlladorDeMaleShapes.GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.package).modificable.ObtenerModificadorNotNull(this);
			m_manager.changed += M_manager_changed;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_modificadorDePackageShape != null)
			{
				m_modificadorDePackageShape.valor.valor = 1f;
			}
			if (m_manager != null)
			{
				m_manager.changed -= M_manager_changed;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modificadorDePackageShape?.TryRemoverDeOwner();
		}

		private IEnumerator CheckCoverRutina()
		{
			WaitForSeconds w = new WaitForSeconds(0.5f);
			while (true)
			{
				yield return w;
				CheckCover(updateInmediate: false);
			}
		}

		private void M_manager_changed(RopaCubre last, RopaCubre @new, IRopaManager sender)
		{
			CheckCover(updateInmediate: true);
		}

		public void CheckCover(bool updateInmediate)
		{
			bool flag = ((int)m_manager.cubriendoFlags).HasFlag(2048);
			m_modificadorDePackageShape.valor.valor = (flag ? 1f : 0f);
			if (updateInmediate)
			{
				m_ControlladorDeMaleShapes.DoUpdate();
			}
		}
	}
}
