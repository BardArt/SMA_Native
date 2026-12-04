using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeMaxEmocionPorGrupoDePlacer : AlteracionesDeMaxEmocionPorGrupo
	{
		public const ReaccionHumana Reaccion = ReaccionHumana.placer;

		public static readonly DiccionaryEnum<GrupoQueCompartenValores, string> nombresDeAlteradores;

		public override ReaccionHumana reaccion => ReaccionHumana.placer;

		unsafe static AlteracionesDeMaxEmocionPorGrupoDePlacer()
		{
			nombresDeAlteradores = new DiccionaryEnum<GrupoQueCompartenValores, string>((GrupoQueCompartenValores r) => (int)r);
			string text = "Personalidad_MaxEmocion_" + ReaccionHumana.placer.ToString() + "_";
			foreach (int item in typeof(GrupoQueCompartenValores).GetEnumValoresInt())
			{
				if (item != 0)
				{
					nombresDeAlteradores.Add((GrupoQueCompartenValores)item, text + *(GrupoQueCompartenValores*)(&item));
				}
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			foreach (GrupoQueCompartenValores grupo in typeof(GrupoQueCompartenValores).GetEnumValoresObject())
			{
				if (grupo != GrupoQueCompartenValores.None)
				{
					AlteradorGenericoConInicial.Getter getter = () => m_Personalidad.currentPersonalidad.emociones.maxEmocionValuePorGrupo.placer[grupo].valor;
					AlteradorGenericoConInicial.Setter setter = delegate(float s)
					{
						((Setter<float>)m_Personalidad.currentPersonalidad.emociones.maxEmocionValuePorGrupo.placer[grupo]).Set(Mathf.Clamp(s, 0f, 120f));
					};
					float num = getter();
					AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(nombresDeAlteradores[grupo], this, setter, getter, 1f / 3f, 121f / num);
					alteradorGenericoConInicial.minValoresSonModDeInicial = true;
					alteradorGenericoConInicial.maxValoresSonModDeInicial = true;
					resultado.Add(alteradorGenericoConInicial);
				}
			}
		}
	}
}
