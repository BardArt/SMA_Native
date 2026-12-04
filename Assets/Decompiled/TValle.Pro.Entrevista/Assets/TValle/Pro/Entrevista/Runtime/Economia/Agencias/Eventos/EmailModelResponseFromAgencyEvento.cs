using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.BuffAndDebuff;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[Serializable]
	public sealed class EmailModelResponseFromAgencyEvento : EmailFromAgenciesRecivedEvento
	{
		public bool acepted;

		public string incomeEfectoID;

		public string incomeEfectoArgID;

		[SerializeReference]
		public ArgumentoDeEfecto incomeEfectoArg;

		public string incomeChangeWithAgencyBuffID;

		public List<string> bonusDesblokeados = new List<string>();

		public AgencyEarningsArg agencyEarningsArg => incomeEfectoArg as AgencyEarningsArg;

		protected override void NoVolatilStared()
		{
			base.NoVolatilStared();
			if (!m_wasStarted)
			{
				Agencia caster = Singleton<OtrasAgencias>.instance.ObtenerAgencia(agencyID);
				if (!string.IsNullOrWhiteSpace(incomeEfectoID) && !string.IsNullOrWhiteSpace(incomeEfectoArgID) && incomeEfectoArg != null)
				{
					Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(incomeEfectoID);
					if (efecto == null)
					{
						Debug.LogError("No se encontro efecto con id: " + incomeEfectoID, base.owner);
					}
					else
					{
						efecto.Apply(base.owner, incomeEfectoArg, 1, this, caster);
					}
				}
				if (!string.IsNullOrWhiteSpace(incomeChangeWithAgencyBuffID))
				{
					BuffMap map = Singleton<BuffManager>.instance.GetMap(incomeChangeWithAgencyBuffID);
					if (map == null)
					{
						Debug.LogError("No se encontro buff con id: " + incomeChangeWithAgencyBuffID, base.owner);
					}
					else
					{
						BuffDeCharacter obj = base.owner?.GetComponentEnRoot<BuffDeCharacter>();
						if (obj == null)
						{
							Debug.LogError("No se encontro buff de character", base.owner);
						}
						BuffEvento eventoBuff = map.GetEventoBuff(StartDateTime, agencyID, new AgencyIncomeChangeArg
						{
							agenciaID = agencyID
						});
						obj.eventos.AddOrStackUp(eventoBuff, sortAfter: true, UpdateStartTimeAndEndTime: true);
					}
				}
			}
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias/" + agencyID, crear: true);
			for (int i = 0; i < bonusDesblokeados.Count; i++)
			{
				jsonMemoryNode.FindChildNotNull<IJsonMemoryNode>(bonusDesblokeados[i]).AddData("EsUnlocked", data: true);
			}
		}

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("acepted", acepted);
			if (!string.IsNullOrWhiteSpace(incomeEfectoID))
			{
				eventoMem.AddData("incomeEfectoID", incomeEfectoID);
			}
			if (!string.IsNullOrWhiteSpace(incomeEfectoArgID))
			{
				eventoMem.AddData("incomeEfectoArgID", incomeEfectoArgID);
			}
			if (incomeEfectoArg != null)
			{
				eventoMem.AddDataObject("incomeEfectoArg", incomeEfectoArg);
			}
			eventoMem.AddData("incomeChangeWithAgencyBuffID", incomeChangeWithAgencyBuffID);
			eventoMem.AddData("bonusDesblokeados", bonusDesblokeados);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			acepted = eventoMem.FindDataBool("acepted", defaultValue: false);
			incomeEfectoID = eventoMem.FindData("incomeEfectoID");
			incomeEfectoArgID = eventoMem.FindData("incomeEfectoArgID");
			if (!string.IsNullOrWhiteSpace(incomeEfectoArgID))
			{
				Type argumentoType = Singleton<ArgumentosDeEfectosManager>.instance.GetArgumentoType(incomeEfectoArgID);
				if (argumentoType != null && !((ISerializedDataContainer)eventoMem).TryFindDataObject("incomeEfectoArg", argumentoType, out incomeEfectoArg, (ArgumentoDeEfecto)null))
				{
					Debug.LogError("No se pudo cargar arguemnto de efecto de cambio de dinero", base.owner);
				}
			}
			incomeChangeWithAgencyBuffID = eventoMem.FindData("incomeChangeWithAgencyBuffID");
			if (!((ISerializedDataContainer)eventoMem).TryFindDataArrayEmpty<string>("bonusDesblokeados", out bonusDesblokeados))
			{
				Debug.LogError("No se pudo cargar bonus desblokeados desde memoria", base.owner);
			}
		}
	}
}
