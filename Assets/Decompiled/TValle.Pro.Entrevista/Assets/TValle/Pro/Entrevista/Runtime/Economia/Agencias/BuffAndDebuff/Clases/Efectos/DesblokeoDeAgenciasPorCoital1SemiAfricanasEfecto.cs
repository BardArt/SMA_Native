using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos
{
	public sealed class DesblokeoDeAgenciasPorCoital1SemiAfricanasEfecto : DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital1SemiAfricanasEfecto>
	{
		protected override bool HanSidoDesblokeadas(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<MemoriaDeIntereaccionesDeCharacter>();
			MaleCharInterpretacionesMemory maleCharInterpretacionesMemory = (affected as MonoBehaviour)?.GetComponentEnRoot<MaleCharInterpretacionesMemory>();
			if (memoriaDeIntereaccionesDeCharacter == null || maleCharInterpretacionesMemory == null)
			{
				return false;
			}
			if (DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital1SemiAfricanasEfecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimularHelper.puedenPenetrar) >= 1)
			{
				return DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital1SemiAfricanasEfecto>.HanSidoEntrevistadaCantidad(maleCharInterpretacionesMemory, 0, 1, 2, "interpretacionDeRaza", "african") >= 1;
			}
			return false;
		}
	}
}
