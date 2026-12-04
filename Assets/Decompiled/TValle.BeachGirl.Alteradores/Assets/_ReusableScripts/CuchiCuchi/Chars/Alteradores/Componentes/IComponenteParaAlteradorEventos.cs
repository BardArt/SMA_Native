namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	public interface IComponenteParaAlteradorEventos
	{
		void OnStart();

		bool Updating();

		bool IsChanged();

		void Apply();

		void Applyed();

		void SaveChanges();

		void Updated();

		void ResetToStart();

		void Destroyed(bool quitting);
	}
}
