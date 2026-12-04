using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.TValle.BeachGirl.Estimulos.Runtime
{
	public sealed class PoolDeInteraccionEstimulante<T> : SimplePoolDeClearables<T> where T : InteracionEstimulanteBasica, IClearable, new()
	{
		public override T GetItem()
		{
			T item = base.GetItem();
			((IInteracionEstimulanteReutilizable)item).GenerateNewID();
			return item;
		}

		public T GetItemDefault()
		{
			return base.GetItem();
		}
	}
}
