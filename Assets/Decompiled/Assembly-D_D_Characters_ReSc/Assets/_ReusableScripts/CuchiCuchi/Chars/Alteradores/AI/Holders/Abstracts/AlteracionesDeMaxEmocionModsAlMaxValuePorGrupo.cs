using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts
{
	public abstract class AlteracionesDeMaxEmocionModsAlMaxValuePorGrupo : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		public const string nombrePrefijo = "Personalidad_MaxEmocion_ModAlMaxValue_";

		protected Personalidad m_Personalidad;

		public abstract ReaccionHumana reaccionModAlMaxValue { get; }

		public abstract ReaccionHumana reaccionMaxEmocionTarget { get; }

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}
	}
}
