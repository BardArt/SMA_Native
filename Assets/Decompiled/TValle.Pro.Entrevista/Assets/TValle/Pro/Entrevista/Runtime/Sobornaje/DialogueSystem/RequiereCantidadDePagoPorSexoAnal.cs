using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje.DialogueSystem
{
	public class RequiereCantidadDePagoPorSexoAnal : CustomMonobehaviour
	{
		private MemoriaDeCharacterGeneralTemporal m_memTemp;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_memTemp = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_memTemp == null)
			{
				throw new ArgumentNullException("m_memTemp", "m_memTemp null reference.");
			}
		}

		public void Requiere(RequiereNumberInputEventArgs args)
		{
			args.requerido = !MemoriaDeCharacterBase.LeerDeepBoolean(m_memTemp, null, "AnalBribeAsked", defaultValue: false);
		}
	}
}
