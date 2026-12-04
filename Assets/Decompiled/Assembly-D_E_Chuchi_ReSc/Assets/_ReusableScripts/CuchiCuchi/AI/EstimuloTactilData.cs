using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public class EstimuloTactilData : EstimuloDataEdicionDirecta
	{
		[SerializeField]
		private Component m_objetoQueHaceElEstimulo;

		[SerializeField]
		private Component m_objetoSiendoEstimulado;

		[SerializeField]
		private float m_estimulo;

		[SerializeField]
		private bool m_posicionDefinida;

		[SerializeField]
		private Vector3 m_posicionDeObjetoEstimulante;

		[SerializeField]
		private bool m_normalDefinida;

		[SerializeField]
		private Vector3 m_normalDelEstimulo;

		[SerializeField]
		private EstimuloTipo m_tipo;

		[SerializeField]
		private EstimuloTipo2 m_tipo2;

		[SerializeField]
		private Side m_side;

		[SerializeField]
		private SpotScore m_umbralSpotScore;

		[SerializeField]
		private List<ParteDelCuerpoHumano> m_parts = new List<ParteDelCuerpoHumano>();

		private HashSet<int> m_partsSet = new HashSet<int>();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_cleared = true;

		public static EstimuloTactilData nuevaInstancia => new EstimuloTactilData();

		public Component objetoQueHaceElEstimulo => m_objetoQueHaceElEstimulo;

		public Component objetoSiendoEstimulado => m_objetoSiendoEstimulado;

		public float estimulo => m_estimulo;

		public bool posicionDefinida => m_posicionDefinida;

		public Vector3 posicionDeObjetoEstimulante => m_posicionDeObjetoEstimulante;

		public bool normalDefinida => m_normalDefinida;

		public Vector3 normalDelEstimulo => m_normalDelEstimulo;

		public EstimuloTipo tipo => m_tipo;

		public EstimuloTipo2 tipo2 => m_tipo2;

		public Side side => m_side;

		public SpotScore umbralSpotScore => m_umbralSpotScore;

		public List<ParteDelCuerpoHumano> parts => m_parts;

		public HashSet<int> partsSet => m_partsSet;

		float EstimuloDataEdicionDirecta.estimulo
		{
			get
			{
				return m_estimulo;
			}
			set
			{
				m_estimulo = value;
			}
		}

		EstimuloTipo EstimuloDataEdicionDirecta.tipo
		{
			get
			{
				return m_tipo;
			}
			set
			{
				m_tipo = value;
			}
		}

		private EstimuloTactilData()
		{
		}

		public void PoblarSinSource(float esti, EstimuloTipo t, SpotScore sScore)
		{
			m_estimulo = esti;
			m_tipo = t;
			m_umbralSpotScore = sScore;
			onPoblado();
		}

		public void PoblarSinSource(float esti, EstimuloTipo t, EstimuloTipo2 t2, SpotScore sScore)
		{
			m_tipo2 = t2;
			PoblarSinSource(esti, t, sScore);
		}

		public void PoblarSinSource(float esti, EstimuloTipo t, SpotScore sScore, Side s)
		{
			m_side = s;
			PoblarSinSource(esti, t, sScore);
		}

		private void onPoblado()
		{
			if (!m_cleared)
			{
				throw new InvalidOperationException("EstimuloData fue poblado sin haber sido limpiado");
			}
			m_cleared = false;
		}

		public void SobreEscribirDesde(ref EstimuloTactilData destino, float? esti, EstimuloTipo? t, EstimuloTipo2? t2, SpotScore? sScore)
		{
			Copia(ref destino);
			if (esti.HasValue)
			{
				destino.m_estimulo = esti.Value;
			}
			if (t.HasValue)
			{
				destino.m_tipo = t.Value;
			}
			if (t2.HasValue)
			{
				destino.m_tipo2 = t2.Value;
			}
			if (sScore.HasValue)
			{
				destino.m_umbralSpotScore = sScore.Value;
			}
			destino.onPoblado();
		}

		public EstimuloTactilData SobreEscribir(float? esti, EstimuloTipo? t, EstimuloTipo2? t2, SpotScore? sScore)
		{
			EstimuloTactilData destino = null;
			SobreEscribirDesde(ref destino, esti, t, t2, sScore);
			return destino;
		}

		public void SetPosicionObjetoEstimulante(Vector3 posicion)
		{
			m_posicionDefinida = true;
			m_posicionDeObjetoEstimulante = posicion;
		}

		public void SetNormalEstimulo(Vector3 normal)
		{
			m_normalDefinida = true;
			m_normalDelEstimulo = normal;
		}

		public void Poblar(InteracionEstimulanteBasica source, float esti, EstimuloTipo t, SpotScore sScore)
		{
			m_estimulo = esti;
			m_tipo = t;
			m_umbralSpotScore = sScore;
			OnPoblado(source);
		}

		public void Poblar(InteracionEstimulanteBasica source, float esti, EstimuloTipo t, EstimuloTipo2 t2, SpotScore sScore)
		{
			m_tipo2 = t2;
			Poblar(source, esti, t, sScore);
		}

		public void Poblar(InteracionEstimulanteBasica source, float esti, EstimuloTipo t, SpotScore sScore, Side s)
		{
			m_side = s;
			Poblar(source, esti, t, sScore);
		}

		protected virtual void OnPoblado(InteracionEstimulanteBasica source)
		{
			m_objetoQueHaceElEstimulo = source.estimulante;
			m_objetoSiendoEstimulado = source.estimulado;
			CalcularBodyPart(source);
			onPoblado();
		}

		public void CalcularBodyPart(InteracionEstimulanteBasica toq)
		{
			AddPArtes(toq);
		}

		private void AddPArtes(InteracionEstimulanteBasica toq)
		{
			for (int i = 0; i < toq.CantidadDePartes; i++)
			{
				ParteDelCuerpoHumano item = toq.ObtenerParteEn(i);
				if (m_partsSet.Add((int)item))
				{
					m_parts.Add(item);
				}
			}
		}

		public void Clear()
		{
			m_objetoQueHaceElEstimulo = null;
			m_objetoSiendoEstimulado = null;
			m_cleared = true;
			if (m_parts != null)
			{
				m_parts.Clear();
			}
			if (m_partsSet != null)
			{
				m_partsSet.Clear();
			}
			m_estimulo = 0f;
			m_posicionDefinida = false;
			m_normalDefinida = false;
			m_posicionDeObjetoEstimulante = Vector3.zero;
			m_normalDelEstimulo = Vector3.zero;
			m_tipo = EstimuloTipo.noDefinido;
			m_side = Side.none;
			m_tipo2 = EstimuloTipo2.noDefinido;
			m_umbralSpotScore = SpotScore.fuera;
		}

		public void Copia(ref EstimuloTactilData destino)
		{
			if (destino == null)
			{
				destino = Copia();
				return;
			}
			destino.m_objetoQueHaceElEstimulo = m_objetoQueHaceElEstimulo;
			destino.m_objetoSiendoEstimulado = m_objetoSiendoEstimulado;
			destino.m_cleared = true;
			destino.m_estimulo = m_estimulo;
			destino.m_posicionDefinida = m_posicionDefinida;
			destino.m_normalDefinida = m_normalDefinida;
			destino.m_posicionDeObjetoEstimulante = m_posicionDeObjetoEstimulante;
			destino.m_normalDelEstimulo = m_normalDelEstimulo;
			destino.m_tipo = m_tipo;
			destino.m_side = m_side;
			destino.m_tipo2 = m_tipo2;
			destino.m_umbralSpotScore = m_umbralSpotScore;
			destino.m_parts.Clear();
			destino.m_partsSet.Clear();
			for (int i = 0; i < m_parts.Count; i++)
			{
				ParteDelCuerpoHumano item = m_parts[i];
				if (destino.m_partsSet.Add((int)item))
				{
					destino.m_parts.Add(item);
				}
			}
		}

		public EstimuloTactilData Copia()
		{
			EstimuloTactilData estimuloTactilData = (EstimuloTactilData)MemberwiseClone();
			estimuloTactilData.m_cleared = true;
			estimuloTactilData.m_parts = new List<ParteDelCuerpoHumano>();
			estimuloTactilData.m_partsSet = new HashSet<int>();
			for (int i = 0; i < m_parts.Count; i++)
			{
				ParteDelCuerpoHumano item = m_parts[i];
				if (estimuloTactilData.m_partsSet.Add((int)item))
				{
					estimuloTactilData.m_parts.Add(item);
				}
			}
			return estimuloTactilData;
		}
	}
}
