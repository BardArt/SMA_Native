using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	[ProveedorDeAgenciasIds("ids")]
	public class OtrasAgencias : Singleton<OtrasAgencias>
	{
		[Serializable]
		public class IncomeChangeBuffAndDebuff
		{
			[StringSelectorV2(typeof(ProveedorBuffIdsAttribute))]
			public string smallIncrease;

			[StringSelectorV2(typeof(ProveedorBuffIdsAttribute))]
			public string smallDecrease;

			[StringSelectorV2(typeof(ProveedorBuffIdsAttribute))]
			public string increase;

			[StringSelectorV2(typeof(ProveedorBuffIdsAttribute))]
			public string decrease;
		}

		[Serializable]
		public class IniciosMsg
		{
			public Agencia.MensajesDeRequerimiento inicio = new Agencia.MensajesDeRequerimiento();
		}

		[Serializable]
		public class CuerposMsg
		{
			public Agencia.MensajesDeRequerimiento cuerpo = new Agencia.MensajesDeRequerimiento();

			public Agencia.MensajesDeRequerimientoSingle cuerpoAntiRequerimientos = new Agencia.MensajesDeRequerimientoSingle();

			public Agencia.MensajesDeRequerimientoSingle cuerpoSinRequerimientos = new Agencia.MensajesDeRequerimientoSingle();

			public Agencia.MensajesDeRequerimientoSingle cuerpoNoAsistio = new Agencia.MensajesDeRequerimientoSingle();

			public Agencia.MensajesDeRequerimientoSingle cuerpoUnlocked = new Agencia.MensajesDeRequerimientoSingle();
		}

		[Serializable]
		public class BonusesMsg
		{
			public Agencia.MensajesDeRequerimiento conBonuses = new Agencia.MensajesDeRequerimiento();

			public Agencia.MensajesDeRequerimiento adicionalAlDesblokear = new Agencia.MensajesDeRequerimiento();
		}

		[Serializable]
		public class FinalesMsg
		{
			public Agencia.MensajesDeRequerimiento final = new Agencia.MensajesDeRequerimiento();
		}

		[SerializeField]
		private List<Agencia> m_agencias = new List<Agencia>();

		[SerializeField]
		private IniciosMsg m_IniciosPorDefecto = new IniciosMsg();

		[SerializeField]
		private CuerposMsg m_CuerposPorDefecto = new CuerposMsg();

		[SerializeField]
		private BonusesMsg m_BonusesPorDefecto = new BonusesMsg();

		[SerializeField]
		private FinalesMsg m_FinalesPorDefecto = new FinalesMsg();

		[SerializeField]
		private IncomeChangeBuffAndDebuff m_IncomeChangeBuffAndDebuff = new IncomeChangeBuffAndDebuff();

		[NonSerialized]
		private Dictionary<string, Agencia> m_agenciasDeId = new Dictionary<string, Agencia>();

		private static bool m_printedDireccionProblem;

		private static List<MemberInfo> m_acendenciaTemp = new List<MemberInfo>();

		public static ICollection<string> ids => Singleton<OtrasAgencias>.instance.m_agenciasDeId.Keys;

		public IReadOnlyList<Agencia> agencias => m_agencias;

		public IncomeChangeBuffAndDebuff incomeChangeBuffAndDebuff => m_IncomeChangeBuffAndDebuff;

		public IniciosMsg iniciosPorDefecto => m_IniciosPorDefecto;

		public CuerposMsg cuerposPorDefecto => m_CuerposPorDefecto;

		public BonusesMsg bonusesPorDefecto => m_BonusesPorDefecto;

		public FinalesMsg finalesPorDefecto => m_FinalesPorDefecto;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			m_agenciasDeId.Clear();
			for (int i = 0; i < m_agencias.Count; i++)
			{
				Agencia agencia = m_agencias[i];
				if (!agencia.isValid)
				{
					Debug.LogError("Agencia: " + agencia.name + " no es valida", agencia);
				}
				try
				{
					m_agenciasDeId.Add(agencia.ID, agencia);
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		public Agencia ObtenerAgencia(string id)
		{
			if (m_agenciasDeId.TryGetValue(id, out var value))
			{
				return value;
			}
			Debug.LogError("No se encontro agencia con id: " + id, this);
			return null;
		}

		public static bool AiEsValido(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, string tag, ParteQuePuedeEstimular estimulante, IReadOnlyList<ParteDelCuerpoHumano> estimuladas)
		{
			if (!tipoDeEstimulo.UsadoPorSMA())
			{
				return false;
			}
			for (int i = 0; i < estimuladas.Count; i++)
			{
				if (!AiEsValido(tipoDeEstimulo, direccion, tag, estimulante, estimuladas[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool AiEsValido(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, string tag, ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada)
		{
			if (!Importante(estimulada))
			{
				return false;
			}
			if (!tipoDeEstimulo.UsadoPorSMA())
			{
				return false;
			}
			if (direccion == DireccionDeEstimulo.dada)
			{
				if (!m_printedDireccionProblem)
				{
					Debug.LogError("Por ahora no es compatible, ya q aumenta drasticamente los dialogos de agencia, q la mayoura son ignutiles ej:\nHaving a weirdo kiss your tits is not something I want to happen.\nHaving a weirdo kiss my tits is not something I want to happen\nel your, nunca se usara en produccion pero aumenta demaciado la cantidad de dialogos a traducir");
					m_printedDireccionProblem = true;
				}
				return false;
			}
			int num = estimulante.ObtenerTipoDeEstimulo(tipoDeEstimulo, estimulada, tag == "golpe");
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
			{
				TipoDeEstimuloTactil tipoDeEstimuloTactil = (TipoDeEstimuloTactil)num;
				switch (tipoDeEstimuloTactil)
				{
				case TipoDeEstimuloTactil.None:
				case TipoDeEstimuloTactil.golpe:
				case TipoDeEstimuloTactil.lambida:
				case TipoDeEstimuloTactil.derramamientoDentro:
				case TipoDeEstimuloTactil.poking:
				case TipoDeEstimuloTactil.slapping:
				case TipoDeEstimuloTactil.humping:
				case TipoDeEstimuloTactil.dryHump:
					return false;
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimuloTactil.ToString());
				case TipoDeEstimuloTactil.caricia:
				case TipoDeEstimuloTactil.beso:
				case TipoDeEstimuloTactil.derramamientoSobre:
					break;
				}
				break;
			}
			case TipoDeEstimulo.coital:
			{
				TipoDeEstimuloCoital tipoDeEstimuloCoital = (TipoDeEstimuloCoital)num;
				switch (tipoDeEstimuloCoital)
				{
				case TipoDeEstimuloCoital.None:
				case TipoDeEstimuloCoital.conDedo:
					return false;
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimuloCoital.ToString());
				case TipoDeEstimuloCoital.conPene:
				case TipoDeEstimuloCoital.otros:
					break;
				}
				break;
			}
			}
			return true;
		}

		public static bool Importante(ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.pene:
				return true;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public sealed override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				playTimeVisible = false,
				text = "Cargar Mapas De Agencias \n usar refresh o reimport si no los quiere cargar"
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
		}

		public static void GetMsgDeRequerimientoV2(Agencia.RequerimientoBase requerimeinto, out StringBuilder label, out StringBuilder value)
		{
			try
			{
				label = new StringBuilder();
				value = new StringBuilder();
				PropertyInfo memberNestedOptimizado = typeof(InterpretacionCompletaDeFemale).GetMemberNestedOptimizado<PropertyInfo>(BindingFlags.Instance | BindingFlags.Public, requerimeinto.rutaSeparada, m_acendenciaTemp);
				Enum enumValue = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorPrimario);
				Enum enumValue2 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorSegundario);
				Enum enumValue3 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorTerciario);
				for (int i = 0; i < m_acendenciaTemp.Count; i++)
				{
					MemberInfo element = m_acendenciaTemp[i];
					string text;
					try
					{
						text = (Attribute.GetCustomAttribute(element, typeof(LabelLocalizadoAttribute)) as LabelLocalizadoAttribute).text;
					}
					catch (Exception ex)
					{
						throw ex;
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						label.Append(text.GetLocalizedText());
						label.Append(',');
						label.Append(' ');
					}
				}
				label.Append((Attribute.GetCustomAttribute(memberNestedOptimizado, typeof(LabelLocalizadoAttribute)) as LabelLocalizadoAttribute).text.GetLocalizedText());
				value.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue, "US").FirstLetterToUpperCaseOthersToLower());
				if (requerimeinto.usarValorSegundario)
				{
					value.Append(',');
					value.Append(' ');
					value.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue2, "US").FirstLetterToUpperCaseOthersToLower());
				}
				if (requerimeinto.usarValorTerciario)
				{
					value.Append(',');
					value.Append(' ');
					value.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue3, "US").FirstLetterToUpperCaseOthersToLower());
				}
			}
			finally
			{
				m_acendenciaTemp.Clear();
			}
		}

		public static StringBuilder GetMsgDeRequerimientoV2(Agencia.RequerimientoBase requerimeinto)
		{
			GetMsgDeRequerimientoV2(requerimeinto, out var label, out var value);
			label.Append(':');
			label.Append(' ');
			label.Append(value);
			return label;
		}

		[Obsolete]
		private static StringBuilder GetMsgDeRequerimiento(Agencia.RequerimientoBase requerimeinto)
		{
			StringBuilder stringBuilder = new StringBuilder();
			PropertyInfo memberNestedOptimizado = typeof(InterpretacionCompletaDeFemale).GetMemberNestedOptimizado<PropertyInfo>(BindingFlags.Instance | BindingFlags.Public, requerimeinto.rutaSeparada);
			Enum enumValue = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorPrimario);
			Enum enumValue2 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorSegundario);
			Enum enumValue3 = (Enum)Enum.ToObject(memberNestedOptimizado.PropertyType, requerimeinto.valorTerciario);
			stringBuilder.Append((Attribute.GetCustomAttribute(memberNestedOptimizado, typeof(LabelLocalizadoAttribute)) as LabelLocalizadoAttribute).text);
			stringBuilder.Append('=');
			stringBuilder.Append(' ');
			stringBuilder.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue, "US").FirstLetterToUpperCaseOthersToLower());
			if (requerimeinto.usarValorSegundario)
			{
				stringBuilder.Append(',');
				stringBuilder.Append(' ');
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue2, "US").FirstLetterToUpperCaseOthersToLower());
			}
			if (requerimeinto.usarValorTerciario)
			{
				stringBuilder.Append(',');
				stringBuilder.Append(' ');
				stringBuilder.Append(TextoLocalizadoAttribute.Localizado(memberNestedOptimizado.PropertyType, enumValue3, "US").FirstLetterToUpperCaseOthersToLower());
			}
			return stringBuilder;
		}

		public string GetMsgModeloNoAsistio(string agenciaID, string modeloID)
		{
			Agencia agencia = ObtenerAgencia(agenciaID);
			if (agencia == null)
			{
				throw new ArgumentNullException("agencia", "agencia null reference.");
			}
			Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(modeloID);
			if (character == null)
			{
				throw new ArgumentNullException("modelo", "modelo null reference.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrWhiteSpace(agencia.mensajes.inicio?.negativo))
			{
				stringBuilder.Append(string.Format(m_IniciosPorDefecto.inicio.negativoLocalized, character.nombreCompleto));
			}
			else
			{
				stringBuilder.Append(string.Format(agencia.mensajes.inicio.negativoLocalized, character.nombreCompleto));
			}
			stringBuilder.Append(' ');
			if (!string.IsNullOrWhiteSpace(agencia.mensajes.cuerpoModeloNoAsistioEntrevista.msg))
			{
				stringBuilder.Append(agencia.mensajes.cuerpoModeloNoAsistioEntrevista.msgLocalized);
			}
			else
			{
				stringBuilder.Append(m_CuerposPorDefecto.cuerpoNoAsistio.msgLocalized);
			}
			return stringBuilder.ToString();
		}

		public string GetMsgUnloked(string agenciaID)
		{
			Agencia agencia = ObtenerAgencia(agenciaID);
			if (agencia == null)
			{
				throw new ArgumentNullException("agencia", "agencia null reference.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrWhiteSpace(agencia.mensajes.unLocked?.msg))
			{
				stringBuilder.Append(string.Format(m_CuerposPorDefecto.cuerpoUnlocked.msgLocalized, agencia.nombre));
			}
			else
			{
				stringBuilder.Append(string.Format(agencia.mensajes.unLocked.msgLocalized, agencia.nombre));
			}
			return stringBuilder.ToString();
		}

		public string GetMsgModelo(string agenciaID, string modeloID, AgenciasHelper.Respuesta respuesta)
		{
			Agencia agencia = ObtenerAgencia(agenciaID);
			if (agencia == null)
			{
				throw new ArgumentNullException("agencia", "agencia null reference.");
			}
			Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(modeloID);
			if (character == null)
			{
				throw new ArgumentNullException("modelo", "modelo null reference.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			HashSet<string> hashSet = new HashSet<string>();
			if (respuesta.esAceptada)
			{
				if (string.IsNullOrWhiteSpace(agencia.mensajes.inicio?.positivo))
				{
					stringBuilder.Append(string.Format(m_IniciosPorDefecto.inicio.positivoLocalized, character.nombreCompleto));
				}
				else
				{
					stringBuilder.Append(string.Format(agencia.mensajes.inicio.positivoLocalized, character.nombreCompleto));
				}
				stringBuilder.Append(' ');
				hashSet.Clear();
				stringBuilder.Append(' ');
				Agencia.Requerimiento requerimiento = respuesta.requerimientosActivados.RandomItemReadOnly();
				if (requerimiento == null)
				{
					if (string.IsNullOrWhiteSpace(agencia.mensajes.cuerpoSinRequerimientos?.msg))
					{
						if (hashSet.Add(m_CuerposPorDefecto.cuerpoSinRequerimientos.msgLocalized))
						{
							stringBuilder.Append(m_CuerposPorDefecto.cuerpoSinRequerimientos.msgLocalized);
						}
					}
					else if (hashSet.Add(agencia.mensajes.cuerpoSinRequerimientos.msgLocalized))
					{
						stringBuilder.Append(agencia.mensajes.cuerpoSinRequerimientos.msgLocalized);
					}
				}
				else if (string.IsNullOrWhiteSpace(requerimiento.mensajesDeRequerimiento?.positivo))
				{
					string arg = GetMsgDeRequerimientoV2(requerimiento).ToString();
					arg = string.Format(m_CuerposPorDefecto.cuerpo.positivoLocalized, arg);
					if (hashSet.Add(arg))
					{
						stringBuilder.Append(arg);
					}
				}
				else if (hashSet.Add(requerimiento.mensajesDeRequerimiento.positivoLocalized))
				{
					stringBuilder.Append(requerimiento.mensajesDeRequerimiento.positivoLocalized);
				}
				hashSet.Clear();
				for (int i = 0; i < respuesta.bonusesActivados.Count; i++)
				{
					AgenciasHelper.BonusRespuesta bonusRespuesta = respuesta.bonusesActivados[i];
					if (bonusRespuesta.estaDesblokeado)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(bonusRespuesta.bonus.postMensajesAlDesblokear?.msg))
					{
						string arg2 = GetMsgDeRequerimientoV2(bonusRespuesta.bonus).ToString();
						arg2 = string.Format(m_BonusesPorDefecto.adicionalAlDesblokear.positivoLocalized, arg2);
						if (hashSet.Add(arg2))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg2);
						}
					}
					else if (hashSet.Add(bonusRespuesta.bonus.postMensajesAlDesblokear.msgLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(bonusRespuesta.bonus.postMensajesAlDesblokear.msgLocalized);
					}
				}
				hashSet.Clear();
				for (int j = 0; j < respuesta.antiBonusesActivados.Count; j++)
				{
					AgenciasHelper.BonusRespuesta bonusRespuesta2 = respuesta.antiBonusesActivados[j];
					if (bonusRespuesta2.estaDesblokeado)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(bonusRespuesta2.bonus.postMensajesAlDesblokear?.msg))
					{
						string arg3 = GetMsgDeRequerimientoV2(bonusRespuesta2.bonus).ToString();
						arg3 = string.Format(m_BonusesPorDefecto.adicionalAlDesblokear.negativoLocalized, arg3);
						if (hashSet.Add(arg3))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg3);
						}
					}
					else if (hashSet.Add(bonusRespuesta2.bonus.postMensajesAlDesblokear.msgLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(bonusRespuesta2.bonus.postMensajesAlDesblokear.msgLocalized);
					}
				}
				hashSet.Clear();
				for (int k = 0; k < respuesta.bonusesActivados.Count; k++)
				{
					AgenciasHelper.BonusRespuesta bonusRespuesta3 = respuesta.bonusesActivados[k];
					if (!bonusRespuesta3.estaDesblokeado)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(bonusRespuesta3.bonus.postMensajesDeBonus?.msg))
					{
						string arg4 = GetMsgDeRequerimientoV2(bonusRespuesta3.bonus).ToString();
						arg4 = string.Format(m_BonusesPorDefecto.conBonuses.positivoLocalized, arg4);
						if (hashSet.Add(arg4))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg4);
						}
					}
					else if (hashSet.Add(bonusRespuesta3.bonus.postMensajesDeBonus.msgLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(bonusRespuesta3.bonus.postMensajesDeBonus.msgLocalized);
					}
				}
				hashSet.Clear();
				for (int l = 0; l < respuesta.antiBonusesActivados.Count; l++)
				{
					AgenciasHelper.BonusRespuesta bonusRespuesta4 = respuesta.antiBonusesActivados[l];
					if (bonusRespuesta4.estaDesblokeado)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(bonusRespuesta4.bonus.postMensajesDeBonus?.msg))
					{
						string arg5 = GetMsgDeRequerimientoV2(bonusRespuesta4.bonus).ToString();
						arg5 = string.Format(m_BonusesPorDefecto.conBonuses.negativoLocalized, arg5);
						if (hashSet.Add(arg5))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg5);
						}
					}
					else if (hashSet.Add(bonusRespuesta4.bonus.postMensajesDeBonus.msgLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(bonusRespuesta4.bonus.postMensajesDeBonus.msgLocalized);
					}
				}
				hashSet.Clear();
				stringBuilder.Append('\n');
				if (string.IsNullOrWhiteSpace(agencia.mensajes.final?.positivo))
				{
					stringBuilder.Append(string.Format(m_FinalesPorDefecto.final.positivoLocalized, agencia.nombre));
				}
				else
				{
					stringBuilder.Append(string.Format(agencia.mensajes.final.positivoLocalized, agencia.nombre));
				}
			}
			else
			{
				if (string.IsNullOrWhiteSpace(agencia.mensajes.inicio?.negativo))
				{
					stringBuilder.Append(string.Format(m_IniciosPorDefecto.inicio.negativoLocalized, character.nombreCompleto));
				}
				else
				{
					stringBuilder.Append(string.Format(agencia.mensajes.inicio.negativoLocalized, character.nombreCompleto));
				}
				hashSet.Clear();
				for (int m = 0; m < agencia.requerimientos.Count; m++)
				{
					Agencia.Requerimiento agenciaReq = agencia.requerimientos[m];
					if (respuesta.requerimientosActivados.FirstOrDefault((Agencia.Requerimiento req) => req.rutaV2 == agenciaReq.rutaV2) != null)
					{
						continue;
					}
					if (string.IsNullOrWhiteSpace(agenciaReq.mensajesDeRequerimiento?.negativo))
					{
						string arg6 = GetMsgDeRequerimientoV2(agenciaReq).ToString();
						arg6 = string.Format(m_CuerposPorDefecto.cuerpo.negativoLocalized, arg6);
						if (hashSet.Add(arg6))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg6);
						}
					}
					else if (hashSet.Add(agenciaReq.mensajesDeRequerimiento.negativoLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(agenciaReq.mensajesDeRequerimiento.negativoLocalized);
					}
				}
				hashSet.Clear();
				Agencia.AntiRequerimiento antiRequerimiento = respuesta.antiRequerimientosActivados.RandomItemReadOnly();
				if (antiRequerimiento != null)
				{
					if (string.IsNullOrWhiteSpace(antiRequerimiento.mensajesDeRequerimiento?.msg))
					{
						string arg7 = GetMsgDeRequerimientoV2(antiRequerimiento).ToString();
						arg7 = string.Format(m_CuerposPorDefecto.cuerpoAntiRequerimientos.msgLocalized, arg7);
						if (hashSet.Add(arg7))
						{
							stringBuilder.Append('\n');
							stringBuilder.Append(arg7);
						}
					}
					else if (hashSet.Add(antiRequerimiento.mensajesDeRequerimiento.msgLocalized))
					{
						stringBuilder.Append('\n');
						stringBuilder.Append(antiRequerimiento.mensajesDeRequerimiento.msgLocalized);
					}
				}
				hashSet.Clear();
				stringBuilder.Append('\n');
				if (string.IsNullOrWhiteSpace(agencia.mensajes.final?.negativo))
				{
					stringBuilder.Append(string.Format(m_FinalesPorDefecto.final.negativoLocalized, agencia.nombre));
				}
				else
				{
					stringBuilder.Append(string.Format(agencia.mensajes.final.negativoLocalized, agencia.nombre));
				}
			}
			return stringBuilder.ToString();
		}

		public override SingletonEditorBotones Boton3()
		{
			return new SingletonEditorBotones
			{
				text = "Print Agencia Mensajes"
			};
		}

		public override void Aplicar3()
		{
			base.Aplicar3();
			foreach (Agencia agencia in m_agencias)
			{
				MonoBehaviour.print("AGENCIA -> " + agencia.ID);
				string empty = string.Empty;
				empty = empty + agencia.nombre + ":\n";
				empty = empty + string.Format(m_IniciosPorDefecto.inicio.positivoLocalized, "[Nombre Modelo Here]") + " ";
				if (agencia.requerimientos.Count == 0)
				{
					empty += m_CuerposPorDefecto.cuerpoSinRequerimientos.msgLocalized;
					empty += "\n";
				}
				else
				{
					foreach (Agencia.Requerimiento requerimiento in agencia.requerimientos)
					{
						if (string.IsNullOrWhiteSpace(requerimiento.mensajesDeRequerimiento?.positivo))
						{
							string arg = GetMsgDeRequerimientoV2(requerimiento).ToString();
							empty += string.Format(m_CuerposPorDefecto.cuerpo.positivoLocalized, arg);
						}
						else
						{
							empty += requerimiento.mensajesDeRequerimiento.positivoLocalized;
						}
						empty += "\n";
					}
				}
				foreach (Agencia.Bonus bonuse in agencia.bonuses)
				{
					if (string.IsNullOrWhiteSpace(bonuse.postMensajesAlDesblokear?.msg))
					{
						string arg2 = GetMsgDeRequerimientoV2(bonuse).ToString();
						empty += string.Format(m_BonusesPorDefecto.adicionalAlDesblokear.positivoLocalized, arg2);
					}
					else
					{
						empty += bonuse.postMensajesAlDesblokear.msgLocalized;
					}
					empty += "\n";
				}
				foreach (Agencia.Bonus antiBonuse in agencia.antiBonuses)
				{
					if (string.IsNullOrWhiteSpace(antiBonuse.postMensajesAlDesblokear?.msg))
					{
						string arg3 = GetMsgDeRequerimientoV2(antiBonuse).ToString();
						empty += string.Format(m_BonusesPorDefecto.adicionalAlDesblokear.negativoLocalized, arg3);
					}
					else
					{
						empty += antiBonuse.postMensajesAlDesblokear.msgLocalized;
					}
					empty += "\n";
				}
				foreach (Agencia.Bonus bonuse2 in agencia.bonuses)
				{
					if (string.IsNullOrWhiteSpace(bonuse2.postMensajesDeBonus?.msg))
					{
						string arg4 = GetMsgDeRequerimientoV2(bonuse2).ToString();
						empty += string.Format(m_BonusesPorDefecto.conBonuses.positivoLocalized, arg4);
					}
					else
					{
						empty += bonuse2.postMensajesDeBonus.msgLocalized;
					}
					empty += "\n";
				}
				foreach (Agencia.Bonus antiBonuse2 in agencia.antiBonuses)
				{
					if (string.IsNullOrWhiteSpace(antiBonuse2.postMensajesDeBonus?.msg))
					{
						string arg5 = GetMsgDeRequerimientoV2(antiBonuse2).ToString();
						empty += string.Format(m_BonusesPorDefecto.conBonuses.negativoLocalized, arg5);
					}
					else
					{
						empty += antiBonuse2.postMensajesDeBonus.msgLocalized;
					}
					empty += "\n";
				}
				empty += string.Format(m_FinalesPorDefecto.final.positivoLocalized, agencia.nombre);
				MonoBehaviour.print(empty);
				MonoBehaviour.print("TODO Negativos");
			}
		}
	}
}
