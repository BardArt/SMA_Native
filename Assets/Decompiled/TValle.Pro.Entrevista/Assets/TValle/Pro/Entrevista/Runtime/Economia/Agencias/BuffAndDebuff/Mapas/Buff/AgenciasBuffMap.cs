using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff.Mapas.Buff
{
	[CreateAssetMenu(fileName = "AgenciasBuffMap", menuName = "Objetos/Buff/AgenciasBuffMap")]
	public class AgenciasBuffMap : BuffMap
	{
		[StringSelectorV2(typeof(ProveedorDeAgenciasIdsAttribute))]
		public List<string> agenciasID = new List<string>();

		public BuffEvento GetEventoBuffParaAgencias<T>(DateTime start, string idSegundaria, AgenciasArg<T> argumento) where T : AgenciasArg<T>
		{
			argumento.agenciasID = agenciasID;
			return GetEventoBuff(start, idSegundaria, argumento);
		}
	}
}
