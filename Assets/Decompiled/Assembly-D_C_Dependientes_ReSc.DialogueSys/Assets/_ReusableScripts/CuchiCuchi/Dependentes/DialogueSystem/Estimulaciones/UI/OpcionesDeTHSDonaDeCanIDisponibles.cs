using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	public abstract class OpcionesDeTHSDonaDeCanIDisponibles : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		public static readonly Dictionary<int, string> opcionesOLD = new Dictionary<int, string>
		{
			{ 0, "Head" },
			{ 1, "Face" },
			{ 2, "Mouth" },
			{ 3, "Shoulders" },
			{ 4, "Armpits" },
			{ 5, "Arms" },
			{ 6, "Forearms" },
			{ 7, "Hands" },
			{ 8, "Back" },
			{ 9, "Waist" },
			{ 10, "Neck" },
			{ 11, "Hips" },
			{ 12, "Belly" },
			{ 13, "Thighs" },
			{ 14, "Knees" },
			{ 15, "Calves" },
			{ 16, "Feet" },
			{ 17, "Tits" },
			{ 18, "Ass" },
			{ 19, "Asshole" },
			{ 20, "Pussy" }
		};

		public static readonly Dictionary<int, string> opcionesTactiles = new Dictionary<int, string>
		{
			{ 0, "Face" },
			{ 1, "Mouth" },
			{ 2, "Shoulders" },
			{ 3, "Arms" },
			{ 4, "Hands" },
			{ 5, "Back" },
			{ 6, "Waist" },
			{ 7, "Neck" },
			{ 8, "Hips" },
			{ 9, "Thighs" },
			{ 10, "Calves" },
			{ 11, "Feet" },
			{ 12, "Tits" },
			{ 13, "Ass" },
			{ 14, "Asshole" },
			{ 15, "Pussy" }
		};

		public static readonly Dictionary<int, ParteDelCuerpoHumano> mainSelectedTactiles = new Dictionary<int, ParteDelCuerpoHumano>
		{
			{
				0,
				ParteDelCuerpoHumano.mejillas
			},
			{
				1,
				ParteDelCuerpoHumano.bocaInterno
			},
			{
				2,
				ParteDelCuerpoHumano.hombros
			},
			{
				3,
				ParteDelCuerpoHumano.brazos
			},
			{
				4,
				ParteDelCuerpoHumano.manos
			},
			{
				5,
				ParteDelCuerpoHumano.espalda
			},
			{
				6,
				ParteDelCuerpoHumano.cintura
			},
			{
				7,
				ParteDelCuerpoHumano.cuello
			},
			{
				8,
				ParteDelCuerpoHumano.caderas
			},
			{
				9,
				ParteDelCuerpoHumano.piernas
			},
			{
				10,
				ParteDelCuerpoHumano.canillas
			},
			{
				11,
				ParteDelCuerpoHumano.pies
			},
			{
				12,
				ParteDelCuerpoHumano.senos
			},
			{
				13,
				ParteDelCuerpoHumano.nalgas
			},
			{
				14,
				ParteDelCuerpoHumano.ano
			},
			{
				15,
				ParteDelCuerpoHumano.vag
			}
		};

		public static readonly Dictionary<ParteDelCuerpoHumano, int> mainSelectedTactilesInvert = mainSelectedTactiles.ToDictionary((KeyValuePair<int, ParteDelCuerpoHumano> p) => p.Value, (KeyValuePair<int, ParteDelCuerpoHumano> p) => p.Key);

		public static readonly Dictionary<int, ParteDelCuerpoHumano[]> allSelectedTactiles = new Dictionary<int, ParteDelCuerpoHumano[]>
		{
			{
				0,
				new ParteDelCuerpoHumano[8]
				{
					ParteDelCuerpoHumano.mejillas,
					ParteDelCuerpoHumano.cabeza,
					ParteDelCuerpoHumano.cienes,
					ParteDelCuerpoHumano.mandibula,
					ParteDelCuerpoHumano.frente,
					ParteDelCuerpoHumano.nariz,
					ParteDelCuerpoHumano.cejas,
					ParteDelCuerpoHumano.orejas
				}
			},
			{
				1,
				new ParteDelCuerpoHumano[3]
				{
					ParteDelCuerpoHumano.bocaInterno,
					ParteDelCuerpoHumano.labios,
					ParteDelCuerpoHumano.lengua
				}
			},
			{
				2,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.hombros }
			},
			{
				3,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.brazos,
					ParteDelCuerpoHumano.anteBrazos
				}
			},
			{
				4,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.manos }
			},
			{
				5,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.espalda }
			},
			{
				6,
				new ParteDelCuerpoHumano[4]
				{
					ParteDelCuerpoHumano.cintura,
					ParteDelCuerpoHumano.vientre,
					ParteDelCuerpoHumano.abdomen,
					ParteDelCuerpoHumano.hombligo
				}
			},
			{
				7,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.cuello }
			},
			{
				8,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.caderas }
			},
			{
				9,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.piernas }
			},
			{
				10,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.canillas,
					ParteDelCuerpoHumano.rodillas
				}
			},
			{
				11,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.pies }
			},
			{
				12,
				new ParteDelCuerpoHumano[3]
				{
					ParteDelCuerpoHumano.senos,
					ParteDelCuerpoHumano.pezones,
					ParteDelCuerpoHumano.pecho
				}
			},
			{
				13,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.nalgas,
					ParteDelCuerpoHumano.coxis
				}
			},
			{
				14,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.ano,
					ParteDelCuerpoHumano.perineo
				}
			},
			{
				15,
				new ParteDelCuerpoHumano[4]
				{
					ParteDelCuerpoHumano.vag,
					ParteDelCuerpoHumano.vientreBajo,
					ParteDelCuerpoHumano.clitoris,
					ParteDelCuerpoHumano.labiosVaginales
				}
			}
		};

		private Personalidad m_personalidad;

		public abstract int TipoID { get; }

		public Personalidad personalidad => m_personalidad;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			foreach (KeyValuePair<int, string> opcionesTactile in opcionesTactiles)
			{
				resultado.Add(opcionesTactile.Key);
			}
		}

		protected override string KeyDeIndex(int index)
		{
			return opcionesTactiles[index];
		}

		protected override int KeyDeItemKey(string key, int index)
		{
			return index;
		}

		protected override string TextDeKey(int key)
		{
			try
			{
				return opcionesTactiles[key].GetLocalizedText();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}
	}
}
