using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public sealed class NaturalLubricationByDeseos : CustomUpdatedMonobehaviourBase
	{
		public class lubricableHole
		{
			public float maxEfectividadDolor = 1f;

			public float maxEfectividadRango = 1f;

			public float increaseVel = 10f;

			public float decreaseeVel = 120f;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentLube;

			[SerializeField]
			[ReadOnlyUI]
			private SensitiveFemaleHole m_hole;

			[SerializeField]
			[ReadOnlyUI]
			private SensitiveFemaleHoleWalls m_walls;

			[SerializeField]
			[ReadOnlyUI]
			private SensitiveFemaleHoleBottom m_botton;

			private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificableDolor;

			private NaturalLubricationByDeseos m_owner;

			private ModificadorDeFloat m_timeMod;

			public float currentLube => m_currentLube;

			public void Init(NaturalLubricationByDeseos owner, Character female, SensitiveFemaleHole hole, SensitiveFemaleHoleWalls walls, SensitiveFemaleHoleBottom botton)
			{
				Emocion some = female.GetComponentEnRoot<EmocionesHumanasBase>().ObtenerEmocion(ReaccionHumana.dolor);
				m_hole = hole;
				m_walls = walls;
				m_botton = botton;
				m_owner = owner;
				m_modificableDolor = some.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
				HoleController controller = hole switch
				{
					SensitiveFemaleHole.throat => female.GetComponentEnRoot<BocaHoleController>(), 
					SensitiveFemaleHole.vag => female.GetComponentEnRoot<VagHoleController>(), 
					SensitiveFemaleHole.anus => female.GetComponentEnRoot<AnusHoleController>(), 
					_ => throw new ArgumentOutOfRangeException(hole.ToString()), 
				};
				m_timeMod = controller.timeTryingToOpenHoleModificable.ObtenerModificadorNotNull(m_owner);
			}

			public void Update(float deseoValorActual, Deseos.ThresholdPositivo threshold, float mod)
			{
				float num = Mathf.InverseLerp(threshold.deseoParaTeasing, threshold.deseoParaSex, deseoValorActual).InInPow(3f, 2f, 0.5f) * mod;
				float num2 = ((!(num > m_currentLube)) ? decreaseeVel : increaseVel);
				m_currentLube = Mathf.MoveTowards(m_currentLube, num, Time.deltaTime / num2);
				float t = m_currentLube * Mathf.Clamp01(maxEfectividadDolor);
				float t2 = m_currentLube * Mathf.Clamp01(maxEfectividadRango);
				m_timeMod.valor.valor = Mathf.Lerp(1f, 0.01f, t2);
				foreach (IntercouseInterationReceivedType item in typeof(IntercouseInterationReceivedType).GetEnumValoresLimpiosObject())
				{
					for (int i = 0; i < TriggeringBodyPartHelper.canPenetrateParts.Count; i++)
					{
						TriggeringBodyPart fromPart = TriggeringBodyPartHelper.canPenetrateParts[i];
						ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull = m_modificableDolor.GetModificadorAdvancedNotNull((InterationReceivedType)item, fromPart, (SensitiveBodyPart)m_hole);
						modificadorAdvancedNotNull.gainModificable.ObtenerModificadorNotNull(m_owner).valor.valor = Mathf.Lerp(1f, 0.2f, t);
						modificadorAdvancedNotNull.interPositionMinMaxModificable.ObtenerModificadorNotNull(m_owner).valor.valor = Mathf.Lerp(1f, 1.5f, t2);
						ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced modificadorAdvancedNotNull2 = m_modificableDolor.GetModificadorAdvancedNotNull((InterationReceivedType)item, fromPart, (SensitiveBodyPart)m_walls);
						modificadorAdvancedNotNull2.gainModificable.ObtenerModificadorNotNull(m_owner).valor.valor = Mathf.Lerp(1f, 0.1f, t);
						modificadorAdvancedNotNull2.interPositionMinMaxModificable.ObtenerModificadorNotNull(m_owner).valor.valor = Mathf.Lerp(1f, 4f, t2);
						m_modificableDolor.GetModificadorAdvancedNotNull((InterationReceivedType)item, fromPart, (SensitiveBodyPart)m_botton).gainModificable.ObtenerModificadorNotNull(m_owner).valor.valor = Mathf.Lerp(1f, 0.1f, t);
					}
				}
			}
		}

		private Deseos m_deseos;

		[SerializeField]
		private lubricableHole m_vag;

		[SerializeField]
		private lubricableHole m_anus;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_deseos = this.GetComponentEnRoot<Deseos>();
			if (m_deseos == null)
			{
				throw new ArgumentNullException("m_deseos", "m_deseos null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Character componentEnRoot = this.GetComponentEnRoot<Character>();
			m_vag = new lubricableHole();
			m_vag.Init(this, componentEnRoot, SensitiveFemaleHole.vag, SensitiveFemaleHoleWalls.vagWalls, SensitiveFemaleHoleBottom.vagBottom);
			m_vag.maxEfectividadDolor = 1f;
			m_vag.maxEfectividadRango = 1f;
			m_anus = new lubricableHole();
			m_anus.Init(this, componentEnRoot, SensitiveFemaleHole.anus, SensitiveFemaleHoleWalls.anusWalls, SensitiveFemaleHoleBottom.anusBottom);
			m_anus.maxEfectividadDolor = 1f;
			m_anus.maxEfectividadRango = 0.25f;
		}

		public override void OnUpdateEvent1()
		{
			float entrepiernaPercentage = m_deseos.valores.entrepiernaPercentage;
			float traseroPercentage = m_deseos.valores.traseroPercentage;
			m_vag.Update(entrepiernaPercentage, m_deseos.thresholdsPositivos.entrepierna, 1f);
			m_anus.Update(traseroPercentage, m_deseos.thresholdsPositivos.trasero, m_vag.currentLube);
		}
	}
}
