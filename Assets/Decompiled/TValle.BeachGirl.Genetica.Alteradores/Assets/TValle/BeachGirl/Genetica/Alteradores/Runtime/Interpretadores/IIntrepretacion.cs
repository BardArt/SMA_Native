namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IIntrepretacion
	{
		int GetValor(string field);

		void SetValor(string field, int valor);

		int GetValor(string subInterpretacion, string field);

		void SetValor(string subInterpretacion, string field, int valor);
	}
}
