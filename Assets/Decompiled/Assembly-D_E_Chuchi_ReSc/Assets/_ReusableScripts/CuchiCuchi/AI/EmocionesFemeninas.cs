using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public sealed class EmocionesFemeninas : EmocionesFemeninasBase
	{
		[SerializeField]
		[ReadOnlyUI]
		private Alegria m_alegria;

		[SerializeField]
		[ReadOnlyUI]
		private Placer m_placer;

		[SerializeField]
		[ReadOnlyUI]
		private Dolor m_dolor;

		[SerializeField]
		[ReadOnlyUI]
		private Decepcion m_Decepcion;

		[SerializeField]
		[ReadOnlyUI]
		private Arousal m_arousal;

		[SerializeField]
		[ReadOnlyUI]
		private Boredom m_boredom;

		[SerializeField]
		[ReadOnlyUI]
		private ConsentToHero m_concentToHero;

		[SerializeField]
		[ReadOnlyUI]
		private Rage m_rage;

		[SerializeField]
		[ReadOnlyUI]
		private Alivio m_Alivio;

		[SerializeField]
		[ReadOnlyUI]
		private DesHielo m_desHielo;

		[SerializeField]
		[ReadOnlyUI]
		private Fear m_fear;

		[SerializeField]
		[ReadOnlyUI]
		private Sexo m_sexo;

		[SerializeField]
		private Config m_Config = new Config();

		[SerializeField]
		[ReadOnlyUI]
		private List<Emocion> m_emociones = new List<Emocion>();

		private HashSet<Emocion> m_emocionesSet = new HashSet<Emocion>();

		private Dictionary<int, Emocion> m_emocionDeReaccion = new Dictionary<int, Emocion>();

		public MapaDeEmociones mapas;

		public sealed override int updateEvent1Index => 70;

		public override Alegria alegria => m_alegria;

		public override PlacerBase placer => m_placer;

		public override Dolor dolor => m_dolor;

		public override Decepcion decepcion => m_Decepcion;

		public override Arousal arousal => m_arousal;

		public override Boredom boredom => m_boredom;

		public override ConsentToHero consentToHero => m_concentToHero;

		public override Rage rage => m_rage;

		public override Alivio alivio => m_Alivio;

		public override DesHielo desHielo => m_desHielo;

		public override Fear fear => m_fear;

		public Config config => m_Config;

		public IReadOnlyList<Emocion> emociones => m_emociones;

		public Sexo sexo => m_sexo;

		public event Action<EmocionesFemeninas> updatingEmociones;

		public event Action<EmocionesFemeninas> updateEmociones1;

		public event Action<EmocionesFemeninas> updateEmociones2;

		public event Action<EmocionesFemeninas> updatedEmociones;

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

		protected override void EditorAdded()
		{
			base.EditorAdded();
			AñadirEmociones();
		}

		public void AñadirEmociones()
		{
			if (!Application.isPlaying)
			{
				m_emociones.Clear();
				AñadorEmocionDeTipo(ref m_concentToHero);
				AñadorEmocionDeTipo(ref m_arousal);
				AñadorEmocionDeTipo(ref m_placer);
				AñadorEmocionDeTipo(ref m_dolor);
				AñadorEmocionDeTipo(ref m_Decepcion);
				AñadorEmocionDeTipo(ref m_boredom);
				AñadorEmocionDeTipo(ref m_rage);
				AñadorEmocionDeTipo(ref m_Alivio);
				AñadorEmocionDeTipo(ref m_alegria);
				AñadorEmocionDeTipo(ref m_desHielo);
				AñadorEmocionDeTipo(ref m_fear);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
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
				_ => throw new ArgumentOutOfRangeException(emo.reaccion.ToString()), 
			};
		}

		private void AñadorEmocionDeTipo<T>(ref T result) where T : Emocion
		{
			result = AñadorEmocionDeTipo<T>(typeof(T).Name);
		}

		private T AñadorEmocionDeTipo<T>() where T : Emocion
		{
			return AñadorEmocionDeTipo<T>(typeof(T).Name);
		}

		private T AñadorEmocionDeTipo<T>(string name) where T : Emocion
		{
			T componentInChildren = base.transform.GetComponentInChildren<T>(includeInactive: true);
			if (componentInChildren != null)
			{
				m_emociones.Add(componentInChildren);
				return componentInChildren;
			}
			T val = base.transform.CreateChild(name).gameObject.AddComponent<T>();
			m_emociones.Add(val);
			return val;
		}

		public void BorrarEmociones()
		{
			if (Application.isPlaying)
			{
				return;
			}
			m_emociones.Clear();
			Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (!(transform == base.transform))
				{
					UnityEngine.Object.DestroyImmediate(transform.gameObject);
				}
			}
			m_emociones.Clear();
		}
	}
}
