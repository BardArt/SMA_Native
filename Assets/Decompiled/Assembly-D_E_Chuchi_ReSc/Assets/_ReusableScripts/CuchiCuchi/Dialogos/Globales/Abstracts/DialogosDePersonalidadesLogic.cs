using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts
{
	[Serializable]
	public class DialogosDePersonalidadesLogic
	{
		public interface IDialogos
		{
			bool debugPrintElapse { get; }

			DiccionaryEnum<PersonalidadRasgo, DialogosDeRasgo> diccRasgoADialogoDePersonalidad { get; }

			Dictionary<IHolderDeCollecionDeDialogoInfo, IEnvolturaCondicionalDeHolders> diccDialogoDePersonalidadAEnvolturaCondicional { get; }

			SimplePoolDeClearables<ScoreDeDialogo> poolDeScoreDeEnvoltura { get; }

			Comparison<ScoreDeDialogo> comparison { get; }
		}

		public class ScoreDeDialogo : IClearable
		{
			public IHolderDeCollecionDeDialogoInfo holderDeDialogos;

			public DialogoInfo dialogo;

			public double score;

			public void Clear()
			{
				dialogo = null;
				holderDeDialogos = null;
				score = 0.0;
			}
		}

		[Serializable]
		public class DialogosDeRasgo
		{
			public PersonalidadRasgo rasgo;

			public List<IHolderDeCollecionDeDialogoInfo> dialogos;
		}

		private IDialogos m_Owner;

		protected HashSet<IHolderDeCollecionDeDialogoInfo> m_temp3EnvolturasHast = new HashSet<IHolderDeCollecionDeDialogoInfo>();

		protected List<ScoreDeDialogo> m_tempEnvolturas = new List<ScoreDeDialogo>();

		protected List<ScoreDeDialogo> m_tempEnvolturas2 = new List<ScoreDeDialogo>();

		protected List<ScoreDeDialogo> m_temp = new List<ScoreDeDialogo>();

		protected List<ScoreDeDialogo> m_temp3 = new List<ScoreDeDialogo>();

		protected HashSet<DialogoInfo> m_temp4 = new HashSet<DialogoInfo>();

		public void Init(IDialogos owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_Owner = owner;
		}

		public void Obtener(IList<DialogoInfo> resultado, PersonalidadDinamica personalidad, Localizacion cultura, object argParaCalcular = null, DialogoInfo last = null, CalculadorDePuntajeDeEnvoltura calculadorDePuntaje = null)
		{
			_ = m_Owner.debugPrintElapse;
			if (cultura == Localizacion.None)
			{
				throw new InvalidOperationException();
			}
			try
			{
				for (int i = 0; i < personalidad.Count; i++)
				{
					PersonalidadDinamica.Par par = personalidad[i];
					if (m_Owner.diccRasgoADialogoDePersonalidad.TryGetValue(par.rasgo, out var value))
					{
						float puntage = par.puntage;
						Buscar(puntage, m_tempEnvolturas, par.rasgo, value.dialogos, m_temp3EnvolturasHast);
						m_tempEnvolturas2.AddRange(m_tempEnvolturas);
						m_tempEnvolturas.Clear();
					}
				}
				if (m_tempEnvolturas2.Count == 0)
				{
					return;
				}
				bool flag = calculadorDePuntaje == null;
				for (int j = 0; j < m_tempEnvolturas2.Count; j++)
				{
					ScoreDeDialogo scoreDeDialogo = m_tempEnvolturas2[j];
					if (!(scoreDeDialogo.score <= 0.0))
					{
						IEnvolturaCondicionalDeHolders envolturaCondicionalDeHolders = m_Owner.diccDialogoDePersonalidadAEnvolturaCondicional[scoreDeDialogo.holderDeDialogos];
						if (!flag)
						{
							scoreDeDialogo.score *= calculadorDePuntaje(envolturaCondicionalDeHolders);
						}
						if (envolturaCondicionalDeHolders is IDialogosDePersonalidadesPuntajeCalculador dialogosDePersonalidadesPuntajeCalculador)
						{
							scoreDeDialogo.score *= dialogosDePersonalidadesPuntajeCalculador.Calcular(argParaCalcular);
						}
						scoreDeDialogo.score = scoreDeDialogo.score.Random(0.25f);
						if (scoreDeDialogo.score > 0.0)
						{
							m_temp.Add(scoreDeDialogo);
						}
					}
				}
				for (int k = 0; k < m_temp.Count; k++)
				{
					ScoreDeDialogo scoreDeDialogo2 = m_temp[k];
					int cantidadDeListasDeDialogos = scoreDeDialogo2.holderDeDialogos.cantidadDeListasDeDialogos;
					if (cantidadDeListasDeDialogos <= 0)
					{
						continue;
					}
					int cantidadDeDialogosInfo = scoreDeDialogo2.holderDeDialogos.cantidadDeDialogosInfo;
					if (cantidadDeDialogosInfo <= 0)
					{
						continue;
					}
					int num = Mathf.CeilToInt((float)cantidadDeDialogosInfo / (float)cantidadDeListasDeDialogos);
					if (num == 0)
					{
						throw new InvalidOperationException();
					}
					DialogoInfo dialogoInfo = ((cantidadDeDialogosInfo > 1) ? last : null);
					for (int l = 0; l < num; l++)
					{
						DialogoInfo dialogoInfo2 = scoreDeDialogo2.holderDeDialogos.ObtenerDialogo(cultura, dialogoInfo);
						if (!m_temp4.Contains(dialogoInfo2) && dialogoInfo2 != null && dialogoInfo2 != dialogoInfo)
						{
							ScoreDeDialogo item;
							if (scoreDeDialogo2.dialogo == null)
							{
								scoreDeDialogo2.dialogo = dialogoInfo2;
								scoreDeDialogo2.score *= scoreDeDialogo2.dialogo.chance;
								item = scoreDeDialogo2;
							}
							else
							{
								ScoreDeDialogo item2 = m_Owner.poolDeScoreDeEnvoltura.GetItem();
								item2.dialogo = dialogoInfo2;
								item2.score = (double)item2.dialogo.chance * scoreDeDialogo2.score;
								item2.holderDeDialogos = scoreDeDialogo2.holderDeDialogos;
								item = item2;
							}
							m_temp3.Add(item);
						}
					}
				}
				m_temp3.Sort(m_Owner.comparison);
				for (int m = 0; m < m_temp3.Count; m++)
				{
					ScoreDeDialogo scoreDeDialogo3 = m_temp3[m];
					if (scoreDeDialogo3.dialogo != null && !resultado.Contains(scoreDeDialogo3.dialogo))
					{
						resultado.Add(scoreDeDialogo3.dialogo);
					}
				}
			}
			finally
			{
				for (int n = 0; n < m_tempEnvolturas2.Count; n++)
				{
					m_Owner.poolDeScoreDeEnvoltura.ReturnItem(m_tempEnvolturas2[n]);
				}
				for (int num2 = 0; num2 < m_temp3.Count; num2++)
				{
					m_Owner.poolDeScoreDeEnvoltura.ReturnItem(m_temp3[num2]);
				}
				m_temp.Clear();
				m_tempEnvolturas2.Clear();
				m_tempEnvolturas.Clear();
				m_temp3EnvolturasHast.Clear();
				m_temp3.Clear();
				m_temp4.Clear();
			}
			_ = m_Owner.debugPrintElapse;
		}

		protected void Buscar(float puntajeDeRasgo, IList<ScoreDeDialogo> resultado, PersonalidadRasgo rasgo, IList<IHolderDeCollecionDeDialogoInfo> grupos, HashSet<IHolderDeCollecionDeDialogoInfo> añadidos)
		{
			bool alderecho = UnityEngine.Random.value >= 0.5f;
			int vueltas = 1;
			if (UnityEngine.Random.value >= 0.95f)
			{
				grupos.Shuffle();
			}
			Buscar(ref alderecho, puntajeDeRasgo, resultado, rasgo, grupos, añadidos, ref vueltas);
		}

		protected void Buscar(ref bool alderecho, float puntajeDeRasgo, IList<ScoreDeDialogo> resultado, PersonalidadRasgo rasgo, IList<IHolderDeCollecionDeDialogoInfo> grupos, HashSet<IHolderDeCollecionDeDialogoInfo> añadidos, ref int vueltas)
		{
			if (alderecho)
			{
				for (int i = 0; i < grupos.Count; i++)
				{
					IHolderDeCollecionDeDialogoInfo holderDeCollecionDeDialogoInfo = grupos[i];
					if (!añadidos.Contains(holderDeCollecionDeDialogoInfo) && holderDeCollecionDeDialogoInfo.Proc(rasgo, puntajeDeRasgo, out var score))
					{
						añadidos.Add(holderDeCollecionDeDialogoInfo);
						ScoreDeDialogo item = m_Owner.poolDeScoreDeEnvoltura.GetItem();
						item.holderDeDialogos = holderDeCollecionDeDialogoInfo;
						item.score = score.Random(0.1f) * holderDeCollecionDeDialogoInfo.modDeScore;
						resultado.Add(item);
					}
				}
			}
			else
			{
				for (int num = grupos.Count - 1; num >= 0; num--)
				{
					IHolderDeCollecionDeDialogoInfo holderDeCollecionDeDialogoInfo2 = grupos[num];
					if (!añadidos.Contains(holderDeCollecionDeDialogoInfo2) && holderDeCollecionDeDialogoInfo2.Proc(rasgo, puntajeDeRasgo, out var score2))
					{
						añadidos.Add(holderDeCollecionDeDialogoInfo2);
						ScoreDeDialogo item2 = m_Owner.poolDeScoreDeEnvoltura.GetItem();
						item2.holderDeDialogos = holderDeCollecionDeDialogoInfo2;
						item2.score = score2.Random(0.1f) * holderDeCollecionDeDialogoInfo2.modDeScore;
						resultado.Add(item2);
					}
				}
			}
			if (vueltas < 5)
			{
				alderecho = UnityEngine.Random.value >= 0.5f;
				vueltas++;
				if (UnityEngine.Random.value >= 0.975f)
				{
					grupos.Shuffle();
				}
				Buscar(ref alderecho, puntajeDeRasgo, resultado, rasgo, grupos, añadidos, ref vueltas);
			}
		}
	}
}
