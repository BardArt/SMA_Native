using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Memorias
{
	[MemoriaRelatedBehaviour]
	[Obsolete("", true)]
	public abstract class MemoriaDeCharacterEstimulable : MemoriaDeCharacterBase, IReactorRegistrador
	{
		private delegate bool TryGetKeyHandle<TKey>(string data, out TKey resultKey);

		private class Wrapper
		{
			public int[] data;
		}

		public class DataDeMaxValuePorEstimulosConPartes : Dictionary<(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), MaxValueData>
		{
		}

		public class DataDeEstimulosConPartes : Dictionary<(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), Data>
		{
		}

		public class DataDeEstimulosEnPartes : Dictionary<(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>
		{
		}

		public class DataDeEstimulosDePartes : Dictionary<(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular), Data>
		{
		}

		public class DataDeEstimulosBasicos : Dictionary<(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo), Data>
		{
		}

		public class DataDeEstimulosEspecificosEnPartes : Dictionary<(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>
		{
		}

		public class DataDeEstimulosEspecificos : Dictionary<(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo), Data>
		{
		}

		[Serializable]
		public struct MaxValueData
		{
			public float times;

			public int sessions;

			public long lastSession;

			public bool isValid => lastSession > 0;
		}

		[Serializable]
		public struct Data
		{
			public float duration;

			public float damage;

			public int sessions;

			public long lastSession;

			public bool isValid => lastSession > 0;
		}

		private const string maxValuePorestimulosConPartesDataKey = "MaxValuePorEstimulosConPartes";

		private const string estimulosConPartesDataKey = "EstimulosConPartes";

		private const string estimulosEnPartesDataKey = "EstimulosEnPartes";

		private const string estimulosDePartesDataKey = "EstimulosDePartes";

		private const string estimulosBasicosDataKey = "EstimulosBasicosRegistro";

		private const string estimulosEspecificoDePartesDataKey = "EstimulosEspecificoDePartes";

		private const string estimulosEspecificoDataKey = "EstimulosEspecifico";

		private const string estimulosDataKey = "Estimulos";

		private const string maxPlacer = "Orgasmos";

		private const string maxRage = "Enfurecidas";

		private const string maxPain = "Desmayos";

		private const string maxDeception = "Decepciones";

		private Dictionary<Guid, DataDeMaxValuePorEstimulosConPartes> m_maxValuePorEstimulosRegistradosConPartesFast = new Dictionary<Guid, DataDeMaxValuePorEstimulosConPartes>();

		private Dictionary<Guid, DataDeEstimulosConPartes> m_estimulosRegistradosConPartesFast = new Dictionary<Guid, DataDeEstimulosConPartes>();

		private Dictionary<Guid, DataDeEstimulosEnPartes> m_estimulosRegistradosEnPartesFast = new Dictionary<Guid, DataDeEstimulosEnPartes>();

		private Dictionary<Guid, DataDeEstimulosDePartes> m_estimulosRegistradosDePartesFast = new Dictionary<Guid, DataDeEstimulosDePartes>();

		private Dictionary<Guid, DataDeEstimulosBasicos> m_estimulosRegistradosBasicoFast = new Dictionary<Guid, DataDeEstimulosBasicos>();

		private Dictionary<Guid, DataDeEstimulosEspecificosEnPartes> m_estimulosEspecificosRegistradosEnPartesFast = new Dictionary<Guid, DataDeEstimulosEspecificosEnPartes>();

		private Dictionary<Guid, DataDeEstimulosEspecificos> m_estimulosEspecificosRegistradosFast = new Dictionary<Guid, DataDeEstimulosEspecificos>();

		private EmocionesFemeninas m_emos;

		[ReadOnlyUI]
		[SerializeField]
		private long m_currentSession;

		private const string EstimuloDeParteKeyAdded = "EstimuloDeParte";

		private const string EstimuloEnParteDeParteKeyAdded = "EstimuloEnParteDeParte";

		private const string EstimuloEnParteKeyAdded = "EstimuloEnParte";

		private const string EstimuloKeyAdded = "Estimulo";

		private const string EstimuloEspecificoEnParteKeyAdded = "EstimuloEspecificoEnParte";

		private const string EstimuloEspecificoKeyAdded = "EstimuloEspecifico";

		private const string WrapperFormat = "\"data\":{0}";

		public sealed override string selfMemKeyName => "Estimulos";

		public event IReactorReaccionandoHandler reaccionando;

		protected override void AwakeUnityEvent()
		{
			throw new NotSupportedException();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_currentSession = Singleton<TiempoDeJuego>.instance.tiempoActual.Ticks;
			m_emos.updatedEmociones += M_emos_updatedEmociones;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_emos.updatedEmociones -= M_emos_updatedEmociones;
		}

		public void Registrar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			for (int i = 0; i < resultadosEnFrame.Count; i++)
			{
				ICalculoDeEstimulo calculoDeEstimulo = resultadosEnFrame[i];
				if (calculoDeEstimulo.tipo == TipoDeCalculoDeEstimulo.frame)
				{
					RegistrarEstimulo(calculoDeEstimulo as ICalculoDeInteracionEstimulante);
				}
			}
		}

		private void RegistrarEstimulo(ICalculoDeInteracionEstimulante estimulo)
		{
			ICharacterUnico character = estimulo.GetCharacter();
			if (character == null)
			{
				if (Application.isEditor || Debug.isDebugBuild)
				{
					Debug.LogWarning("No se pudo registrar estimulo por q estimulante productor es null o no es character");
				}
			}
			else if (estimulo is ICalculoDeEstimuloCompleto estimulo2)
			{
				registrarMaxValuePorEstimuloConPartes(character, estimulo2);
				registrarEstimuloConPartes(character, estimulo2);
				registrarEstimuloDeParteEstimulante(character, estimulo2);
				registrarEstimuloEnParte(character, estimulo2);
				registrarEstimulo(character, estimulo2);
				registrarEstimuloEspecificoEnParte(character, estimulo2);
				registrarEstimuloEspecifico(character, estimulo2);
			}
		}

		private void registrarMaxValuePorEstimuloConPartes(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			if (!estimulo.emocion.currentFrameIsValueAtMax)
			{
				return;
			}
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeMaxValuePorEstimulosConPartes dataDeMaxValuePorEstimulosConPartes = ObtenerMaxValuePorEstimulosConPartesPorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = ObtenerValorConPartes(estimulo);
			if (dataDeMaxValuePorEstimulosConPartes.TryGetValue(key, out var value))
			{
				value.times += 1f;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeMaxValuePorEstimulosConPartes[key] = value;
			}
			else
			{
				value.times = 1f;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeMaxValuePorEstimulosConPartes.Add(key, value);
			}
		}

		private void registrarEstimuloConPartes(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosConPartes dataDeEstimulosConPartes = ObtenerEstimulosConPartesPorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = ObtenerValorConPartes(estimulo);
			if (dataDeEstimulosConPartes.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosConPartes[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosConPartes.Add(key, value);
			}
		}

		private void registrarEstimuloDeParteEstimulante(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosDePartes dataDeEstimulosDePartes = ObtenerEstimulosDePartePorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key = ObtenerValorDeParte(estimulo);
			if (dataDeEstimulosDePartes.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosDePartes[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosDePartes.Add(key, value);
			}
		}

		private void registrarEstimuloEnParte(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosEnPartes dataDeEstimulosEnPartes = ObtenerEstimulosEnPartePorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) key = ObtenerValorEnParte(estimulo);
			if (dataDeEstimulosEnPartes.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosEnPartes[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosEnPartes.Add(key, value);
			}
		}

		private void registrarEstimulo(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosBasicos dataDeEstimulosBasicos = ObtenerEstimulosBasicosPorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) key = ObtenerValorBasico(estimulo);
			if (dataDeEstimulosBasicos.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosBasicos[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosBasicos.Add(key, value);
			}
		}

		private void registrarEstimuloEspecificoEnParte(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosEspecificosEnPartes dataDeEstimulosEspecificosEnPartes = ObtenerEstimulosEspecificosEnPartePorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) key = ObtenerValorEspecificoDeParte(estimulo);
			if (dataDeEstimulosEspecificosEnPartes.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosEspecificosEnPartes[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosEspecificosEnPartes.Add(key, value);
			}
		}

		private void registrarEstimuloEspecifico(ICharacterUnico estimulante, ICalculoDeEstimuloCompleto estimulo)
		{
			Guid iD_Unico = estimulante.ID_Unico;
			DataDeEstimulosEspecificos dataDeEstimulosEspecificos = ObtenerEstimulosEspecificosPorCharacter(iD_Unico);
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) key = ObtenerValorEspecifico(estimulo);
			if (dataDeEstimulosEspecificos.TryGetValue(key, out var value))
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado);
				value.damage += estado.estimulacionGeneradaEnFrame;
				value.duration += Time.deltaTime;
				if (value.lastSession != m_currentSession)
				{
					value.sessions++;
					value.lastSession = m_currentSession;
				}
				dataDeEstimulosEspecificos[key] = value;
			}
			else
			{
				ReactorSegundario.GetEstadoConMasEstimuloEnFrame(estimulo, out var estado2);
				value.damage = estado2.estimulacionGeneradaEnFrame;
				value.duration = Time.deltaTime;
				value.sessions = 1;
				value.lastSession = m_currentSession;
				dataDeEstimulosEspecificos.Add(key, value);
			}
		}

		public bool ConoceACurrentMainCharacter()
		{
			Character current = MainChar.current;
			if (current == null)
			{
				return false;
			}
			IMemoryNodeReadOnly<string, string> memoryNodeReadOnly = base.memoriaReadOnly.FindChildReadOnly("Conocidos");
			if (memoryNodeReadOnly == null)
			{
				return false;
			}
			return memoryNodeReadOnly.FindData(current.ID_Unico.ToString()) != null;
		}

		public void RegistrarCurrentMainCharacterComoConocido()
		{
			Character current = MainChar.current;
			if (!(current == null))
			{
				MemoriaDeCharacterBase.RegistrarDeep(this, "Conocidos", current.ID_Unico.ToString(), string.Empty);
			}
		}

		public int CantidadDeOrgasmosPorCurrentMain()
		{
			return MemoriaDeCharacterBase.CantidadRegistrada(this, "Orgasmos", MainChar.current.ID_Unico.ToString());
		}

		public bool EstimuloEstaRegistrado(Guid characterID, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ReaccionHumana).GetEnumValoresInt();
			for (int i = 1; i < enumValoresInt.Count; i++)
			{
				ReaccionHumana emocion = (ReaccionHumana)i;
				if (EstimuloEstaRegistrado(characterID, emocion, tipo, direccion))
				{
					return true;
				}
			}
			return false;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
		{
			if (!m_estimulosRegistradosBasicoFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) key = (emocion, tipo, direccion);
			return value?.ContainsKey(key) == true;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada)
		{
			if (!m_estimulosRegistradosEnPartesFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) key = (emocion, tipo, direccion, parteEstimulada);
			return value?.ContainsKey(key) == true;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulanteParte)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ReaccionHumana).GetEnumValoresInt();
			for (int i = 1; i < enumValoresInt.Count; i++)
			{
				ReaccionHumana emocion = (ReaccionHumana)i;
				if (EstimuloEstaRegistrado(characterID, emocion, tipo, direccion, estimulanteParte))
				{
					return true;
				}
			}
			return false;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_estimulosRegistradosDePartesFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, estimulanteParte);
			return value?.ContainsKey(key) == true;
		}

		public bool MaxValuePorEstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_maxValuePorEstimulosRegistradosConPartesFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, parteEstimulada, estimulanteParte);
			return value?.ContainsKey(key) == true;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular estimulanteParte)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ReaccionHumana).GetEnumValoresInt();
			for (int i = 1; i < enumValoresInt.Count; i++)
			{
				ReaccionHumana emocion = (ReaccionHumana)i;
				if (EstimuloEstaRegistrado(characterID, emocion, tipo, direccion, parteEstimulada, estimulanteParte))
				{
					return true;
				}
			}
			return false;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_estimulosRegistradosConPartesFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, parteEstimulada, estimulanteParte);
			return value?.ContainsKey(key) == true;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ReaccionHumana).GetEnumValoresInt();
			for (int i = 1; i < enumValoresInt.Count; i++)
			{
				ReaccionHumana emocion = (ReaccionHumana)i;
				if (EstimuloEstaRegistrado(characterID, emocion, tipo, especifico, direccion, parteEstimulada))
				{
					return true;
				}
			}
			return false;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada)
		{
			if (!m_estimulosEspecificosRegistradosEnPartesFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) key = (emocion, tipo, especifico, direccion, parteEstimulada);
			return value?.ContainsKey(key) == true;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion)
		{
			IReadOnlyList<int> enumValoresInt = typeof(ReaccionHumana).GetEnumValoresInt();
			for (int i = 1; i < enumValoresInt.Count; i++)
			{
				ReaccionHumana emocion = (ReaccionHumana)i;
				if (EstimuloEstaRegistrado(characterID, emocion, tipo, especifico, direccion))
				{
					return true;
				}
			}
			return false;
		}

		public bool EstimuloEstaRegistrado(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion)
		{
			if (!m_estimulosEspecificosRegistradosFast.TryGetValue(characterID, out var value))
			{
				return false;
			}
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) key = (emocion, tipo, especifico, direccion);
			return value?.ContainsKey(key) == true;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion)
		{
			if (!m_estimulosRegistradosBasicoFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) key = (emocion, tipo, direccion);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada)
		{
			if (!m_estimulosRegistradosEnPartesFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) key = (emocion, tipo, direccion, parteEstimulada);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_estimulosRegistradosDePartesFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, estimulanteParte);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public MaxValueData MaxValuePorEstimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_maxValuePorEstimulosRegistradosConPartesFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(MaxValueData);
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, parteEstimulada, estimulanteParte);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular estimulanteParte)
		{
			if (!m_estimulosRegistradosConPartesFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) key = (emocion, tipo, direccion, parteEstimulada, estimulanteParte);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada)
		{
			if (!m_estimulosEspecificosRegistradosEnPartesFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) key = (emocion, tipo, especifico, direccion, parteEstimulada);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		public Data Estimulo(Guid characterID, ReaccionHumana emocion, TipoDeEstimulo tipo, int especifico, DireccionDeEstimulo direccion)
		{
			if (!m_estimulosEspecificosRegistradosFast.TryGetValue(characterID, out var value) || value == null)
			{
				return default(Data);
			}
			(ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) key = (emocion, tipo, especifico, direccion);
			value.TryGetValue(key, out var value2);
			return value2;
		}

		protected override void OnLoadMemory(JsonMemoryNode m_memoria)
		{
			LoadDic<DataDeMaxValuePorEstimulosConPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), MaxValueData>(m_memoria, "MaxValuePorEstimulosConPartes", ObtenerMaxValuePorEstimulosConPartesPorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosConPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), Data>(m_memoria, "EstimulosConPartes", ObtenerEstimulosConPartesPorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosDePartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular), Data>(m_memoria, "EstimulosDePartes", ObtenerEstimulosDePartePorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosEnPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>(m_memoria, "EstimulosEnPartes", ObtenerEstimulosEnPartePorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosBasicos, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo), Data>(m_memoria, "EstimulosBasicosRegistro", ObtenerEstimulosBasicosPorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosEspecificosEnPartes, (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>(m_memoria, "EstimulosEspecificoDePartes", ObtenerEstimulosEspecificosEnPartePorCharacter, TryDeSerial);
			LoadDic<DataDeEstimulosEspecificos, (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo), Data>(m_memoria, "EstimulosEspecifico", ObtenerEstimulosEspecificosPorCharacter, TryDeSerial);
		}

		protected override void OnSavingMemory(JsonMemoryNode m_memoria)
		{
			SaveDicc<Dictionary<Guid, DataDeMaxValuePorEstimulosConPartes>, DataDeMaxValuePorEstimulosConPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), MaxValueData>(m_memoria, "MaxValuePorEstimulosConPartes", m_maxValuePorEstimulosRegistradosConPartesFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosConPartes>, DataDeEstimulosConPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular), Data>(m_memoria, "EstimulosConPartes", m_estimulosRegistradosConPartesFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosDePartes>, DataDeEstimulosDePartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular), Data>(m_memoria, "EstimulosDePartes", m_estimulosRegistradosDePartesFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosEnPartes>, DataDeEstimulosEnPartes, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>(m_memoria, "EstimulosEnPartes", m_estimulosRegistradosEnPartesFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosBasicos>, DataDeEstimulosBasicos, (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo), Data>(m_memoria, "EstimulosBasicosRegistro", m_estimulosRegistradosBasicoFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosEspecificosEnPartes>, DataDeEstimulosEspecificosEnPartes, (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano), Data>(m_memoria, "EstimulosEspecificoDePartes", m_estimulosEspecificosRegistradosEnPartesFast, Serial);
			SaveDicc<Dictionary<Guid, DataDeEstimulosEspecificos>, DataDeEstimulosEspecificos, (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo), Data>(m_memoria, "EstimulosEspecifico", m_estimulosEspecificosRegistradosFast, Serial);
		}

		public static void SaveDicc<TDicc, TSet, TKey, TData>(JsonMemoryNode memoria, string DataKey, TDicc dicc, Func<TKey, string> keyStringGetter) where TDicc : IDictionary<Guid, TSet> where TSet : IDictionary<TKey, TData>
		{
			JsonMemoryNode jsonMemoryNode = memoria.FindChildNotNull(DataKey);
			jsonMemoryNode.ResetMemoria();
			foreach (KeyValuePair<Guid, TSet> item in dicc)
			{
				Guid key = item.Key;
				TSet value = item.Value;
				JsonMemoryNode jsonMemoryNode2 = jsonMemoryNode.FindChildNotNull(key.ToString());
				jsonMemoryNode2.ResetMemoria();
				foreach (KeyValuePair<TKey, TData> item2 in value)
				{
					TKey key2 = item2.Key;
					TData value2 = item2.Value;
					string id = keyStringGetter(key2);
					jsonMemoryNode2.AddDataObject(id, value2);
				}
			}
		}

		private static void LoadDic<TSet, TKey, TData>(JsonMemoryNode memoria, string DataKey, Func<Guid, TSet> setGetter, TryGetKeyHandle<TKey> keyGetter) where TSet : IDictionary<TKey, TData> where TData : new()
		{
			TData defaultValue = new TData();
			foreach (JsonMemoryNode child in memoria.FindChildNotNull(DataKey).children)
			{
				Guid arg = Guid.Parse(child.id);
				TSet val = setGetter(arg);
				foreach (KeyValuePair<string, string> datum in child.data)
				{
					if (!keyGetter(datum.Key, out var resultKey))
					{
						Debug.LogWarning("Deserial Failed " + datum.Key);
						continue;
					}
					if (!child.TryFindDataObject(datum.Key, out var value, defaultValue))
					{
						Debug.LogWarning("Deserial Failed " + datum.Value);
						continue;
					}
					TKey key = resultKey;
					if (val.ContainsKey(key))
					{
						TKey key2 = resultKey;
						TData value2 = value;
						val[key2] = value2;
					}
					else
					{
						TKey key3 = resultKey;
						TData value3 = value;
						val.Add(key3, value3);
					}
				}
			}
		}

		private DataDeEstimulosBasicos ObtenerEstimulosBasicosPorCharacter(Guid id)
		{
			if (!m_estimulosRegistradosBasicoFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosBasicos();
				m_estimulosRegistradosBasicoFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) ObtenerValorBasico(ICalculoDeInteracionEstimulante estimulo)
		{
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, estimulo.estimuloBasico.tipo);
		}

		private DataDeEstimulosDePartes ObtenerEstimulosDePartePorCharacter(Guid id)
		{
			if (!m_estimulosRegistradosDePartesFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosDePartes();
				m_estimulosRegistradosDePartesFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) ObtenerValorDeParte(ICalculoDeInteracionEstimulanteDeParteEstimulante estimulo)
		{
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, estimulo.estimuloBasico.tipo, estimulo.estimulanteParte);
		}

		private DataDeMaxValuePorEstimulosConPartes ObtenerMaxValuePorEstimulosConPartesPorCharacter(Guid id)
		{
			if (!m_maxValuePorEstimulosRegistradosConPartesFast.TryGetValue(id, out var value))
			{
				value = new DataDeMaxValuePorEstimulosConPartes();
				m_maxValuePorEstimulosRegistradosConPartesFast.Add(id, value);
			}
			return value;
		}

		private DataDeEstimulosEnPartes ObtenerEstimulosEnPartePorCharacter(Guid id)
		{
			if (!m_estimulosRegistradosEnPartesFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosEnPartes();
				m_estimulosRegistradosEnPartesFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) ObtenerValorEnParte(ICalculoDeInteracionEstimulante estimulo)
		{
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, estimulo.estimuloBasico.tipo, estimulo.PartePrincipalEstimulada(usarInvertido: false));
		}

		private DataDeEstimulosConPartes ObtenerEstimulosConPartesPorCharacter(Guid id)
		{
			if (!m_estimulosRegistradosConPartesFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosConPartes();
				m_estimulosRegistradosConPartesFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) ObtenerValorConPartes(ICalculoDeInteracionEstimulanteDeParteEstimulante estimulo)
		{
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, estimulo.estimuloBasico.tipo, estimulo.PartePrincipalEstimulada(usarInvertido: false), estimulo.estimulanteParte);
		}

		private DataDeEstimulosEspecificosEnPartes ObtenerEstimulosEspecificosEnPartePorCharacter(Guid id)
		{
			if (!m_estimulosEspecificosRegistradosEnPartesFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosEspecificosEnPartes();
				m_estimulosEspecificosRegistradosEnPartesFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) ObtenerValorEspecificoDeParte(ICalculoDeInteracionEstimulanteDeParteEstimulante estimulo)
		{
			ParteDelCuerpoHumano parteDelCuerpoHumano = estimulo.PartePrincipalEstimulada(usarInvertido: false);
			int item = estimulo.estimulanteParte.ObtenerTipoDeEstimulo(estimulo.estimuloBasico.tipoDeEstimulo, parteDelCuerpoHumano, estimulo.tag == "golpe", estimulo.estimuloBasico);
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, item, estimulo.estimuloBasico.tipo, parteDelCuerpoHumano);
		}

		private DataDeEstimulosEspecificos ObtenerEstimulosEspecificosPorCharacter(Guid id)
		{
			if (!m_estimulosEspecificosRegistradosFast.TryGetValue(id, out var value))
			{
				value = new DataDeEstimulosEspecificos();
				m_estimulosEspecificosRegistradosFast.Add(id, value);
			}
			return value;
		}

		private (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) ObtenerValorEspecifico(ICalculoDeInteracionEstimulanteDeParteEstimulante estimulo)
		{
			ParteDelCuerpoHumano estimulada = estimulo.PartePrincipalEstimulada(usarInvertido: false);
			int item = estimulo.estimulanteParte.ObtenerTipoDeEstimulo(estimulo.estimuloBasico.tipoDeEstimulo, estimulada, estimulo.tag == "golpe", estimulo.estimuloBasico);
			return (estimulo.emocion.reaccion, estimulo.estimuloBasico.tipoDeEstimulo, item, estimulo.estimuloBasico.tipo);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) valor)
		{
			return string.Format("EstimuloDeParte[{0},{1},{2},{3}]", (int)valor.Item1, (int)valor.Item2, (int)valor.Item3);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) valor)
		{
			return string.Format("EstimuloEnParteDeParte[{0},{1},{2},{3},{4}]", (int)valor.Item1, (int)valor.Item2, (int)valor.Item3, (int)valor.Item4);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) valor)
		{
			return string.Format("EstimuloEnParte[{0},{1},{2},{3}]", (int)valor.Item1, (int)valor.Item2, (int)valor.Item3);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) valor)
		{
			return string.Format("Estimulo[{0},{1},{2}]", (int)valor.Item1, (int)valor.Item2);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) valor)
		{
			return string.Format("EstimuloEspecificoEnParte[{0},{1},{2},{3},{4}]", (int)valor.Item1, (int)valor.Item2, valor.Item3, (int)valor.Item4);
		}

		public static string Serial((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) valor)
		{
			return string.Format("EstimuloEspecifico[{0},{1},{2},{3}]", (int)valor.Item1, (int)valor.Item2, valor.Item3);
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular) result)
		{
			try
			{
				string arg = data.Replace("EstimuloDeParte", string.Empty);
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>("{" + $"\"data\":{arg}" + "}");
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 4)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[2].ToString(), out var result4))
				{
					return false;
				}
				if (!Enum.TryParse<ParteQuePuedeEstimular>(wrapper.data[3].ToString(), out var result5))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = result4;
				result.Item4 = result5;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteQuePuedeEstimular));
				return false;
			}
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular) result)
		{
			try
			{
				string arg = data.Replace("EstimuloEnParteDeParte", string.Empty);
				string text = $"\"data\":{arg}";
				text = "{" + text + "}";
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>(text);
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 5)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[2].ToString(), out var result4))
				{
					return false;
				}
				if (!Enum.TryParse<ParteDelCuerpoHumano>(wrapper.data[3].ToString(), out var result5))
				{
					return false;
				}
				if (!Enum.TryParse<ParteQuePuedeEstimular>(wrapper.data[4].ToString(), out var result6))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = result4;
				result.Item4 = result5;
				result.Item5 = result6;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular));
				return false;
			}
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano) result)
		{
			try
			{
				string arg = data.Replace("EstimuloEnParte", string.Empty);
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>("{" + $"\"data\":{arg}" + "}");
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 4)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[2].ToString(), out var result4))
				{
					return false;
				}
				if (!Enum.TryParse<ParteDelCuerpoHumano>(wrapper.data[3].ToString(), out var result5))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = result4;
				result.Item4 = result5;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano));
				return false;
			}
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo) result)
		{
			try
			{
				string arg = data.Replace("Estimulo", string.Empty);
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>("{" + $"\"data\":{arg}" + "}");
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 3)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[2].ToString(), out var result4))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = result4;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, DireccionDeEstimulo));
				return false;
			}
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano) result)
		{
			try
			{
				string arg = data.Replace("EstimuloEspecificoEnParte", string.Empty);
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>("{" + $"\"data\":{arg}" + "}");
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 5)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				int item = wrapper.data[2];
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[3].ToString(), out var result4))
				{
					return false;
				}
				if (!Enum.TryParse<ParteDelCuerpoHumano>(wrapper.data[4].ToString(), out var result5))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = item;
				result.Item4 = result4;
				result.Item5 = result5;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo, ParteDelCuerpoHumano));
				return false;
			}
		}

		public static bool TryDeSerial(string data, out (ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo) result)
		{
			try
			{
				string arg = data.Replace("EstimuloEspecifico", string.Empty);
				Wrapper wrapper = JsonUtility.FromJson<Wrapper>("{" + $"\"data\":{arg}" + "}");
				if (wrapper == null || wrapper.data.Length == 0 || wrapper.data.Length < 4)
				{
					result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo));
					return false;
				}
				result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo));
				if (!Enum.TryParse<ReaccionHumana>(wrapper.data[0].ToString(), out var result2))
				{
					return false;
				}
				if (!Enum.TryParse<TipoDeEstimulo>(wrapper.data[1].ToString(), out var result3))
				{
					return false;
				}
				int item = wrapper.data[2];
				if (!Enum.TryParse<DireccionDeEstimulo>(wrapper.data[3].ToString(), out var result4))
				{
					return false;
				}
				result.Item1 = result2;
				result.Item2 = result3;
				result.Item3 = item;
				result.Item4 = result4;
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = default((ReaccionHumana, TipoDeEstimulo, int, DireccionDeEstimulo));
				return false;
			}
		}

		private void M_emos_updatedEmociones(EmocionesFemeninas obj)
		{
			if (obj.placer.currentFrameIsValueAtMax)
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(this, "Orgasmos", MainChar.current.ID_Unico.ToString());
			}
			if (obj.rage.currentFrameIsValueAtMax)
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(this, "Enfurecidas", MainChar.current.ID_Unico.ToString());
			}
			if (obj.dolor.currentFrameIsValueAtMax)
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(this, "Desmayos", MainChar.current.ID_Unico.ToString());
			}
			if (obj.decepcion.currentFrameIsValueAtMax)
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(this, "Decepciones", MainChar.current.ID_Unico.ToString());
			}
		}
	}
}
