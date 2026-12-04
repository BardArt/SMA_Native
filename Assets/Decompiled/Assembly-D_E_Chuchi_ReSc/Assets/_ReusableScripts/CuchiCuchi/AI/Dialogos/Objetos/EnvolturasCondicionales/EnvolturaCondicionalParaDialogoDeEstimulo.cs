using Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.EnvolturasCondicionales
{
	[CreateAssetMenu(fileName = "EnvolturaCondicionalParaDialogoDeEstimulo", menuName = "Objetos/Dialogos/AI/EnvolturaCondicionalParaDialogoDeEstimulo")]
	public class EnvolturaCondicionalParaDialogoDeEstimulo : EnvolturaCondicionalDeGruposDeDialogosDeRasgosDePersonalidad, IDialogosDePersonalidadesPuntajeCalculador
	{
		public CondicionesDeEvolturaCondicional condiciones = new CondicionesDeEvolturaCondicional();

		float IDialogosDePersonalidadesPuntajeCalculador.Calcular(object arg)
		{
			return condiciones.Puntaje(arg as ICalculoDeEstimulo);
		}
	}
}
