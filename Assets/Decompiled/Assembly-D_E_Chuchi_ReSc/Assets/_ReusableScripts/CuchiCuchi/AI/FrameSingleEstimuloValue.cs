using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Serializable]
	[Obsolete]
	public class FrameSingleEstimuloValue : FrameStimuloValue<EstimuloTipo>
	{
		private EstimuloTactilData m_data = EstimuloTactilData.nuevaInstancia;

		private EstimuloDataEdicionDirecta m_dataInter;

		private PartesHumanasParaAi maxPArt;

		public static FrameSingleEstimuloValue nuevaInstancia => new FrameSingleEstimuloValue();

		private EstimuloDataEdicionDirecta data
		{
			get
			{
				if (m_dataInter == null)
				{
					m_dataInter = m_data;
				}
				return m_dataInter;
			}
		}

		private FrameSingleEstimuloValue()
		{
			m_dataInter = m_data;
		}

		public void DisminuirDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, float mod = 1f)
		{
			data.estimulo -= sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
		}

		public void AcumularDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, float mod = 1f)
		{
			maxPArt = sessionParaCargar.maximaParteEstimuladaAlFinalizar;
			data.estimulo += sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = sessionParaCargar.tipos;
		}

		public void AcumularDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, EstimuloTipo estimuloTipo, float mod = 1f)
		{
			maxPArt = sessionParaCargar.maximaParteEstimuladaAlFinalizar;
			data.estimulo += sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = estimuloTipo;
		}

		public void AcumularDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, PartesHumanasParaAi parte, float mod = 1f)
		{
			maxPArt = parte;
			data.estimulo += sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = sessionParaCargar.tipos;
		}

		public void AcumularDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, EstimuloTipo estimuloTipo, PartesHumanasParaAi parte, float mod = 1f)
		{
			maxPArt = parte;
			data.estimulo += sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = estimuloTipo;
		}

		public void CargarDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, float mod = 1f)
		{
			maxPArt = sessionParaCargar.maximaParteEstimuladaAlFinalizar;
			data.estimulo = sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = sessionParaCargar.tipos;
		}

		public void CargarDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, EstimuloTipo estimuloTipo, float mod = 1f)
		{
			maxPArt = sessionParaCargar.maximaParteEstimuladaAlFinalizar;
			data.estimulo = sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = estimuloTipo;
		}

		public void CargarDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, PartesHumanasParaAi parte, float mod = 1f)
		{
			maxPArt = parte;
			data.estimulo = sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = sessionParaCargar.tipos;
		}

		public void CargarDesdeUnaSession(Emocion.SessionDeEstimulo sessionParaCargar, EstimuloTipo estimuloTipo, PartesHumanasParaAi parte, float mod = 1f)
		{
			maxPArt = parte;
			data.estimulo = sessionParaCargar.sumaDeTodosLosEstimulosEnFrames * mod;
			data.tipo = estimuloTipo;
		}

		public override void AcumularSession(Emocion.SessionDeEstimulo session)
		{
			AcumularSessionDeTipo(ref m_data, session);
		}

		public override void Clear()
		{
			maxPArt = PartesHumanasParaAi.cuerpo;
			m_data.Clear();
		}

		public override EstimuloTipo GetMaxEnum()
		{
			return m_data.tipo;
		}

		public override EstimuloTactilData GetMaxEstimuloData()
		{
			return m_data;
		}

		public override PartesHumanasParaAi GetMaxEstimuloParte()
		{
			return maxPArt;
		}

		protected override float total()
		{
			return m_data.estimulo;
		}
	}
}
