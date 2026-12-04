using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	public abstract class AgenciaBase : CustomMonobehaviour
	{
		public interface IRequerimiento
		{
			string DescripcionLocalizada(string localizacion);

			bool Cumplido(ref IIntrepretacion postulantePersonalidad, ref IIntrepretacion postulanteApariencia);
		}

		public abstract string id { get; }

		public abstract IReadOnlyDictionary<string, string> nombreLocalizado { get; }

		public abstract IReadOnlyDictionary<string, string> descripcionLocalizada { get; }

		public abstract IReadOnlyList<IRequerimiento> requerimientos { get; }

		public abstract IReadOnlyList<IRequerimiento> bonuses { get; }
	}
}
