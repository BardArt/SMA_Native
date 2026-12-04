using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts
{
	public abstract class DialogosDePersonalidadesBase<TSingle> : Singleton<TSingle>, IDialogosDePersonalidades, DialogosDePersonalidadesLogic.IDialogos where TSingle : DialogosDePersonalidadesBase<TSingle>
	{
		public bool debugPrintElapse;

		[SerializeField]
		private DialogosDePersonalidadesLogic m_DialogosDePersonalidadesLogic;

		[SerializeField]
		[ConstraintType(typeof(IEnvolturaCondicionalDeHolders), required = true)]
		protected List<EnvolturaCondicionalDeGrupoDeDialogos> m_envolturasDeUser = new List<EnvolturaCondicionalDeGrupoDeDialogos>();

		protected SimplePoolDeClearables<DialogosDePersonalidadesLogic.ScoreDeDialogo> m_poolDeScoreDeEnvoltura = new SimplePoolDeClearables<DialogosDePersonalidadesLogic.ScoreDeDialogo>();

		protected Comparison<DialogosDePersonalidadesLogic.ScoreDeDialogo> comparison;

		protected DiccionaryEnum<PersonalidadRasgo, DialogosDePersonalidadesLogic.DialogosDeRasgo> m_diccRasgoADialogoDePersonalidad;

		protected Dictionary<IHolderDeCollecionDeDialogoInfo, IEnvolturaCondicionalDeHolders> m_diccDialogoDePersonalidadAEnvolturaCondicional;

		[Obsolete("", true)]
		private Dictionary<DialogoInfo, bool> m_dialogoEsMutableDicc = new Dictionary<DialogoInfo, bool>();

		private IReadOnlyList<IEnvolturaCondicionalDeHolders> envolturasDeUser => m_envolturasDeUser;

		bool DialogosDePersonalidadesLogic.IDialogos.debugPrintElapse => debugPrintElapse;

		DiccionaryEnum<PersonalidadRasgo, DialogosDePersonalidadesLogic.DialogosDeRasgo> DialogosDePersonalidadesLogic.IDialogos.diccRasgoADialogoDePersonalidad => m_diccRasgoADialogoDePersonalidad;

		Dictionary<IHolderDeCollecionDeDialogoInfo, IEnvolturaCondicionalDeHolders> DialogosDePersonalidadesLogic.IDialogos.diccDialogoDePersonalidadAEnvolturaCondicional => m_diccDialogoDePersonalidadAEnvolturaCondicional;

		SimplePoolDeClearables<DialogosDePersonalidadesLogic.ScoreDeDialogo> DialogosDePersonalidadesLogic.IDialogos.poolDeScoreDeEnvoltura => m_poolDeScoreDeEnvoltura;

		Comparison<DialogosDePersonalidadesLogic.ScoreDeDialogo> DialogosDePersonalidadesLogic.IDialogos.comparison => comparison;

		public abstract void ObtenerDialogos(IList<DialogoInfo> resultado, PersonalidadDinamica personalidad, Localizacion cultura, object argParaCalcular = null, DialogoInfo last = null, CalculadorDePuntajeDeEnvoltura calculadorDePuntaje = null);

		protected override void InitData(bool esEditorTime)
		{
			if (envolturasDeUser.Count == 0)
			{
				throw new InvalidOperationException();
			}
			m_diccRasgoADialogoDePersonalidad = new DiccionaryEnum<PersonalidadRasgo, DialogosDePersonalidadesLogic.DialogosDeRasgo>((PersonalidadRasgo i) => (int)i);
			m_diccDialogoDePersonalidadAEnvolturaCondicional = new Dictionary<IHolderDeCollecionDeDialogoInfo, IEnvolturaCondicionalDeHolders>();
			IEnumerable<IEnvolturaCondicionalDeHolders> enumerable = envolturasDeUser.Distinct();
			comparison = Comparacion;
			foreach (PersonalidadRasgo item in typeof(PersonalidadRasgo).GetEnumValoresObject())
			{
				if (!m_diccRasgoADialogoDePersonalidad.TryGetValue(item, out var value))
				{
					value = new DialogosDePersonalidadesLogic.DialogosDeRasgo
					{
						rasgo = item,
						dialogos = new List<IHolderDeCollecionDeDialogoInfo>()
					};
					m_diccRasgoADialogoDePersonalidad.Add(item, value);
				}
			}
			foreach (KeyValuePair<int, DialogosDePersonalidadesLogic.DialogosDeRasgo> item2 in m_diccRasgoADialogoDePersonalidad)
			{
				foreach (IEnvolturaCondicionalDeHolders item3 in enumerable)
				{
					if (!item3.IsValid())
					{
						continue;
					}
					foreach (IHolderDeCollecionDeDialogoInfo grupo in item3.grupos)
					{
						if (grupo.paraCualquierRasgo || grupo.ContieneRasgo((PersonalidadRasgo)item2.Key))
						{
							item2.Value.dialogos.Add(grupo);
						}
					}
				}
			}
			foreach (IEnvolturaCondicionalDeHolders item4 in enumerable)
			{
				if (!item4.IsValid())
				{
					continue;
				}
				foreach (IHolderDeCollecionDeDialogoInfo grupo2 in item4.grupos)
				{
					if (!m_diccDialogoDePersonalidadAEnvolturaCondicional.ContainsKey(grupo2))
					{
						m_diccDialogoDePersonalidadAEnvolturaCondicional.Add(grupo2, item4);
					}
				}
			}
			m_DialogosDePersonalidadesLogic.Init(this);
		}

		[Obsolete("", true)]
		public bool EsMutable(DialogoInfo diag)
		{
			throw new NotSupportedException();
		}

		private static int Comparacion(DialogosDePersonalidadesLogic.ScoreDeDialogo x, DialogosDePersonalidadesLogic.ScoreDeDialogo y)
		{
			double score = y.score;
			double value = score;
			if (x != y)
			{
				value = x.score;
			}
			return score.CompareTo(value);
		}

		public void Obtener(IList<DialogoInfo> resultado, PersonalidadDinamica personalidad, Localizacion cultura, object argParaCalcular = null, DialogoInfo last = null, CalculadorDePuntajeDeEnvoltura calculadorDePuntaje = null)
		{
			m_DialogosDePersonalidadesLogic.Obtener(resultado, personalidad, cultura, argParaCalcular, last, calculadorDePuntaje);
		}
	}
}
