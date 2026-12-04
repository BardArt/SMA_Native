using System.Collections.Generic;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Estimulos
{
	public class MalePartesDelCuerpoHumanoPrioridades : CustomMonobehaviour, IParteDelCuerpoHumanoPrioridades
	{
		public Sexo para { get; set; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			para = Sexo.masculino;
		}

		public IParteDelCuerpoHumanoPrioridadesContexto ObtenerContexto(PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return ParteDelCuerpoHumanoPrioridadesFixed.instanceMasulina;
		}

		public void UpdatePrioridades()
		{
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMayorPrioridadCoitalFixed(Sexo.masculino);
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMayorPrioridadTactilFixed(Sexo.masculino);
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMayorPrioridadVisualFixed(Sexo.masculino);
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMenorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMenorPrioridadCoitalFixed(Sexo.masculino);
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMenorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMenorPrioridadTactilFixed(Sexo.masculino);
		}

		ParteDelCuerpoHumano IParteDelCuerpoHumanoPrioridades.ObtenerLaDeMenorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			return list.ObtenerLaDeMenorPrioridadVisualFixed(Sexo.masculino);
		}

		float IParteDelCuerpoHumanoPrioridades.PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadCoitalFixed(Sexo.masculino);
		}

		float IParteDelCuerpoHumanoPrioridades.PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadTactilFixed(Sexo.masculino);
		}

		float IParteDelCuerpoHumanoPrioridades.PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteDelCuerpoHumano parte)
		{
			return parte.PrioridadVisualFixed(Sexo.masculino);
		}
	}
}
