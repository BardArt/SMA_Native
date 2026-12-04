using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos
{
	public sealed class DesblokeoDeAgenciasPorTall1Efecto : DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorTall1Efecto>
	{
		protected override bool HanSidoDesblokeadas(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			MaleCharInterpretacionesMemory maleCharInterpretacionesMemory = (affected as MonoBehaviour)?.GetComponentEnRoot<MaleCharInterpretacionesMemory>();
			if (maleCharInterpretacionesMemory == null)
			{
				return false;
			}
			return DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorTall1Efecto>.HanSidoEntrevistadaCantidad(maleCharInterpretacionesMemory, 1, 2, "interpretacionDeBodySuperficial", "altura") >= 1;
		}
	}
}
