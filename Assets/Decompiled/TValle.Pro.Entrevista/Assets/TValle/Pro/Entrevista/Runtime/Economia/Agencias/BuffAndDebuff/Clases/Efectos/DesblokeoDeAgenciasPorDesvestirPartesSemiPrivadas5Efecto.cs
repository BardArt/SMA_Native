using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Clases.Efectos
{
	public sealed class DesblokeoDeAgenciasPorDesvestirPartesSemiPrivadas5Efecto : DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorDesvestirPartesSemiPrivadas5Efecto>
	{
		protected override bool HanSidoDesblokeadas(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<MemoriaDeIntereaccionesDeCharacter>();
			if (memoriaDeIntereaccionesDeCharacter == null)
			{
				return false;
			}
			return DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorDesvestirPartesSemiPrivadas5Efecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, ParteQuePuedeEstimularHelper.puedenDesvestir) + DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorDesvestirPartesSemiPrivadas5Efecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, ParteQuePuedeEstimularHelper.puedenDesvestir) + DesblokeoDeAgenciasEfecto<DesblokeoDeAgenciasPorDesvestirPartesSemiPrivadas5Efecto>.HanSidoInteractuadaCantidad(memoriaDeIntereaccionesDeCharacter, TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, ParteQuePuedeEstimularHelper.puedenDesvestir) >= 5;
		}
	}
}
