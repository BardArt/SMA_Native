using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas
{
	[CreateAssetMenu(fileName = "MapaDePersonalidad", menuName = "Objetos/AI/MapaDePersonalidad")]
	public sealed class MapaDePersonalidad : AplicableScriptable, ICloneable
	{
		[Serializable]
		public class ConsentPorSessiones
		{
			public const string maxConsentPorSessionesName = "maxConsentPorSessiones";

			[Range(0f, 100f)]
			[SerializeField]
			protected float maxConsentPorSessiones = 66f;

			public float visualMod = 0.333f;

			public float tactilMod = 1f;

			public float coitalMod = 1.5f;

			public float maxConsentPorSessionesV2
			{
				get
				{
					return maxConsentPorSessiones / 2.64f;
				}
				set
				{
					maxConsentPorSessiones = value * 2.64f;
				}
			}
		}

		[Serializable]
		public class GustosFloat : GustosValores<float>
		{
			public float musculosV2
			{
				get
				{
					return musculos / 1f;
				}
				set
				{
					musculos = value * 1f;
				}
			}

			public float slenderV2
			{
				get
				{
					return slender / 2f;
				}
				set
				{
					slender = value * 2f;
				}
			}

			public float madurezV2
			{
				get
				{
					return madurez / 2f;
				}
				set
				{
					madurez = value * 2f;
				}
			}

			public float bodyFatV2
			{
				get
				{
					return bodyFat / 2f;
				}
				set
				{
					bodyFat = value * 2f;
				}
			}

			public float juventudV2
			{
				get
				{
					return juventud / 2f;
				}
				set
				{
					juventud = value * 2f;
				}
			}

			public float alturaV2
			{
				get
				{
					return altura / 1f;
				}
				set
				{
					altura = value * 1f;
				}
			}

			public float lujosV2
			{
				get
				{
					return lujos / 2f;
				}
				set
				{
					lujos = value * 2f;
				}
			}

			public float paqueteV2
			{
				get
				{
					return paquete / 1f;
				}
				set
				{
					paquete = value * 1f;
				}
			}

			public float AggregateAllV2()
			{
				return musculosV2 + slenderV2 + madurezV2 + bodyFatV2 + juventudV2 + alturaV2 + lujosV2 + paqueteV2;
			}

			public override float AggregateAll()
			{
				return musculos + slender + madurez + bodyFat + juventud + altura + lujos + paquete;
			}
		}

		public abstract class GustosValores<T>
		{
			public T musculos;

			public T slender;

			public T madurez;

			public T bodyFat;

			public T juventud;

			public T altura;

			public T lujos;

			public T paquete;

			public abstract T AggregateAll();
		}

		private class ItemEqualityComparer : IEqualityComparer<Personalidad.Trait>
		{
			public bool Equals(Personalidad.Trait x, Personalidad.Trait y)
			{
				return x.trait == y.trait;
			}

			public int GetHashCode(Personalidad.Trait obj)
			{
				return obj.trait.GetHashCode();
			}
		}

		public PersonalidadDinamica rasgos = new PersonalidadDinamica();

		public List<Personalidad.Trait> traits = new List<Personalidad.Trait>();

		public Vector2 facialDirection;

		public Vector2 bocalDirection;

		public GustosFloat maxConsentPorGustos = new GustosFloat
		{
			musculos = 20f,
			slender = 20f,
			madurez = 10f,
			bodyFat = 10f,
			juventud = 15f,
			altura = 20f,
			lujos = 60f,
			paquete = 10f
		};

		public ConsentPorSessiones consentPorSessiones = new ConsentPorSessiones();

		public ModificableDeFloat modificableDeConsentPorSessiones = new ModificableDeFloat(1f);

		public object Clone()
		{
			return this.Clonar(clonarUnityObjects: true, clonarValores: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				text = "FixTraits"
			};
		}

		public float CurrentMaxConsentPorInteraciones()
		{
			return modificableDeConsentPorSessiones.ModificarValor(consentPorSessiones.maxConsentPorSessionesV2);
		}

		private void LoadListaDeTrait()
		{
			IReadOnlyList<int> enumValoresInt = typeof(TraitHumano).GetEnumValoresInt();
			for (int num = traits.Count - 1; num >= 0; num--)
			{
				Personalidad.Trait trait = traits[num];
				if (trait == null)
				{
					traits.RemoveAt(num);
				}
				else
				{
					int trait2 = (int)trait.trait;
					if (!enumValoresInt.Contains(trait2))
					{
						traits.RemoveAt(num);
					}
				}
			}
			traits.Distinct(new ItemEqualityComparer());
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				int tEnum = enumValoresInt[i];
				if (traits.FirstOrDefault((Personalidad.Trait t) => t.trait == (TraitHumano)tEnum) == null)
				{
					traits.Add(new Personalidad.Trait
					{
						trait = (TraitHumano)tEnum,
						score = HumanTraitScore.normal
					});
				}
			}
		}
	}
}
