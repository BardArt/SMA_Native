using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Interacciones.Donas;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	[Obsolete("usar la version para THS")]
	public abstract class OpcionesDeDonaDeCanITodosDisponibles : GenericOpcionesDeDonaDeKeys<int, OpcionesDeDonaDeCanITodosDisponibles.CurrentToggled>, IOpcionesDeDonaAcceptProductor
	{
		[Serializable]
		public class CurrentToggled : OpcionesDeDonaCurrentClickedKey<int>
		{
			public bool puede;

			public bool selected;
		}

		private static readonly Dictionary<int, string> opcionesDELETE = new Dictionary<int, string>
		{
			{ 1, "Face" },
			{ 2, "Mouth" },
			{ 3, "Shoulders" },
			{ 5, "Arms" },
			{ 7, "Hands" },
			{ 8, "Back" },
			{ 9, "Waist" },
			{ 10, "Neck" },
			{ 11, "Hips" },
			{ 13, "Thighs" },
			{ 15, "Calves" },
			{ 16, "Feet" },
			{ 17, "Tits" },
			{ 18, "Ass" },
			{ 19, "Asshole" },
			{ 20, "Pussy" }
		};

		public static readonly Dictionary<int, string> opciones = new Dictionary<int, string>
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

		public static readonly Dictionary<int, ParteDelCuerpoHumano> mainSelected = new Dictionary<int, ParteDelCuerpoHumano>
		{
			{
				0,
				ParteDelCuerpoHumano.cabeza
			},
			{
				1,
				ParteDelCuerpoHumano.mejillas
			},
			{
				2,
				ParteDelCuerpoHumano.bocaInterno
			},
			{
				3,
				ParteDelCuerpoHumano.hombros
			},
			{
				4,
				ParteDelCuerpoHumano.axilas
			},
			{
				5,
				ParteDelCuerpoHumano.brazos
			},
			{
				6,
				ParteDelCuerpoHumano.anteBrazos
			},
			{
				7,
				ParteDelCuerpoHumano.manos
			},
			{
				8,
				ParteDelCuerpoHumano.espalda
			},
			{
				9,
				ParteDelCuerpoHumano.cintura
			},
			{
				10,
				ParteDelCuerpoHumano.cuello
			},
			{
				11,
				ParteDelCuerpoHumano.caderas
			},
			{
				12,
				ParteDelCuerpoHumano.vientre
			},
			{
				13,
				ParteDelCuerpoHumano.piernas
			},
			{
				14,
				ParteDelCuerpoHumano.rodillas
			},
			{
				15,
				ParteDelCuerpoHumano.canillas
			},
			{
				16,
				ParteDelCuerpoHumano.pies
			},
			{
				17,
				ParteDelCuerpoHumano.senos
			},
			{
				18,
				ParteDelCuerpoHumano.nalgas
			},
			{
				19,
				ParteDelCuerpoHumano.ano
			},
			{
				20,
				ParteDelCuerpoHumano.vag
			}
		};

		public static readonly Dictionary<ParteDelCuerpoHumano, int> mainSelectedInvert = mainSelected.ToDictionary((KeyValuePair<int, ParteDelCuerpoHumano> p) => p.Value, (KeyValuePair<int, ParteDelCuerpoHumano> p) => p.Key);

		public static readonly Dictionary<int, ParteDelCuerpoHumano[]> allSelected = new Dictionary<int, ParteDelCuerpoHumano[]>
		{
			{
				0,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.cabeza }
			},
			{
				1,
				new ParteDelCuerpoHumano[7]
				{
					ParteDelCuerpoHumano.mejillas,
					ParteDelCuerpoHumano.cienes,
					ParteDelCuerpoHumano.mandibula,
					ParteDelCuerpoHumano.frente,
					ParteDelCuerpoHumano.nariz,
					ParteDelCuerpoHumano.cejas,
					ParteDelCuerpoHumano.orejas
				}
			},
			{
				2,
				new ParteDelCuerpoHumano[3]
				{
					ParteDelCuerpoHumano.bocaInterno,
					ParteDelCuerpoHumano.labios,
					ParteDelCuerpoHumano.lengua
				}
			},
			{
				3,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.hombros }
			},
			{
				4,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.axilas }
			},
			{
				5,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.brazos }
			},
			{
				6,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.anteBrazos }
			},
			{
				7,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.manos }
			},
			{
				8,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.espalda }
			},
			{
				9,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.cintura }
			},
			{
				10,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.cuello }
			},
			{
				11,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.caderas }
			},
			{
				12,
				new ParteDelCuerpoHumano[3]
				{
					ParteDelCuerpoHumano.vientre,
					ParteDelCuerpoHumano.abdomen,
					ParteDelCuerpoHumano.hombligo
				}
			},
			{
				13,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.piernas }
			},
			{
				14,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.rodillas }
			},
			{
				15,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.canillas }
			},
			{
				16,
				new ParteDelCuerpoHumano[1] { ParteDelCuerpoHumano.pies }
			},
			{
				17,
				new ParteDelCuerpoHumano[3]
				{
					ParteDelCuerpoHumano.senos,
					ParteDelCuerpoHumano.pezones,
					ParteDelCuerpoHumano.pecho
				}
			},
			{
				18,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.nalgas,
					ParteDelCuerpoHumano.coxis
				}
			},
			{
				19,
				new ParteDelCuerpoHumano[2]
				{
					ParteDelCuerpoHumano.ano,
					ParteDelCuerpoHumano.perineo
				}
			},
			{
				20,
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
			foreach (KeyValuePair<int, string> opcione in opciones)
			{
				resultado.Add(opcione.Key);
			}
		}

		public override string TextDeKey(int key)
		{
			try
			{
				return opciones[key];
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}

		public DonaDeInteraccionBase.Item ObtenerItem(LoaderOpcionesDeDonaBase caller)
		{
			return new DonaDeInteraccionBase.Item
			{
				text = "Ask her",
				grayOut = false,
				hidden = false,
				clickedCallback = null,
				clickedCallbackCompleto = OnAcceptarClicked,
				modelo = "Aceptar Botton",
				modeloInstanceType = typeof(bool)
			};
		}

		protected abstract void OnAcceptarClicked(IUIElementoConValor boton, DonaDeInteraccionBase dona);
	}
}
