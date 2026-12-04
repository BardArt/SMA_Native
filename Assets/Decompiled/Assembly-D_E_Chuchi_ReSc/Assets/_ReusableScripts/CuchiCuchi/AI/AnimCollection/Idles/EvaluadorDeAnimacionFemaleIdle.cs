using System;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.AnimCollection;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.AnimCollection.Idles
{
	[CreateAssetMenu(fileName = "EvaluadorDeAnimacionFemaleIdle", menuName = "Objetos/Anims/Evaluador De Animacion Female Idle")]
	[Obsolete("", true)]
	public class EvaluadorDeAnimacionFemaleIdle : EvaluadorDeAnimacionBase
	{
		[Obsolete("", true)]
		public override float Score(AnimacionEvaluableItemBase item, Character character)
		{
			if (!(item is AnimacionesFemaleIdlesSegunPersonalidad.Item item2))
			{
				return 0f;
			}
			Personalidad componentEnRoot = character.GetComponentEnRoot<Personalidad>();
			if (componentEnRoot == null)
			{
				return 0f;
			}
			PersonalidadDinamica para = item2.para;
			PersonalidadDinamica rasgos = componentEnRoot.currentPersonalidad.personalidad.rasgos;
			float num = 0f;
			for (int i = 0; i < rasgos.Count; i++)
			{
				PersonalidadDinamica.Par par = para[i];
				float value = Mathf.Abs(par.puntage - 50f);
				value = Mathf.InverseLerp(0f, 50f, value).InPow(2f);
				if (value <= 0f)
				{
					continue;
				}
				PersonalidadDinamica.Par par2 = rasgos[i];
				float value2 = Mathf.Abs(par2.puntage - 50f);
				value2 = Mathf.InverseLerp(0f, 50f, value2).InPow(2f);
				if (!(value2 <= 0f))
				{
					if (par.rasgo != par2.rasgo)
					{
						throw new InvalidOperationException();
					}
					float num2 = Mathf.Abs(par.puntage - par2.puntage);
					num2 /= 100f;
					num2 = 1f - num2;
					num += num2 * value * value2;
				}
			}
			return num / (float)rasgos.Count;
		}
	}
}
