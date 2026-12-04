using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders
{
	public sealed class AlteracionesDeRasgosPersonalidad : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		public static readonly DiccionaryEnum<PersonalidadRasgo, string> nombresDeAlteradoresDePersonalidadRasgo;

		private Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		static AlteracionesDeRasgosPersonalidad()
		{
			nombresDeAlteradoresDePersonalidadRasgo = new DiccionaryEnum<PersonalidadRasgo, string>((PersonalidadRasgo r) => (int)r);
			foreach (PersonalidadRasgo item in typeof(PersonalidadRasgo).GetEnumValoresObject())
			{
				if (item != PersonalidadRasgo.None)
				{
					nombresDeAlteradoresDePersonalidadRasgo.Add(item, "Personalidad_Rasgo_" + item);
				}
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			foreach (PersonalidadRasgo rasgo in typeof(PersonalidadRasgo).GetEnumValoresObject())
			{
				if (rasgo != PersonalidadRasgo.None)
				{
					AlteradorGenericoConInicial.Getter inicialGetter = () => m_Personalidad.currentPersonalidad.personalidad.rasgos.Get(rasgo);
					AlteradorGenericoConInicial.Setter setter = delegate(float s)
					{
						m_Personalidad.currentPersonalidad.personalidad.rasgos.Set(rasgo, s);
					};
					AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(nombresDeAlteradoresDePersonalidadRasgo[rasgo], this, setter, inicialGetter, 0f, 100f, 50f);
					resultado.Add(item);
				}
			}
			resultado.ForEach(delegate(AlteradorGenericoConInicial a)
			{
				a.esSensible = true;
			});
		}
	}
}
