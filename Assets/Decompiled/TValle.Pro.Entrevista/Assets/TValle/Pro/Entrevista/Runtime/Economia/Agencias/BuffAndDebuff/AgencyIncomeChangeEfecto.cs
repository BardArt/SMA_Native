using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public abstract class AgencyIncomeChangeEfecto<T> : Efecto<T, AgencyIncomeChangeArg> where T : AgencyIncomeChangeEfecto<T>
	{
		protected abstract float amount { get; }

		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			ModificadorDeIngresosDeAgenciasDeCharacter modificadorDeIngresosDeAgenciasDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<ModificadorDeIngresosDeAgenciasDeCharacter>();
			if (modificadorDeIngresosDeAgenciasDeCharacter == null || !(argument is AgencyIncomeChangeArg agencyIncomeChangeArg))
			{
				return;
			}
			ModificadorDeFloat modificadorNotNullDeAgencia = modificadorDeIngresosDeAgenciasDeCharacter.GetModificadorNotNullDeAgencia(agencyIncomeChangeArg.agenciaID, id);
			if (modificadorNotNullDeAgencia != null)
			{
				float value = 1f + amount / 100f;
				value = Mathf.Clamp(value, 0f, float.MaxValue);
				modificadorNotNullDeAgencia.valor.valor = 1f;
				for (int i = 0; i < stacks; i++)
				{
					modificadorNotNullDeAgencia.valor.valor *= value;
				}
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			throw new NotImplementedException();
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			ModificadorDeIngresosDeAgenciasDeCharacter modificadorDeIngresosDeAgenciasDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<ModificadorDeIngresosDeAgenciasDeCharacter>();
			if (!(modificadorDeIngresosDeAgenciasDeCharacter == null) && argument is AgencyIncomeChangeArg agencyIncomeChangeArg)
			{
				ModificadorDeFloat modificadorNotNullDeAgencia = modificadorDeIngresosDeAgenciasDeCharacter.GetModificadorNotNullDeAgencia(agencyIncomeChangeArg.agenciaID, id);
				if (modificadorNotNullDeAgencia != null)
				{
					modificadorNotNullDeAgencia.valor.valor = 1f;
				}
			}
		}
	}
}
