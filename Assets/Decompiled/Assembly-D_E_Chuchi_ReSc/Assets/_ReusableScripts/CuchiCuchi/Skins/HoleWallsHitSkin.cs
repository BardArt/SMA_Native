using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class HoleWallsHitSkin : MultipleProxyHitSkin<CapsuleCollider>, IHoleHitSkin
	{
		private IHole m_hole;

		public sealed override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeFixedUpdates1;

		public IHole hole => m_hole;

		public void Init<TBodyPartCollider>(IHole hole, Skin VisualSkin, FemalePenetracionTipo tipo) where TBodyPartCollider : BodyPartCollider
		{
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			m_hole = hole;
			BodyPartEnum bodyPartEnum = tipo switch
			{
				FemalePenetracionTipo.anus => BodyPartEnum.anoHole, 
				FemalePenetracionTipo.vag => BodyPartEnum.vagHole, 
				FemalePenetracionTipo.facial => BodyPartEnum.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			TBodyPartCollider[] componentsInChildren = ((Component)hole).GetComponentsInChildren<TBodyPartCollider>();
			if (componentsInChildren.Length == 0)
			{
				throw new NotSupportedException();
			}
			List<CapsuleCollider> list = (from c in componentsInChildren.SelectMany((TBodyPartCollider wall) => wall.collidersV2)
				where c is CapsuleCollider
				select c).Cast<CapsuleCollider>().ToList();
			if (list.Count == 0)
			{
				throw new NotSupportedException();
			}
			Init(list, Side.none, bodyPartEnum, m_hole.entrada, VisualSkin, MapaSingleton<ConfiguracionGlobal>.instance.layers.penes.ToLayerMask(), QueryTriggerInteraction.Ignore);
		}

		public sealed override void OnUpdateEvent2()
		{
			m_doUpdate = m_hole.isPenetrated;
		}

		protected sealed override bool DetectedColliderIsValid(Collider other)
		{
			if (m_hole.isPenetrated)
			{
				return m_hole.IsPenetratedBy(other);
			}
			return false;
		}

		protected sealed override ColliderCheckerBase ObtenerCheckDeCollider(CapsuleCollider col)
		{
			return new SingleCapsuleProxyHitSkin.CapsuleCheck(col, 0.003f);
		}
	}
}
