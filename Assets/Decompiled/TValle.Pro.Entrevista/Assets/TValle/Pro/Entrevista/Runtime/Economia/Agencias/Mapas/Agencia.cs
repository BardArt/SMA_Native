using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas
{
	[CreateAssetMenu(fileName = "Agencia", menuName = "Objetos/SMA/Agencia")]
	public class Agencia : AplicableScriptable
	{
		[Serializable]
		public class Mensajes
		{
			public MensajesDeRequerimientoSingle unLocked;

			[Space]
			public MensajesDeRequerimiento inicio;

			[Space]
			public MensajesDeRequerimientoSingle cuerpoModeloNoAsistioEntrevista;

			public MensajesDeRequerimientoSingle cuerpoSinRequerimientos;

			[Space]
			public MensajesDeRequerimiento final;
		}

		[Serializable]
		public class Requerimiento : RequerimientoBase
		{
			public MensajesDeRequerimiento mensajesDeRequerimiento = new MensajesDeRequerimiento();
		}

		[Serializable]
		public class AntiRequerimiento : RequerimientoBase
		{
			public MensajesDeRequerimientoSingle mensajesDeRequerimiento = new MensajesDeRequerimientoSingle();
		}

		[Serializable]
		public class Bonus : RequerimientoBase
		{
			public MensajesDeRequerimientoSingle postMensajesAlDesblokear = new MensajesDeRequerimientoSingle();

			public MensajesDeRequerimientoSingle postMensajesDeBonus = new MensajesDeRequerimientoSingle();
		}

		[Serializable]
		public class IncomeConfig
		{
			[SerializeField]
			[ReadOnlyUI]
			private float m_incomeDebug;

			[Range(0f, 100f)]
			public float incomePercentage = 0.1f;

			[Range(0f, 1f)]
			public int rewardTier = 1;

			[Range(1f, 10f)]
			public float bonusMod = 1.25f;

			[Range(0.01f, 1f)]
			public float antiBonusMod = 0.75f;

			public float defaultIncome => 10000f * (Mathf.Clamp(incomePercentage, 0f, 100f) / 100f);

			public void UpdateIncomeDebug()
			{
				m_incomeDebug = defaultIncome;
			}
		}

		[Serializable]
		public class AI
		{
			[Serializable]
			public class Par
			{
				public TipoDePersonaje tipoDePersonaje;

				public bool TipoDePersonajeEsPlural;

				public TipoDeEstimulo tipoDeEstimulo;

				public DireccionDeEstimulo direccion;

				public string tag;

				[NonSerialized]
				[Obsolete("reemplazada por lista", true)]
				public ParteDelCuerpoHumano estimulada;

				public ParteQuePuedeEstimular estimulante;

				public Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta;

				public List<ParteDelCuerpoHumano> estimuladas = new List<ParteDelCuerpoHumano>();
			}

			public List<Par> equivalentes = new List<Par>();

			public bool isValid
			{
				get
				{
					for (int i = 0; i < equivalentes.Count; i++)
					{
						Par par = equivalentes[i];
						if (!OtrasAgencias.AiEsValido(par.tipoDeEstimulo, par.direccion, par.tag, par.estimulante, par.estimuladas))
						{
							return false;
						}
					}
					return true;
				}
			}
		}

		public abstract class RequerimientoBase
		{
			[NonSerialized]
			private string[] m_rutaSeparada;

			[InterpretacionFieldSelector]
			public string rutaV2;

			[InterpretacionFieldValueSelector(fieldDeRuta = "rutaV2")]
			public int valorPrimario;

			public bool usarValorSegundario;

			[InterpretacionFieldValueSelector(fieldDeRuta = "rutaV2")]
			public int valorSegundario;

			public bool usarValorTerciario;

			[InterpretacionFieldValueSelector(fieldDeRuta = "rutaV2")]
			public int valorTerciario;

			public IReadOnlyList<string> rutaSeparada
			{
				get
				{
					if (m_rutaSeparada == null)
					{
						m_rutaSeparada = rutaV2.Split('.');
					}
					return m_rutaSeparada;
				}
			}
		}

		[Serializable]
		public class MensajesDeRequerimiento
		{
			[TextArea(2, 5)]
			public string positivo;

			[TextArea(2, 5)]
			public string negativo;

			public string positivoLocalized => positivo.GetLocalizedText();

			public string negativoLocalized => negativo.GetLocalizedText();
		}

		[Serializable]
		public class MensajesDeRequerimientoSingle
		{
			[TextArea(2, 5)]
			public string msg;

			public string msgLocalized => msg.GetLocalizedText();
		}

		public string ID;

		public string nombre;

		public bool blockeada;

		public Interpretacion.Capacidad risk = Interpretacion.Capacidad.veryLow;

		[TextArea(5, 10)]
		public string descripcion;

		[Space]
		public IncomeConfig incomeConfig = new IncomeConfig();

		[Space]
		public Mensajes mensajes = new Mensajes();

		public AI aI = new AI();

		public List<Requerimiento> requerimientos = new List<Requerimiento>();

		public List<AntiRequerimiento> antiRequerimientos = new List<AntiRequerimiento>();

		public List<Bonus> bonuses = new List<Bonus>();

		public List<Bonus> antiBonuses = new List<Bonus>();

		private static HashSet<string> m_TempCheckRutasValidity = new HashSet<string>();

		public bool isValid
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(ID) && !string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(descripcion) && RutasSonValidas())
				{
					return aI.isValid;
				}
				return false;
			}
		}

		public bool RutasSonValidas()
		{
			try
			{
				for (int i = 0; i < requerimientos.Count; i++)
				{
					if (!m_TempCheckRutasValidity.Add(requerimientos[i].rutaV2))
					{
						Debug.LogError("Ruta: " + requerimientos[i].rutaV2 + " ya existe, repetido en requerimientos");
						return false;
					}
				}
			}
			finally
			{
				m_TempCheckRutasValidity.Clear();
			}
			try
			{
				for (int j = 0; j < antiRequerimientos.Count; j++)
				{
					if (!m_TempCheckRutasValidity.Add(antiRequerimientos[j].rutaV2))
					{
						Debug.LogError("Ruta: " + antiRequerimientos[j].rutaV2 + " ya existe, repetido en anti-requerimientos");
						return false;
					}
				}
			}
			finally
			{
				m_TempCheckRutasValidity.Clear();
			}
			try
			{
				for (int k = 0; k < bonuses.Count; k++)
				{
					if (!m_TempCheckRutasValidity.Add(bonuses[k].rutaV2))
					{
						Debug.LogError("Ruta: " + bonuses[k].rutaV2 + " ya existe, repetido en bonuses");
						return false;
					}
				}
			}
			finally
			{
				m_TempCheckRutasValidity.Clear();
			}
			try
			{
				for (int l = 0; l < antiBonuses.Count; l++)
				{
					if (!m_TempCheckRutasValidity.Add(antiBonuses[l].rutaV2))
					{
						Debug.LogError("Ruta: " + antiBonuses[l].rutaV2 + " ya existe, repetido en anti-bonuses");
						return false;
					}
				}
			}
			finally
			{
				m_TempCheckRutasValidity.Clear();
			}
			return true;
		}

		private void OnValidate()
		{
			incomeConfig.UpdateIncomeDebug();
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Print Mensaje Modelo es Aceptada?"
			};
		}

		protected override void OnAplicar1()
		{
			if (Singleton<CurrentTargetChar>.existeEnScena)
			{
				Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
				AgenciasHelper.Respuesta respuesta = null;
				IJsonMemoryNode memoriaDeAgencia = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias/" + ID, crear: true);
				AgenciasHelper.ModeloEsAceptadaPorAgencia(character, this, memoriaDeAgencia, ref respuesta);
				Debug.Log(Singleton<OtrasAgencias>.instance.GetMsgModelo(ID, character.ID_Unico.ToString(), respuesta) + "\n");
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Print Mensaje No Asistio"
			};
		}

		protected override void OnAplicar2()
		{
			if (Singleton<CurrentTargetChar>.existeEnScena)
			{
				Character character = CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character;
				Debug.Log(Singleton<OtrasAgencias>.instance.GetMsgModeloNoAsistio(ID, character.ID_Unico.ToString()) + "\n");
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Print Mensaje Quiere ir?"
			};
		}

		protected override void OnAplicar3()
		{
			if (Singleton<CurrentTargetChar>.existeEnScena)
			{
				AgenciasHelper.ModeloQuiereIrAgencia(CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character, this, out var _, out var _, out var _, out var ConsentOffsetParaParTargetModificado, out var _, out var _, out var _, out var _, out var EsConsentidoIrAAgenciaNoModificado);
				Debug.Log("Proc de IR forzosamente: " + FemaleCharacterModelo.ProbDeIrAOtraAgencia(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, CurrentMainCharacter<CurrentMainChar, MainChar>.current.character.ID_UnicoString, 0f), ConsentOffsetParaParTargetModificado) + " | quiere ir: " + EsConsentidoIrAAgenciaNoModificado);
			}
		}
	}
}
