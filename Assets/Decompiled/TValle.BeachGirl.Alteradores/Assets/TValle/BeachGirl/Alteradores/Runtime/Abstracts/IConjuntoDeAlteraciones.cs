using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;

namespace Assets.TValle.BeachGirl.Alteradores.Runtime.Abstracts
{
	public interface IConjuntoDeAlteraciones
	{
		bool isStared { get; }

		IReadOnlyDictionary<string, Alterador> ObtenerTodos();

		Alterador Obtener(string nombre);
	}
}
