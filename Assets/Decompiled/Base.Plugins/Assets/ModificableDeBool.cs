using System;

namespace Assets
{
	[Serializable]
	public class ModificableDeBool : MultipleModificable<ModificadorDeBool, ModificadorDeBool.Data>
	{
		public bool defaultValueDeModificadorAlInstanciar;

		public ModificableDeBool(bool DefaultValueDeModificadorAlInstanciar)
		{
			defaultValueDeModificadorAlInstanciar = DefaultValueDeModificadorAlInstanciar;
		}

		protected override ModificadorDeBool InstanciarModificador(int id)
		{
			return new ModificadorDeBool(id, defaultValueDeModificadorAlInstanciar, this);
		}

		public bool Or(bool valor)
		{
			ModificadorDeBool.Data valor2 = new ModificadorDeBool.Data
			{
				valor = valor
			};
			MaximoValorIncluyendo(ref valor2);
			return valor2.valor;
		}

		public bool And(bool valor)
		{
			ModificadorDeBool.Data valor2 = new ModificadorDeBool.Data
			{
				valor = valor
			};
			MinimoValorIncluyendo(ref valor2);
			return valor2.valor;
		}
	}
}
