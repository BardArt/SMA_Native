using System;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Tiempo;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[Serializable]
	public class BuffEvento : EventoUnicoNoVolatil
	{
		private const string stacksSerialName = "stacks";

		public string buffID;

		public string idSegundaria;

		[FormerlySerializedAs("stacks")]
		private int m_stacks;

		public bool displayFirst;

		public int priority;

		public ItemQuality quality;

		[SerializeReference]
		public ArgumentoDeEfecto efectoArgumento;

		[SerializeField]
		protected BuffMap m_buff;

		[SerializeReference]
		private Efecto m_Efecto;

		[NonSerialized]
		private CoolDown m_CoolDown = new CoolDown();

		public int stacks => m_stacks;

		public bool buffMapIsHidden => m_buff.hidden;

		public void SetInitialStacks()
		{
			m_stacks = 1;
		}

		protected override void NoVolatilStared()
		{
			base.NoVolatilStared();
			m_buff = Singleton<BuffManager>.instance.GetMap(buffID);
			if (m_buff == null)
			{
				Debug.Log("No se encontro buff con id: " + buffID);
				return;
			}
			m_Efecto = Singleton<EfectosManager>.instance.GetEfecto(m_buff.efectoId);
			if (m_Efecto == null)
			{
				Debug.LogError("No se encontro efecto con id: " + m_buff.efectoId, base.owner);
			}
			else if (!m_buff.onlyOnce || !m_wasStarted)
			{
				ApplyEfecto();
			}
		}

		protected override void NoVolatilStayed()
		{
			base.NoVolatilStayed();
			CheckInstances();
			if (m_buff.ticks.tickTimeMin < 0f || m_buff.onlyOnce)
			{
				return;
			}
			if (m_buff.ticks.tickTimeMin > 0f)
			{
				if (!m_CoolDown.isOn)
				{
					StayEfecto();
					m_CoolDown.ApplyNext(UnityEngine.Random.Range(m_buff.ticks.tickTimeMin, m_buff.ticks.tickTimeMax));
				}
			}
			else
			{
				StayEfecto();
			}
		}

		protected override void NoVolatilEnded()
		{
			base.NoVolatilEnded();
			CheckInstances();
			if (!m_buff.efectoPermanente)
			{
				RemoverEfecto();
			}
		}

		private void CheckInstances()
		{
			if (m_buff == null)
			{
				m_buff = Singleton<BuffManager>.instance.GetMap(buffID);
				if (m_buff == null)
				{
					Debug.Log("No se encontro buff con id: " + buffID);
					return;
				}
			}
			if (m_Efecto == null)
			{
				m_Efecto = Singleton<EfectosManager>.instance.GetEfecto(m_buff.efectoId);
				if (m_Efecto == null)
				{
					Debug.LogError("No se encontro efecto con id: " + m_buff.efectoId, base.owner);
				}
			}
		}

		public void ForceApplyEfecto()
		{
			CheckInstances();
			ApplyEfecto();
		}

		public void ForceRemoverEfecto()
		{
			CheckInstances();
			RemoverEfecto();
		}

		private void ApplyEfecto()
		{
			if (m_buff.onlyOnce && m_stacks != 1)
			{
				Debug.LogError("Aun no es compatible con efecto solo una vez y numero de stacks diferente a 1", base.owner);
			}
			int maxCountDeTipo = MapaSingleton<MapaDeTiposDeBuffStackableMaxCount>.instance.GetMaxCountDeTipo(m_buff.tipoDeStackID);
			if (maxCountDeTipo > 0)
			{
				m_stacks = Mathf.Clamp(m_stacks, 1, maxCountDeTipo);
			}
			m_Efecto.Apply(base.owner, efectoArgumento, m_stacks, this, null);
		}

		private void StayEfecto()
		{
			if (m_buff.onlyOnce && m_stacks != 1)
			{
				Debug.LogError("Aun no es compatible con efecto solo una vez y numero de stacks diferente a 1", base.owner);
			}
			int maxCountDeTipo = MapaSingleton<MapaDeTiposDeBuffStackableMaxCount>.instance.GetMaxCountDeTipo(m_buff.tipoDeStackID);
			if (maxCountDeTipo > 0)
			{
				m_stacks = Mathf.Clamp(m_stacks, 1, maxCountDeTipo);
			}
			m_Efecto.Stay(base.owner, efectoArgumento, m_stacks, this, null);
		}

		private void RemoverEfecto()
		{
			if (m_buff.efectoPermanente && m_stacks != 1)
			{
				Debug.LogError("Aun no es compatible con efecto permanente y numero de stacks diferente a 1", base.owner);
			}
			m_Efecto.Remove(base.owner, efectoArgumento, m_stacks, this, null);
		}

		protected override void GuardarEventoAMemoria(IJsonMemoryNode eventoMem)
		{
			base.GuardarEventoAMemoria(eventoMem);
			eventoMem.AddData("buffID", buffID);
			eventoMem.AddData("idSegundaria", idSegundaria);
			eventoMem.AddData("stacks", m_stacks);
			eventoMem.AddData("displayFirst", displayFirst);
			eventoMem.AddData("priority", priority);
			eventoMem.AddData("quality", (int)quality);
			eventoMem.AddDataObject("efectoArgumento", efectoArgumento);
		}

		protected override void CargarEventoDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			base.CargarEventoDesdeMemoria(eventoMem, eventoID);
			buffID = eventoMem.FindData("buffID");
			idSegundaria = eventoMem.FindData("idSegundaria");
			m_stacks = eventoMem.FindDataInt("stacks", 1);
			priority = eventoMem.FindDataInt("priority", 0);
			displayFirst = eventoMem.FindDataBool("displayFirst", defaultValue: false);
			quality = (ItemQuality)eventoMem.FindDataInt("quality", 0);
			BuffMap map = Singleton<BuffManager>.instance.GetMap(buffID);
			if (map == null)
			{
				Debug.Log("No se encontro buff con id: " + buffID);
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (efecto == null)
			{
				Debug.LogError("No se pudo cargar efecto de id " + map.efectoId, base.owner);
			}
			string argumentoID = efecto.argumentoID;
			Type argumentoType = Singleton<ArgumentosDeEfectosManager>.instance.GetArgumentoType(argumentoID);
			if (argumentoType == null)
			{
				Debug.LogError("No se pudo cargar argumento Type de id " + argumentoID, base.owner);
			}
			if (!eventoMem.TryFindDataObject("efectoArgumento", argumentoType, out var value, null) || value == null)
			{
				Debug.LogError("no se pudo deserializar argumento de tipo: " + argumentoType.Name);
			}
			efectoArgumento = (ArgumentoDeEfecto)value;
		}

		public void ResolveStackingUp(BuffEvento other)
		{
			if (other == this)
			{
				throw new InvalidOperationException();
			}
			OnStackingUp(other);
		}

		public void ResolveStackingDown(BuffEvento other)
		{
			if (other == this)
			{
				throw new InvalidOperationException();
			}
			OnStackingDown(other);
		}

		protected virtual void OnStackingUp(BuffEvento other)
		{
			DefaultStackingUp();
		}

		protected void DefaultStackingUp()
		{
			m_stacks++;
		}

		protected virtual void OnStackingDown(BuffEvento other)
		{
			DefaultStackingDown();
		}

		protected void DefaultStackingDown()
		{
			m_stacks--;
		}

		public void UpdateQuality(float min, float med, float max, float value, float outPower, bool notInverted, out float weight)
		{
			weight = MathfExtension.InverseLerpConMedio(min, med, max, value);
			quality = (ItemQuality)Mathf.RoundToInt(MathfExtension.LerpConMedio(notInverted ? 1 : 13, 7f, (!notInverted) ? 1 : 13, weight.InInOutOutPow(outPower, outPower, 0.5f)));
		}
	}
}
