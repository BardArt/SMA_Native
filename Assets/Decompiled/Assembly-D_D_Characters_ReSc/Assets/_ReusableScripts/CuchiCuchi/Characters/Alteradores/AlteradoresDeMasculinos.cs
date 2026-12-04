using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores
{
	public class AlteradoresDeMasculinos : AlteradoresAdmin
	{
		private Character m_Character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponentInParent<Character>();
			m_Character.onLoadApareienciaFisica += Charr_onLoadApareienciaFisica;
		}

		protected override bool PuedeAñadirAlterador(Alterador alterador)
		{
			return true;
		}

		private void Charr_onLoadApareienciaFisica(ICharacter obj)
		{
			Instanciar();
		}
	}
}
