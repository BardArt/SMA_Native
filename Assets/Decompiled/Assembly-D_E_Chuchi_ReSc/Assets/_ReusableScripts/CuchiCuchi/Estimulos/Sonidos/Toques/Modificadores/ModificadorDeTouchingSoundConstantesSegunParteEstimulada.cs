using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	[RequireComponent(typeof(IReproductorDeSonidoDeToques))]
	public class ModificadorDeTouchingSoundConstantesSegunParteEstimulada : ModificadorDeTouchingSound
	{
		[Serializable]
		public class EstimulanteModPar
		{
			public ParteDelCuerpoHumano estimulante;

			public float mod;

			public static List<EstimulanteModPar> defaultsDeVolumen
			{
				get
				{
					List<EstimulanteModPar> list = new List<EstimulanteModPar>(DiccDeModDeSonidoConstantesDeParteEstimulada.modsDeVolumen.Count);
					foreach (KeyValuePair<int, float> modsDeVoluman in DiccDeModDeSonidoConstantesDeParteEstimulada.modsDeVolumen)
					{
						list.Add(new EstimulanteModPar
						{
							estimulante = (ParteDelCuerpoHumano)modsDeVoluman.Key,
							mod = modsDeVoluman.Value
						});
					}
					return list;
				}
			}

			public static List<EstimulanteModPar> defaultsDePitch
			{
				get
				{
					List<EstimulanteModPar> list = new List<EstimulanteModPar>(DiccDeModDeSonidoConstantesDeParteEstimulada.modsDePitch.Count);
					foreach (KeyValuePair<int, float> item in DiccDeModDeSonidoConstantesDeParteEstimulada.modsDePitch)
					{
						list.Add(new EstimulanteModPar
						{
							estimulante = (ParteDelCuerpoHumano)item.Key,
							mod = item.Value
						});
					}
					return list;
				}
			}
		}

		[CoolArrayItem]
		public List<EstimulanteModPar> volumenModsToLoad = EstimulanteModPar.defaultsDeVolumen;

		[CoolArrayItem]
		public List<EstimulanteModPar> pitchModsToLoad = EstimulanteModPar.defaultsDePitch;

		private DiccionaryEnum<ParteDelCuerpoHumano, EstimulanteModPar> m_volumenModsDePartes = new DiccionaryEnum<ParteDelCuerpoHumano, EstimulanteModPar>((ParteDelCuerpoHumano x) => (int)x);

		private DiccionaryEnum<ParteDelCuerpoHumano, EstimulanteModPar> m_pitchModsDePartes = new DiccionaryEnum<ParteDelCuerpoHumano, EstimulanteModPar>((ParteDelCuerpoHumano x) => (int)x);

		protected override void OnEnableUnityEvent()
		{
			Actualizar();
			base.OnEnableUnityEvent();
		}

		public void Actualizar()
		{
			Load(m_volumenModsDePartes, volumenModsToLoad);
			Load(m_pitchModsDePartes, pitchModsToLoad);
		}

		private static void Load(DiccionaryEnum<ParteDelCuerpoHumano, EstimulanteModPar> dic, List<EstimulanteModPar> toload)
		{
			dic.Clear();
			for (int i = 0; i < toload.Count; i++)
			{
				EstimulanteModPar estimulanteModPar = toload[i];
				if (dic.ContainsKey(estimulanteModPar.estimulante))
				{
					dic[estimulanteModPar.estimulante].mod *= estimulanteModPar.mod;
				}
				else
				{
					dic.Add(estimulanteModPar.estimulante, estimulanteModPar);
				}
			}
		}

		protected override void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			float num = 1f;
			if (m_pitchModsDePartes.TryGetValue(toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), out var value))
			{
				num = value.mod;
			}
			float num2 = 1f;
			if (m_volumenModsDePartes.TryGetValue(toque.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed), out var value2))
			{
				num2 = value2.mod;
			}
			mods.pitch *= num;
			mods.volumen *= num2;
		}
	}
}
