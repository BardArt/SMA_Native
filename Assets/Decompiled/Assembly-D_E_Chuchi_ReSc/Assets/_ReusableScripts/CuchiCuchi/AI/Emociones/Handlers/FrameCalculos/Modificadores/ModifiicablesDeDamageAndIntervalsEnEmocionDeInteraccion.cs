using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores
{
	[RequireComponent(typeof(Emocion))]
	public class ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion : CustomMonobehaviour
	{
		[Serializable]
		public struct ModificablesMix
		{
			public ModificablesAdvanced advanced;

			public ModificablesTradicional tradicional;
		}

		[Serializable]
		public class ModificablesAdvanced
		{
			public InterationReceivedType interationReceivedType;

			public TriggeringBodyPart fromPart;

			public SensitiveBodyPart toPart;

			private ModificableDeFloat m_interPositionMinMaxModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interPositionMinModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interPositionMaxModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interExpandModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_gainModificable = new ModificableDeFloat(1f);

			public ModificableDeFloat interPositionMinMaxModificable => m_interPositionMinMaxModificable;

			public ModificableDeFloat interPositionMinModificable => m_interPositionMinModificable;

			public ModificableDeFloat interPositionMaxModificable => m_interPositionMaxModificable;

			public ModificableDeFloat interExpandModificable => m_interExpandModificable;

			public ModificableDeFloat gainModificable => m_gainModificable;

			public ModificablesAdvanced(InterationReceivedType interationReceivedType, TriggeringBodyPart fromPart, SensitiveBodyPart toPart)
			{
				this.interationReceivedType = interationReceivedType;
				this.fromPart = fromPart;
				this.toPart = toPart;
			}
		}

		[Serializable]
		public class ModificablesTradicional
		{
			public TipoDeEstimulo tipoDeEstimulo;

			public ParteDelCuerpoHumano parteDelCuerpoHumano;

			public ParteQuePuedeEstimular parteQuePuedeEstimular;

			public DireccionDeEstimulo direccionDeEstimulo;

			private ModificableDeFloat m_interPositionMinMaxModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interPositionMinModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interPositionMaxModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_interExpandModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_gainModificable = new ModificableDeFloat(1f);

			public ModificableDeFloat interPositionMinMaxModificable => m_interPositionMinMaxModificable;

			public ModificableDeFloat interPositionMinModificable => m_interPositionMinModificable;

			public ModificableDeFloat interPositionMaxModificable => m_interPositionMaxModificable;

			public ModificableDeFloat interExpandModificable => m_interExpandModificable;

			public ModificableDeFloat gainModificable => m_gainModificable;

			public ModificablesTradicional(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
			{
				this.tipoDeEstimulo = tipoDeEstimulo;
				this.parteDelCuerpoHumano = parteDelCuerpoHumano;
				this.parteQuePuedeEstimular = parteQuePuedeEstimular;
				this.direccionDeEstimulo = direccionDeEstimulo;
			}
		}

		private Emocion m_Emocion;

		private Dictionary<(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo), ModificablesTradicional> m_modificables = new Dictionary<(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo), ModificablesTradicional>();

		[SerializeField]
		private List<ModificablesTradicional> m_modificablesDEBUG = new List<ModificablesTradicional>();

		private Dictionary<(InterationReceivedType, SensitiveBodyPart, TriggeringBodyPart), ModificablesAdvanced> m_modificablesV2 = new Dictionary<(InterationReceivedType, SensitiveBodyPart, TriggeringBodyPart), ModificablesAdvanced>();

		[SerializeField]
		private List<ModificablesAdvanced> m_modificablesV2DEBUG = new List<ModificablesAdvanced>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Emocion = GetComponent<Emocion>();
		}

		public ModificablesMix GetModificador(InteracionEstimulanteBasica estimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, bool esGolpe = false, SensitiveFemaleHoleType? siParteDelCuerpoHumanoEsHole = null)
		{
			GenericParser(out var interationReceivedType, out var sensitiveBodyPart, out var triggeringBodyPart, estimulo, parteDelCuerpoHumano, estimulante, esGolpe, siParteDelCuerpoHumanoEsHole);
			return new ModificablesMix
			{
				advanced = GetModificadorAdvanced(interationReceivedType, triggeringBodyPart, sensitiveBodyPart),
				tradicional = GetModificadorTradicional(estimulo.tipoDeEstimulo, parteDelCuerpoHumano, estimulante, estimulo.tipo)
			};
		}

		public static void CoitalRecibidaParser(ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, SensitiveFemaleHoleType holeTipo, out InterationReceivedType interationReceivedType, out SensitiveBodyPart sensitiveBodyPart, out TriggeringBodyPart triggeringBodyPart)
		{
			InteraccionesEnScena.CoitalRecibidaParser(parteDelCuerpoHumano, estimulante, holeTipo, out interationReceivedType, out sensitiveBodyPart, out triggeringBodyPart);
		}

		public static void GenericParser(out InterationReceivedType interationReceivedType, out SensitiveBodyPart sensitiveBodyPart, out TriggeringBodyPart triggeringBodyPart, InteracionEstimulanteBasica estimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, bool esGolpe = false, SensitiveFemaleHoleType? siParteDelCuerpoHumanoEsHole = null)
		{
			InteraccionesEnScena.GenericParser(estimulo, parteDelCuerpoHumano, estimulante, esGolpe, siParteDelCuerpoHumanoEsHole, out interationReceivedType, out sensitiveBodyPart, out triggeringBodyPart);
		}

		public ModificablesAdvanced GetModificadorAdvanced(InterationReceivedType interationReceivedType, TriggeringBodyPart fromPart, SensitiveBodyPart toPart)
		{
			(InterationReceivedType, SensitiveBodyPart, TriggeringBodyPart) key = (interationReceivedType, toPart, fromPart);
			if (!m_modificablesV2.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public ModificablesAdvanced GetModificadorAdvanced(InteracionEstimulanteBasica estimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular estimulante, bool esGolpe = false, SensitiveFemaleHoleType? siParteDelCuerpoHumanoEsHole = null)
		{
			GenericParser(out var interationReceivedType, out var sensitiveBodyPart, out var triggeringBodyPart, estimulo, parteDelCuerpoHumano, estimulante, esGolpe, siParteDelCuerpoHumanoEsHole);
			(InterationReceivedType, SensitiveBodyPart, TriggeringBodyPart) key = (interationReceivedType, sensitiveBodyPart, triggeringBodyPart);
			if (!m_modificablesV2.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public ModificablesAdvanced GetModificadorAdvancedNotNull(InterationReceivedType interationReceivedType, TriggeringBodyPart fromPart, SensitiveBodyPart toPart)
		{
			(InterationReceivedType, SensitiveBodyPart, TriggeringBodyPart) key = (interationReceivedType, toPart, fromPart);
			if (!m_modificablesV2.TryGetValue(key, out var value))
			{
				value = new ModificablesAdvanced(interationReceivedType, fromPart, toPart);
				m_modificablesV2.Add(key, value);
			}
			return value;
		}

		public ModificablesTradicional GetModificadorTradicional(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular? parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
		{
			(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo) key = (tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular.HasValue ? parteQuePuedeEstimular.Value : ParteQuePuedeEstimular.None, direccionDeEstimulo);
			if (!m_modificables.TryGetValue(key, out var value))
			{
				return null;
			}
			return value;
		}

		public ModificablesTradicional GetModificadorTradicionalNotNull(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteDelCuerpoHumano, ParteQuePuedeEstimular? parteQuePuedeEstimular, DireccionDeEstimulo direccionDeEstimulo)
		{
			(TipoDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, DireccionDeEstimulo) key = (tipoDeEstimulo, parteDelCuerpoHumano, parteQuePuedeEstimular.HasValue ? parteQuePuedeEstimular.Value : ParteQuePuedeEstimular.None, direccionDeEstimulo);
			if (!m_modificables.TryGetValue(key, out var value))
			{
				value = new ModificablesTradicional(tipoDeEstimulo, parteDelCuerpoHumano, key.Item3, direccionDeEstimulo);
				m_modificables.Add(key, value);
			}
			return value;
		}
	}
}
