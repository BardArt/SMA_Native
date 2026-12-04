using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Clases;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts
{
	public abstract class AlteracionesDeGrupoQueCompartenValores : HolderDeAlteradores<AlteradorDeGrupoQueCompartenValores>
	{
		protected Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
		}
	}
}
