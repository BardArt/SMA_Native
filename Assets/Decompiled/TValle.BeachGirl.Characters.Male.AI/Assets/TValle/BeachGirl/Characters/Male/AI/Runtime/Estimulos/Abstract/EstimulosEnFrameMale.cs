using System;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos.Abstract
{
	public abstract class EstimulosEnFrameMale : CustomMonobehaviour
	{
		[Obsolete("reemplazado por memoria de interacciones", true)]
		private MemoriaDePlaylableCharacterNoVolatil m_MemoriaDeMainCharacterNoVolatil;

		protected Character character;

		protected EmocionesMasculinas emos;

		protected IParteDelCuerpoHumanoPrioridades prioridadesDePartesDelCuerpoHumano;

		[Obsolete("reemplazado por memoria de interacciones", true)]
		public MemoriaDePlaylableCharacterNoVolatil characterMemoria => m_MemoriaDeMainCharacterNoVolatil;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			character = GetComponentInParent<Character>();
			emos = character.GetComponentInChildren<EmocionesMasculinas>();
			if (emos == null)
			{
				throw new ArgumentNullException("emos", "emos null reference.");
			}
			prioridadesDePartesDelCuerpoHumano = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (prioridadesDePartesDelCuerpoHumano == null)
			{
				throw new ArgumentNullException("prioridadesDePartesDelCuerpoHumano", "prioridadesDePartesDelCuerpoHumano null reference.");
			}
			emos.updatingEmociones += UpdateEstimulos;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (emos != null)
			{
				emos.updatingEmociones -= UpdateEstimulos;
			}
		}

		protected abstract void UpdateEstimulos(EmocionesMasculinas emos);
	}
}
