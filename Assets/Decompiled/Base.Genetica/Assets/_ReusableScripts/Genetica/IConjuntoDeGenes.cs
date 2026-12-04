namespace Assets._ReusableScripts.Genetica
{
	public interface IConjuntoDeGenes
	{
		string conjuntoName { get; }

		float fitnes { get; set; }

		bool GenePertenece(object identificador);

		void ResetFitnes();
	}
}
