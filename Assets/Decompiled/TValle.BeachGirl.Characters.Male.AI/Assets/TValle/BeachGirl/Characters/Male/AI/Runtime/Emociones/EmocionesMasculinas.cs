using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones
{
	public class EmocionesMasculinas : EmocionesHumanasBase, IEmocionesMasculinas
	{
		[SerializeField]
		[ReadOnlyUI]
		private Alegria m_alegria;

		[SerializeField]
		[ReadOnlyUI]
		private PlacerMale m_placer;

		[SerializeField]
		[ReadOnlyUI]
		private Dolor m_dolor;

		[SerializeField]
		[ReadOnlyUI]
		private Decepcion m_Decepcion;

		[SerializeField]
		[ReadOnlyUI]
		private Fear m_fear;

		[SerializeField]
		[ReadOnlyUI]
		private Boredom m_boredom;

		[SerializeField]
		[ReadOnlyUI]
		private Rage m_rage;

		[SerializeField]
		[ReadOnlyUI]
		private Alivio m_Alivio;

		[SerializeField]
		[ReadOnlyUI]
		private AscoBase m_Asco;

		[SerializeField]
		[ReadOnlyUI]
		private Sexo m_sexo;

		[SerializeField]
		private Config m_Config = new Config();

		[SerializeField]
		[ReadOnlyUI]
		private List<Emocion> m_emociones = new List<Emocion>();

		private Dictionary<int, Emocion> m_emocionDeReaccion = new Dictionary<int, Emocion>();

		private HashSet<Emocion> m_emocionesSet = new HashSet<Emocion>();

		public sealed override int updateEvent1Index => 70;

		public sealed override int updateEvent1ExtraCalls => 1;

		public override Alegria alegria => m_alegria;

		public override Fear fear => m_fear;

		public override PlacerBase placer => m_placer;

		public override Dolor dolor => m_dolor;

		public override Decepcion decepcion => m_Decepcion;

		public override Boredom boredom => m_boredom;

		public override Rage rage => m_rage;

		public override Alivio alivio => m_Alivio;

		public AscoBase asco => m_Asco;

		public event Action<EmocionesMasculinas> updatingEmociones;

		public event Action<EmocionesMasculinas> updateEmociones1;

		public event Action<EmocionesMasculinas> updateEmociones2;

		public event Action<EmocionesMasculinas> updatedEmociones;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			UpdateEmocionesReferences();
		}

		protected void UpdateEmocionesReferences()
		{
			m_alegria = GetComponentInChildren<Alegria>();
			m_placer = GetComponentInChildren<PlacerMale>();
			m_dolor = GetComponentInChildren<Dolor>();
			m_Decepcion = GetComponentInChildren<Decepcion>();
			m_fear = GetComponentInChildren<Fear>();
			m_boredom = GetComponentInChildren<Boredom>();
			m_rage = GetComponentInChildren<Rage>();
			m_Alivio = GetComponentInChildren<Alivio>();
			m_Asco = GetComponentInChildren<AscoBase>();
			m_emociones.Clear();
			m_emociones.Add(m_alegria);
			m_emociones.Add(m_placer);
			m_emociones.Add(m_dolor);
			m_emociones.Add(m_Decepcion);
			m_emociones.Add(m_fear);
			m_emociones.Add(m_boredom);
			m_emociones.Add(m_rage);
			m_emociones.Add(m_Alivio);
			m_emociones.Add(m_Asco);
			m_emociones.RemoveAll((Emocion e) => e == null);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_sexo = base.owner.sexo;
			foreach (Emocion emocione in m_emociones)
			{
				m_emocionesSet.Add(emocione);
				if (!m_emocionDeReaccion.ContainsKey((int)emocione.reaccion))
				{
					m_emocionDeReaccion.Add((int)emocione.reaccion, emocione);
				}
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			foreach (Emocion emocione in m_emociones)
			{
				emocione.Init(this);
			}
		}

		public override Emocion ObtenerEmocion(ReaccionHumana reaccion)
		{
			if (m_emocionDeReaccion.TryGetValue((int)reaccion, out var value))
			{
				return value;
			}
			return null;
		}

		public sealed override void OnUpdateEvent1()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) != 2)
			{
				return;
			}
			_ = base.reportToProfiler;
			this.updatingEmociones?.Invoke(this);
			for (int i = 0; i < m_emociones.Count; i++)
			{
				Emocion emocion = m_emociones[i];
				if (emocion.isActiveAndEnabled)
				{
					emocion.UpdateEmotion(GetLimitDeEmocion(emocion));
				}
			}
			this.updateEmociones1?.Invoke(this);
			CalleEvent_UpdateEmociones2Base();
			this.updateEmociones2?.Invoke(this);
			_ = base.reportToProfiler;
			_ = base.reportToProfiler;
			this.updatedEmociones?.Invoke(this);
			_ = base.reportToProfiler;
		}

		private Config.Limite GetLimitDeEmocion(Emocion emo)
		{
			return emo.reaccion switch
			{
				ReaccionHumana.concentToHero => m_Config.limitesDeEmociones.concentToHero, 
				ReaccionHumana.miedo => m_Config.limitesDeEmociones.miedo, 
				ReaccionHumana.dolor => m_Config.limitesDeEmociones.dolor, 
				ReaccionHumana.rabia => m_Config.limitesDeEmociones.rage, 
				ReaccionHumana.aburrimiento => m_Config.limitesDeEmociones.aburrimiento, 
				ReaccionHumana.placer => m_Config.limitesDeEmociones.placer, 
				ReaccionHumana.arousal => m_Config.limitesDeEmociones.arousal, 
				ReaccionHumana.alivio => m_Config.limitesDeEmociones.alivio, 
				ReaccionHumana.alegria => m_Config.limitesDeEmociones.alegria, 
				ReaccionHumana.desHielo => m_Config.limitesDeEmociones.desHielo, 
				ReaccionHumana.decepcion => m_Config.limitesDeEmociones.decepcion, 
				ReaccionHumana.asco => m_Config.limitesDeEmociones.asco, 
				_ => throw new ArgumentOutOfRangeException(emo.reaccion.ToString()), 
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdateEmocionesReferences();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				text = "Update Emociones References"
			};
		}
	}
}
