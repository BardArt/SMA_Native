using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeMaxEmocionDePlacerModAlArousalMaxValuePorGrupo : AlteracionesDeMaxEmocionModsAlMaxValuePorGrupo
	{
		public const ReaccionHumana ReaccionTarget = ReaccionHumana.placer;

		public const ReaccionHumana ReaccionModAlMaxValue = ReaccionHumana.arousal;

		public static readonly DiccionaryEnum<GrupoQueCompartenValores, string> nombresDeAlteradores;

		public override ReaccionHumana reaccionMaxEmocionTarget => ReaccionHumana.placer;

		public override ReaccionHumana reaccionModAlMaxValue => ReaccionHumana.arousal;

		unsafe static AlteracionesDeMaxEmocionDePlacerModAlArousalMaxValuePorGrupo()
		{
			nombresDeAlteradores = new DiccionaryEnum<GrupoQueCompartenValores, string>((GrupoQueCompartenValores r) => (int)r);
			string text = "Personalidad_MaxEmocion_ModAlMaxValue_" + ReaccionHumana.placer.ToString() + "_" + ReaccionHumana.arousal;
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
			foreach (GrupoQueCompartenValores parte in typeof(GrupoQueCompartenValores).GetEnumValoresObject())
			{
				if (parte != GrupoQueCompartenValores.None)
				{
					AlteradorGenericoConInicial.Getter getter = () => m_Personalidad.currentPersonalidad.emociones.maxEmocionValuePorGrupo.placerModificacionAlArousalMaximo[parte].valor;
					AlteradorGenericoConInicial.Setter setter = delegate(float s)
					{
						((Setter<float>)m_Personalidad.currentPersonalidad.emociones.maxEmocionValuePorGrupo.placerModificacionAlArousalMaximo[parte]).Set(s);
					};
					float num = getter();
					AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(nombresDeAlteradores[parte], this, setter, getter, 1f / num, 3.333f / num);
					alteradorGenericoConInicial.minValoresSonModDeInicial = true;
					alteradorGenericoConInicial.maxValoresSonModDeInicial = true;
					resultado.Add(alteradorGenericoConInicial);
				}
			}
		}
	}
}
