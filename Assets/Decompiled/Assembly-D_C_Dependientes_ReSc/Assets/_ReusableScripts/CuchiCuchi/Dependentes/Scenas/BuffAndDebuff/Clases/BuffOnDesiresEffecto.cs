using System;
using Assets.TValle.Tools.Runtime.Characters;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnDesiresEffecto : ByInteraccionEnScenaEffecto<BuffOnDesiresEffecto, BuffOnDesiresArg>
	{
		protected override void OnApply(object affected, BuffOnDesiresArg argument, object buff, object caster)
		{
			if (!(buff is BuffEvento buffEvento))
			{
				return;
			}
			Deseos deseos = (affected as MonoBehaviour)?.GetComponentEnRoot<Deseos>();
			if (deseos == null)
			{
				return;
			}
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat5 = argument.buffOn.desires switch
					{
						Desires.Crotch => deseos.sumablePercentage.entrepierna.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Ass => deseos.sumablePercentage.trasero.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Breast => deseos.sumablePercentage.senos.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Mouth => deseos.sumablePercentage.labios.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString()), 
					};
					modificadorDeFloat5.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -200f, 200f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -200f, 0f, 200f, modificadorDeFloat5.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat5.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat4 = argument.buffOn.desires switch
					{
						Desires.Crotch => deseos.modificablesPercentage.entrepierna.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Ass => deseos.modificablesPercentage.trasero.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Breast => deseos.modificablesPercentage.senos.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Mouth => deseos.modificablesPercentage.labios.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString()), 
					};
					modificadorDeFloat4.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.333f, 3f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.333f, 1f, 3f, modificadorDeFloat4.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat4.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.maxValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
				{
					ModificadorDeFloat modificadorDeFloat3 = argument.buffOn.desires switch
					{
						Desires.Crotch => deseos.valoresMaximosSumablePercentage.entrepierna.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Ass => deseos.valoresMaximosSumablePercentage.trasero.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Breast => deseos.valoresMaximosSumablePercentage.senos.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Mouth => deseos.valoresMaximosSumablePercentage.labios.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString()), 
					};
					modificadorDeFloat3.valor.valor = BuffEffectoDisminutionReturn.Add(argument.buffOn.value, -200f, 200f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, -200f, 0f, 200f, modificadorDeFloat3.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat3.valor.valor;
					break;
				}
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat2 = argument.buffOn.desires switch
					{
						Desires.Crotch => deseos.valoresMaximosModificablePercentage.entrepierna.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Ass => deseos.valoresMaximosModificablePercentage.trasero.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Breast => deseos.valoresMaximosModificablePercentage.senos.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Mouth => deseos.valoresMaximosModificablePercentage.labios.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString()), 
					};
					modificadorDeFloat2.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat2.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat2.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.mult:
				{
					ModificadorDeFloat modificadorDeFloat = argument.buffOn.desires switch
					{
						Desires.Crotch => deseos.modificablesGains.entrepierna.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Ass => deseos.modificablesGains.trasero.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Breast => deseos.modificablesGains.senos.ObtenerModificadorNotNull(buffEvento.id), 
						Desires.Mouth => deseos.modificablesGains.labios.ObtenerModificadorNotNull(buffEvento.id), 
						_ => throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString()), 
					};
					modificadorDeFloat.valor.valor = BuffEffectoDisminutionReturn.Mul(argument.buffOn.value, 0.1f, 10f, 0.25f);
					UpdateQualityAndVisibility(buffEvento, 0.1f, 1f, 10f, modificadorDeFloat.valor.valor, 3f, notInverted: true);
					argument.actualValue = modificadorDeFloat.valor.valor;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				case Operation.add:
					break;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
			case EmotionModifier.minValue:
				break;
			}
		}

		protected override void OnStay(object affected, BuffOnDesiresArg argument, object buff, object caster)
		{
			OnApply(affected, argument, buff, caster);
		}

		protected override void OnRemove(object affected, BuffOnDesiresArg argument, object buff, object caster)
		{
			if (!(buff is Evento evento))
			{
				return;
			}
			Deseos deseos = (affected as MonoBehaviour)?.GetComponentEnRoot<Deseos>();
			if (deseos == null)
			{
				return;
			}
			switch (argument.buffOn.modifier)
			{
			case EmotionModifier.defaultValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					switch (argument.buffOn.desires)
					{
					case Desires.Crotch:
						if (!deseos.sumablePercentage.entrepierna.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Ass:
						if (!deseos.sumablePercentage.trasero.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Breast:
						if (!deseos.sumablePercentage.senos.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Mouth:
						if (!deseos.sumablePercentage.labios.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString());
					}
					break;
				case Operation.mult:
					switch (argument.buffOn.desires)
					{
					case Desires.Crotch:
						if (!deseos.modificablesPercentage.entrepierna.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Ass:
						if (!deseos.modificablesPercentage.trasero.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Breast:
						if (!deseos.modificablesPercentage.senos.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Mouth:
						if (!deseos.modificablesPercentage.labios.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString());
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.maxValue:
				switch (argument.buffOn.operation)
				{
				case Operation.add:
					switch (argument.buffOn.desires)
					{
					case Desires.Crotch:
						if (!deseos.valoresMaximosSumablePercentage.entrepierna.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Ass:
						if (!deseos.valoresMaximosSumablePercentage.trasero.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Breast:
						if (!deseos.valoresMaximosSumablePercentage.senos.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Mouth:
						if (!deseos.valoresMaximosSumablePercentage.labios.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString());
					}
					break;
				case Operation.mult:
					switch (argument.buffOn.desires)
					{
					case Desires.Crotch:
						if (!deseos.valoresMaximosModificablePercentage.entrepierna.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Ass:
						if (!deseos.valoresMaximosModificablePercentage.trasero.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Breast:
						if (!deseos.valoresMaximosModificablePercentage.senos.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Mouth:
						if (!deseos.valoresMaximosModificablePercentage.labios.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString());
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				}
				break;
			case EmotionModifier.gain:
				switch (argument.buffOn.operation)
				{
				case Operation.mult:
					switch (argument.buffOn.desires)
					{
					case Desires.Crotch:
						if (!deseos.modificablesGains.entrepierna.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Ass:
						if (!deseos.modificablesGains.trasero.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Breast:
						if (!deseos.modificablesGains.senos.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					case Desires.Mouth:
						if (!deseos.modificablesGains.labios.TryRemoverModificador(evento.id))
						{
							Debug.LogError("no se puedo remover buff " + evento.id + " no existia en modificables ", caster as MonoBehaviour);
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(argument.buffOn.desires.ToString());
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(argument.buffOn.operation.ToString());
				case Operation.add:
					break;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(argument.buffOn.modifier.ToString());
			case EmotionModifier.minValue:
				break;
			}
		}
	}
}
