using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas
{
	[CreateAssetMenu(fileName = "ExpresionVerbalData", menuName = "Mapas/Sonidos/ExpresionVerbalData")]
	public class ExpresionVerbalData : AplicableScriptable
	{
		[Serializable]
		public class ExprecionDeBocaEnTiempo
		{
			[SerializeField]
			private float m_startTime;

			[ReadOnlyUI]
			public float duration;

			public TipoDeRespiracion tipoDeRespiracion;

			public ModoDeRespiracion modoDeRespiracion;

			public TiposDeGestosDeBoca gestoPrimario;

			public TiposDeGestosDeBoca gestoSegundario;

			public float startTime => m_startTime;
		}

		public enum TipoDeRespiracion
		{
			exhalacion,
			inhalacion
		}

		public enum ModoDeRespiracion
		{
			bucal,
			nasal
		}

		public AudioClip clip;

		[Tooltip("Opcional")]
		public string expresionEnTexto;

		[Space]
		public float volMod = 1f;

		public float pitchMod = 1f;

		[Space]
		public List<ExprecionDeBocaEnTiempo> expresionesDeLaBoca = new List<ExprecionDeBocaEnTiempo>();

		[NonSerialized]
		private bool m_init;

		public float Length(float PitchMod)
		{
			return clip.length / (PitchMod * pitchMod);
		}

		private void Reset()
		{
			expresionesDeLaBoca.Add(new ExprecionDeBocaEnTiempo
			{
				tipoDeRespiracion = TipoDeRespiracion.exhalacion,
				modoDeRespiracion = ModoDeRespiracion.bucal,
				gestoPrimario = TiposDeGestosDeBoca.exclamar_A
			});
		}

		public void Init()
		{
			if (!m_init)
			{
				OrdenarExpresionesSegunTiempo();
				m_init = true;
			}
		}

		private void OrdenarExpresionesSegunTiempo()
		{
			if (expresionesDeLaBoca.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (clip == null)
			{
				throw new ArgumentNullException("clip", "clip null reference.");
			}
			for (int i = 0; i < expresionesDeLaBoca.Count; i++)
			{
				ExprecionDeBocaEnTiempo exprecionDeBocaEnTiempo = expresionesDeLaBoca[i];
				if (i == 0 && exprecionDeBocaEnTiempo.startTime != 0f)
				{
					Debug.LogError("Expresion primera, debe tener startTime en zero siempre", this);
				}
				if (exprecionDeBocaEnTiempo.startTime >= clip.length)
				{
					Debug.LogError("Expresion en index: " + i + " tiene el start time mal definido", this);
				}
			}
			expresionesDeLaBoca.Sort((ExprecionDeBocaEnTiempo a, ExprecionDeBocaEnTiempo b) => a.startTime.CompareTo(b.startTime));
			for (int num = 0; num < expresionesDeLaBoca.Count; num++)
			{
				ExprecionDeBocaEnTiempo exprecionDeBocaEnTiempo2 = expresionesDeLaBoca[num];
				int index = num + 1;
				if (expresionesDeLaBoca.ContieneIndex(index))
				{
					ExprecionDeBocaEnTiempo exprecionDeBocaEnTiempo3 = expresionesDeLaBoca[index];
					exprecionDeBocaEnTiempo2.duration = exprecionDeBocaEnTiempo3.startTime - exprecionDeBocaEnTiempo2.startTime;
				}
				else
				{
					exprecionDeBocaEnTiempo2.duration = clip.length - exprecionDeBocaEnTiempo2.startTime;
				}
				if (exprecionDeBocaEnTiempo2.duration <= 0f)
				{
					Debug.LogError("Duracion de gesto es menor o igual a zero", this);
				}
			}
		}

		public ExprecionDeBocaEnTiempo ObtenerExpresionEnTiempo(float time)
		{
			Init();
			if (expresionesDeLaBoca.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (expresionesDeLaBoca.Count == 1)
			{
				return expresionesDeLaBoca[0];
			}
			if (time <= 0f)
			{
				return expresionesDeLaBoca.First();
			}
			for (int num = expresionesDeLaBoca.Count - 1; num >= 0; num--)
			{
				ExprecionDeBocaEnTiempo exprecionDeBocaEnTiempo = expresionesDeLaBoca[num];
				if (time >= exprecionDeBocaEnTiempo.startTime)
				{
					return exprecionDeBocaEnTiempo;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		protected override void OnAplicar1()
		{
			OrdenarExpresionesSegunTiempo();
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Ordenar expresiones segun tiempo",
				playTimeVisible = true,
				editorTimeVisible = true
			};
		}
	}
}
