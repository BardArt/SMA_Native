using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public sealed class CollecionDeCurvasParaEmocionesReacciones : Singleton<CollecionDeCurvasParaEmocionesReacciones>
	{
		[Serializable]
		public class Grupo
		{
			public ReaccionHumana reaccion;

			public AnimationCurve curva;

			public string name => reaccion.ToString();
		}

		[CoolArrayItem]
		public Grupo[] curvas;

		[CoolArrayItem]
		public Grupo[] curvasMaxValue = new Grupo[1]
		{
			new Grupo
			{
				reaccion = ReaccionHumana.placer,
				curva = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, -0.5f, -5f, -5f), new Keyframe(0.5f, -1f), new Keyframe(0.75f, -0.5f, 5f, 5f), new Keyframe(1f, 0f))
			}
		};

		public Dictionary<ReaccionHumana, AnimationCurve> dictionary = new Dictionary<ReaccionHumana, AnimationCurve>();

		public Dictionary<ReaccionHumana, AnimationCurve> dictionaryMaxValue = new Dictionary<ReaccionHumana, AnimationCurve>();

		protected override void InitData(bool esEditorTime)
		{
			Grupo[] array = curvas;
			foreach (Grupo grupo in array)
			{
				if (!dictionary.ContainsKey(grupo.reaccion))
				{
					dictionary.Add(grupo.reaccion, grupo.curva);
				}
			}
			array = curvasMaxValue;
			foreach (Grupo grupo2 in array)
			{
				if (!dictionaryMaxValue.ContainsKey(grupo2.reaccion))
				{
					dictionaryMaxValue.Add(grupo2.reaccion, grupo2.curva);
				}
			}
		}

		public AnimationCurve ObtenerCurva(ReaccionHumana reaccion)
		{
			if (dictionary.TryGetValue(reaccion, out var value))
			{
				return value;
			}
			return null;
		}

		public AnimationCurve ObtenerCurvaMaxValue(ReaccionHumana reaccion)
		{
			if (dictionaryMaxValue.TryGetValue(reaccion, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
