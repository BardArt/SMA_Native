namespace Assets.TValle.BeachGirl
{
	public interface IFemaleCharInfo : IFemaleCharInfoPromediable
	{
		string nombre { get; }

		string apellido { get; }

		string cup { get; }

		void ActualizarInfo();
	}
}
