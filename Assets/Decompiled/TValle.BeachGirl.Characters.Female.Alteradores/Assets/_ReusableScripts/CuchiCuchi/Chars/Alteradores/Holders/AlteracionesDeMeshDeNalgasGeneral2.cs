using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Nalgas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Ass 2", "US")]
	public sealed class AlteracionesDeMeshDeNalgasGeneral2 : HolderDualDeAlteradores<AlteradorDePosicionLocalEnAxisDeBoneV2, AlteradorDePosicionLocalEnAxisDeBone>
	{
		[Serializable]
		public class Medidas
		{
			public float aperturaMin = -0.00475f;

			public float aperturaMax = 0.0075f;
		}

		public Medidas medidas = new Medidas();

		private ModificadorDeFloat m_aperR;

		private ModificadorDeFloat m_aperL;

		private ICharacterRoot m_root;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_root = ((Component)(object)this).GetComponentInParent<ICharacterRoot>();
			if (m_root == null)
			{
				throw new ArgumentNullException("m_root", "m_root null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_aperR?.TryRemoverDeOwner();
			m_aperL?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorDePosicionLocalEnAxisDeBoneV2> resultado)
		{
			Animator bodyAnimator = m_root.bodyAnimator;
			NalgaAperturaL componentInChildren = bodyAnimator.GetComponentInChildren<NalgaAperturaL>();
			NalgaAperturaR componentInChildren2 = bodyAnimator.GetComponentInChildren<NalgaAperturaR>();
			if ((UnityEngine.Object)(object)componentInChildren?.kinematicBone != null)
			{
				AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV = new AlteradorDePosicionLocalEnAxisDeBoneV2(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_L, this, ((Component)(object)componentInChildren.kinematicBone).transform, Axis.x, 0f - medidas.aperturaMax, 0f - medidas.aperturaMin);
				alteradorDePosicionLocalEnAxisDeBoneV.inverAxisX = false;
				resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV);
			}
			if ((UnityEngine.Object)(object)componentInChildren2?.kinematicBone != null)
			{
				AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV2 = new AlteradorDePosicionLocalEnAxisDeBoneV2(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_R, this, ((Component)(object)componentInChildren2.kinematicBone).transform, Axis.x, medidas.aperturaMax, medidas.aperturaMin);
				alteradorDePosicionLocalEnAxisDeBoneV2.inverAxisX = true;
				resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV2);
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDePosicionLocalEnAxisDeBone> resultado)
		{
			Animator bodyAnimator = m_root.bodyAnimator;
			NalgaAperturaL componentInChildren = bodyAnimator.GetComponentInChildren<NalgaAperturaL>();
			NalgaAperturaR componentInChildren2 = bodyAnimator.GetComponentInChildren<NalgaAperturaR>();
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			if ((UnityEngine.Object)(object)componentInChildren?.kinematicBone == null)
			{
				Transform transform = instance.ObtenerHueso(instance.GlutenAperture_L, bodyAnimator);
				if (transform == null)
				{
					throw new ArgumentNullException("glutenAperture", "glutenAperture null reference.");
				}
				AlteradorDePosicionLocalEnAxisDeBone item = new AlteradorDePosicionLocalEnAxisDeBone(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_L, this, transform, Axis.z, medidas.aperturaMax, medidas.aperturaMin);
				resultado.Add(item);
			}
			if ((UnityEngine.Object)(object)componentInChildren2?.kinematicBone == null)
			{
				Transform transform2 = instance.ObtenerHueso(instance.GlutenAperture_R, bodyAnimator);
				if (transform2 == null)
				{
					throw new ArgumentNullException("glutenAperture", "glutenAperture null reference.");
				}
				AlteradorDePosicionLocalEnAxisDeBone item2 = new AlteradorDePosicionLocalEnAxisDeBone(DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_GlutenAperture_R, this, transform2, Axis.z, medidas.aperturaMax, medidas.aperturaMin);
				resultado.Add(item2);
			}
		}
	}
}
