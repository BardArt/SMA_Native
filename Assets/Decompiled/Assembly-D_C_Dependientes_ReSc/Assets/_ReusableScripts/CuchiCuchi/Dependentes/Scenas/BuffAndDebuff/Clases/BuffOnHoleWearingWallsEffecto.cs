using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnHoleWearingWallsEffecto : ByInteraccionEnScenaEffecto<BuffOnHoleWearingWallsEffecto, BuffOnHoleWearingWallsArg>
	{
		protected override void OnApply(object affected, BuffOnHoleWearingWallsArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			OrganHoleController organHoleController = argument.buffOn.toPart switch
			{
				SensitiveFemaleHoleWalls.throatWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<BocaSexController>(), 
				SensitiveFemaleHoleWalls.vagWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<VagController>(), 
				SensitiveFemaleHoleWalls.anusWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<AnusController>(), 
				_ => throw new ArgumentOutOfRangeException(argument.buffOn.toPart.ToString()), 
			};
			if (!(organHoleController == null))
			{
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				if (argument.buffOn.operation != AddOperation.add)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				ModificadorDeFloat modificadorDeFloat = organHoleController.anchura.sumable.ObtenerModificadorNotNull(buffEvento.id);
				modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -1f, 1f, 1f);
				UpdateQualityAndVisibility(buffEvento, -1f, 0f, 1f, modificadorDeFloat.valor.valor, 3f, notInverted: true);
				argument.actualValue = modificadorDeFloat.valor.valor;
			}
		}

		protected override void OnStay(object affected, BuffOnHoleWearingWallsArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnHoleWearingWallsArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				Debug.LogError("no se puedo remover buff, buff no es valido ", caster as MonoBehaviour);
				return;
			}
			OrganHoleController organHoleController = argument.buffOn.toPart switch
			{
				SensitiveFemaleHoleWalls.throatWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<BocaSexController>(), 
				SensitiveFemaleHoleWalls.vagWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<VagController>(), 
				SensitiveFemaleHoleWalls.anusWalls => (affected as MonoBehaviour)?.GetComponentEnRoot<AnusController>(), 
				_ => throw new ArgumentOutOfRangeException(argument.buffOn.toPart.ToString()), 
			};
			if (!(organHoleController == null))
			{
				if (argument.buffOn.modifier != SimpleModifier.value)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
				}
				if (argument.buffOn.operation != AddOperation.add)
				{
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				if (!organHoleController.anchura.sumable.TryRemoverModificador(evento.id))
				{
					Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
				}
			}
		}
	}
}
