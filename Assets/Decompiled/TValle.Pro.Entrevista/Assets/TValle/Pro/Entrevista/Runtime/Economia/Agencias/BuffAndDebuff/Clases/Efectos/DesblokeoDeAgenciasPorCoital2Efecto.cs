using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos
{
	public sealed class DesblokeoDeAgenciasPorCoital2Efecto : DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital2Efecto>
	{
		protected override bool HanSidoDesblokeadas(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<MemoriaDeIntereaccionesDeCharacter>();
			if (memoriaDeIntereaccionesDeCharacter == null)
			{
				return false;
			}
			return DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital2Efecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimularHelper.puedenPenetrar) + DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorCoital2Efecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimularHelper.puedenPenetrar) >= 2;
		}
	}
}
