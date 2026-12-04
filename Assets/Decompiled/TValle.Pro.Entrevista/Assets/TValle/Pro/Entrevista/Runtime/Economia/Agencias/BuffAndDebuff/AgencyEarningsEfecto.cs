using System;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff
{
	[Serializable]
	public sealed class AgencyEarningsEfecto : Efecto<AgencyEarningsEfecto, AgencyEarningsArg>
	{
		public override void Apply(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			CharacterWallet characterWallet = (affected as MonoBehaviour)?.GetComponentEnRoot<CharacterWallet>();
			if (characterWallet == null || !(argument is AgencyEarningsArg agencyEarningsArg))
			{
				return;
			}
			Agencia agencia = caster as Agencia;
			float num = 1f;
			ModificadorDeIngresosDeAgenciasDeCharacter modificadorDeIngresosDeAgenciasDeCharacter = (affected as MonoBehaviour)?.GetComponentEnRoot<ModificadorDeIngresosDeAgenciasDeCharacter>();
			if (modificadorDeIngresosDeAgenciasDeCharacter != null && !string.IsNullOrWhiteSpace(agencia?.ID))
			{
				num = modificadorDeIngresosDeAgenciasDeCharacter.GetModifiacableDeAgencia(agencia.ID)?.ModificarValor(1f) ?? 1f;
			}
			for (int i = 0; i < stacks; i++)
			{
				float num2 = agencyEarningsArg.income;
				for (int j = 0; j < agencyEarningsArg.bonuses; j++)
				{
					num2 *= agencyEarningsArg.bonusMod;
				}
				for (int k = 0; k < agencyEarningsArg.antiBonuses; k++)
				{
					num2 *= agencyEarningsArg.antiBonusMod;
				}
				characterWallet.Change("fiat", num2 * num, agencia?.nombre);
			}
		}

		public override void Stay(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			throw new NotImplementedException();
		}

		public override void Remove(object affected, ArgumentoDeEfecto argument, int stacks, object buff, object caster)
		{
			throw new NotImplementedException();
		}
	}
}
