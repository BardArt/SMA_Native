using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scenas
{
	public class ReportadorAInteraccionesEnScena : CustomMonobehaviour, IReactorRegistrador
	{
		private ICharacterUnico m_own;

		private SceneCharacter m_ownSceneCharacter;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_own = this.GetComponentEnRoot<ICharacterUnico>();
			m_ownSceneCharacter = this.GetComponentEnRoot<SceneCharacter>();
		}

		public void Registrar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame)
		{
			if (!Singleton<InteraccionesEnScena>.IsInScene)
			{
				return;
			}
			InteraccionesEnScena instance = Singleton<InteraccionesEnScena>.instance;
			if (!instance.isRecording)
			{
				return;
			}
			for (int i = 0; i < resultadosEnFrame.Count; i++)
			{
				if (resultadosEnFrame[i] is ICalculoDeEstimuloCompleto calculo)
				{
					ICharacterUnico character = calculo.GetCharacter();
					if (character == null)
					{
						Debug.LogError("No se pudo indentificar el owner del objeto");
					}
					else if (!(character as Object == null))
					{
						SceneCharacter component = character.GetComponent<SceneCharacter>();
						instance.Registrar(character, component, m_own, m_ownSceneCharacter, calculo);
					}
				}
			}
		}
	}
}
