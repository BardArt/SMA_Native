using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class ActividadConMaleCharacter : TValleActividadSavedWithinTheScene
	{
		[ReadOnlyUI]
		[SerializeField]
		private MaleChar m_maleCharacter;

		public sealed override Character mainPlayerCharacter => m_maleCharacter;

		public sealed override Character mainNonPlayerCharacter => null;

		protected override IEnumerator OnStart()
		{
			if (CurrentMainCharacter<CurrentMainChar, MainChar>.current.character == null)
			{
				yield return InstantiateMaleCharacter(delegate(MaleChar c)
				{
					m_maleCharacter = c;
				});
			}
			else
			{
				m_maleCharacter = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character as MaleChar;
				Transform positionAndRotation = Singleton<GoToScenaManager>.instance.Obtener("MainOriginal_GoTo").transform;
				Transform transform = Singleton<GoToScenaManager>.instance.Obtener("Original_GoTo").transform;
				if (ExtendedMonoBehaviour.AlmostEqual(m_maleCharacter.rootBoneTransform.position, transform.position, 0.1f))
				{
					m_maleCharacter.SetPositionAndRotation(positionAndRotation);
				}
			}
			if (m_maleCharacter == null)
			{
				throw new ArgumentNullException("m_maleCharacter", "m_maleCharacter null reference.");
			}
			OnMainPlayerChanged(m_maleCharacter, null);
		}

		protected abstract IEnumerator InstantiateMaleCharacter(Action<MaleChar> result);

		protected override IEnumerator OnEnd()
		{
			LoaderDeNpcMasculinos.SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, m_maleCharacter);
			yield break;
		}
	}
}
