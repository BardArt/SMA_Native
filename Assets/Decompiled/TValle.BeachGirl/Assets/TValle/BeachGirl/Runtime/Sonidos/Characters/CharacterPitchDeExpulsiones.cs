using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Globales;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Sonidos.Characters
{
	public class CharacterPitchDeExpulsiones : CustomMonobehaviour
	{
		[SerializeField]
		private ModificableDeFloat m_modificableNasal = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableVocal = new ModificableDeFloat(1f);

		private ForcedUpdateId m_updateNasalID;

		private ForcedUpdateId m_updateVocalID;

		public int flagCambiarExpresionesSonidosIndex = -1;

		[ReadOnlyUI]
		[SerializeField]
		private float m_pitchDeVocal = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_pitchDeNazal = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private int m_expresionesSonidosIndex = -1;

		public ModificableDeFloat modificableNasal => m_modificableNasal;

		public ModificableDeFloat modificableVocal => m_modificableVocal;

		public float pitchDeVocal
		{
			get
			{
				if (m_updateVocalID.IsCurrent())
				{
					return m_pitchDeVocal;
				}
				m_updateVocalID = ForcedUpdateId.current;
				m_pitchDeVocal = m_modificableVocal.ModificarValor(1f);
				return m_pitchDeVocal;
			}
		}

		public float pitchDeNazal
		{
			get
			{
				if (m_updateNasalID.IsCurrent())
				{
					return m_pitchDeNazal;
				}
				m_updateNasalID = ForcedUpdateId.current;
				m_pitchDeNazal = m_modificableNasal.ModificarValor(1f);
				return m_pitchDeNazal;
			}
		}

		public int cantidadDeExpresionesConSonidos => Singleton<MapasDeSonidosDeExpresionesVerbalesSexuales>.instance.mapas.Count;

		public int expresionesSonidosIndex => m_expresionesSonidosIndex;

		public void ActualizarExpresionesSonidosIndex()
		{
			if (flagCambiarExpresionesSonidosIndex < 0)
			{
				return;
			}
			try
			{
				m_expresionesSonidosIndex = Mathf.Clamp(flagCambiarExpresionesSonidosIndex, 0, cantidadDeExpresionesConSonidos - 1);
			}
			finally
			{
				flagCambiarExpresionesSonidosIndex = -1;
			}
		}
	}
}
