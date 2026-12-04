using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos
{
	[Serializable]
	public class EstimuloPorDesvestir : InteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataDesvestir
		{
			public string piezasIDPrincipal;

			public bool parcial;

			[SerializeField]
			private List<string> m_PiezasID;

			public List<string> PiezasID
			{
				get
				{
					if (m_PiezasID == null)
					{
						m_PiezasID = new List<string>();
					}
					return m_PiezasID;
				}
			}
		}

		[SerializeField]
		private DataDesvestir m_DataDesvestir;

		private HashSetList<int> m_temp = new HashSetList<int>();

		[Obsolete("Se unificaron los mapas", true)]
		public RopaTipoDeSingleton tipoDeMapaDeRopa;

		public string PiezasIDPrincipal => m_DataDesvestir.piezasIDPrincipal;

		public IReadOnlyList<string> PiezasID => m_DataDesvestir.PiezasID;

		public bool parcial
		{
			get
			{
				return m_DataDesvestir.parcial;
			}
			set
			{
				m_DataDesvestir.parcial = value;
			}
		}

		public void AddPieza(string ID, RopaCubre piezaCubirendo, Sexo sexo)
		{
			addPieza(ID, piezaCubirendo, sexo);
		}

		private void addPieza(string ID, RopaCubre piezaCubirendo, Sexo sexo)
		{
			try
			{
				if (piezaCubirendo == RopaCubre.None)
				{
					IRopaParaAvatar ropaParaAvatar = ObtenerMapaDeRopa();
					if (ropaParaAvatar == null)
					{
						Debug.LogWarning("fallo adicion de pieza con id " + ID, base.estimulado);
						Debug.LogException(new InvalidOperationException());
						return;
					}
					MapaDeRopa.RopaData ropaData = ropaParaAvatar.ObtenerData(ID);
					if (ropaData == null)
					{
						Debug.LogError("pieza id " + ID + " no tiene data", base.estimulado);
						return;
					}
					if (piezaCubirendo != RopaCubre.None)
					{
						piezaCubirendo = ropaData.cubreFlag.ObtenerLaDeMenorPrioridad(sexo);
					}
				}
				if (string.IsNullOrWhiteSpace(ID))
				{
					Debug.LogWarning("fallo adicion de pieza con id " + ID, base.estimulado);
					Debug.LogException(new InvalidOperationException());
					return;
				}
				if (piezaCubirendo != RopaCubre.None)
				{
					piezaCubirendo.FlagsToCollectionDeParteDelCuerpoHumano(m_temp);
				}
				if (m_temp.Count == 0)
				{
					m_temp.Add(0);
				}
				for (int i = 0; i < m_temp.Count; i++)
				{
					AddParteEstimulada((ParteDelCuerpoHumano)m_temp[i]);
				}
				int item = (int)PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor);
				if (m_temp.Contains(item))
				{
					m_DataDesvestir.piezasIDPrincipal = ID;
					m_DataDesvestir.PiezasID.Add(ID);
				}
			}
			finally
			{
				m_temp.Clear();
				if (string.IsNullOrWhiteSpace(m_DataDesvestir.piezasIDPrincipal))
				{
					throw new InvalidOperationException();
				}
			}
		}

		[Obsolete("usar AddPiezas", true)]
		public void AddPartes(IList<ParteDelCuerpoHumano> partes)
		{
			for (int i = 0; i < partes.Count; i++)
			{
				base.partAdder(partes[i]);
			}
		}

		[Obsolete("usar AddPiezas", true)]
		public void AddParte(ParteDelCuerpoHumano parte)
		{
			base.partAdder(parte);
		}

		[Obsolete("", true)]
		public void ActualizarPartePrincipal()
		{
		}

		public override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloPorDesvestir estimuloPorDesvestir)
			{
				if (!convinarPartesEstimuladas)
				{
					estimuloPorDesvestir.m_DataDesvestir.PiezasID.Clear();
				}
				estimuloPorDesvestir.m_DataDesvestir.PiezasID.AddRange(m_DataDesvestir.PiezasID);
				estimuloPorDesvestir.m_DataDesvestir.piezasIDPrincipal = m_DataDesvestir.piezasIDPrincipal;
				estimuloPorDesvestir.m_DataDesvestir.parcial = m_DataDesvestir.parcial;
			}
		}

		public override void Clear()
		{
			base.Clear();
			m_DataDesvestir.PiezasID.Clear();
			m_DataDesvestir.piezasIDPrincipal = string.Empty;
			m_DataDesvestir.parcial = false;
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloPorDesvestir))
			{
				return false;
			}
			return true;
		}

		public IRopaParaAvatar ObtenerMapaDeRopa()
		{
			return AsyncSingleton<RopaParaAvatarUnificado>.instance ?? throw new ArgumentNullException("instance", "instance de RopaParaAvatar singleton es null reference.");
		}

		[Obsolete("re hacer")]
		public void ObtenerData(List<MapaDeRopa.RopaData> result)
		{
			for (int i = 0; i < m_DataDesvestir.PiezasID.Count; i++)
			{
				result.Add(ObtenerMapaDeRopa()?.ObtenerData(m_DataDesvestir.PiezasID[i]));
			}
		}
	}
}
