using System;

namespace Assets
{
	[Serializable]
	public class ModificableDeFloat : MultipleModificable<ModificadorDeFloat, ModificadorDeFloatBase.Data>
	{
		public float defaultValueDeModificadorAlInstanciar = 1f;

		public ModificableDeFloat(float DefaultValueDeModificadorAlInstanciar)
		{
			defaultValueDeModificadorAlInstanciar = DefaultValueDeModificadorAlInstanciar;
		}

		protected sealed override ModificadorDeFloat InstanciarModificador(int id)
		{
			return new ModificadorDeFloat(id, defaultValueDeModificadorAlInstanciar, this);
		}

		public void SetAllTo(float valor)
		{
			SetAllTo(new ModificadorDeFloatBase.Data
			{
				valor = valor
			});
		}

		public float ModificarValor(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			ModificarValor(ref valor2);
			return valor2.valor;
		}

		public float PromediarConValor(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			PromediarConValor(ref valor2);
			return valor2.valor;
		}

		public float PromediarNormalizadoConValor(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			AdicionarValorIncluyendo(ref valor2);
			if (valor2.valor == 0f)
			{
				return 0f;
			}
			ModificadorDeFloatBase.Data valor3 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			PromediarNormalizadoConValor(ref valor3);
			return valor3.valor;
		}

		public float PromediarSinValor()
		{
			PromediarSinValor(out var result);
			return result.valor;
		}

		public float AdicinarValorIncluyendo(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			AdicionarValorIncluyendo(ref valor2);
			return valor2.valor;
		}

		public float MaximoValorIncluyendo(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			MaximoValorIncluyendo(ref valor2);
			return valor2.valor;
		}

		public float MinimoValorIncluyendo(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			MinimoValorIncluyendo(ref valor2);
			return valor2.valor;
		}

		public float MaximoValorAbsolutoIncluyendo(float valor)
		{
			ModificadorDeFloatBase.Data valor2 = new ModificadorDeFloatBase.Data
			{
				valor = valor
			};
			MaximoValorAbsolutoIncluyendo(ref valor2);
			return valor2.valor;
		}

		public float? TryObtenerMaximoValorfloat()
		{
			ModificadorDeFloatBase.Data? data = TryObtenerMaximoValor();
			if (!data.HasValue)
			{
				return null;
			}
			return data.Value.valor;
		}

		public float? TryObtenerModificadorfloat()
		{
			ModificadorDeFloatBase.Data? data = TryObtenerModificador();
			if (!data.HasValue)
			{
				return null;
			}
			return data.Value.valor;
		}

		public float? TryObtenerPromediofloat()
		{
			ModificadorDeFloatBase.Data? data = TryObtenerPromedio();
			if (!data.HasValue)
			{
				return null;
			}
			return data.Value.valor;
		}

		public float? TryObtenerPromedioNormalizadofloat()
		{
			ModificadorDeFloatBase.Data? data = TryAdicionarValorIncluyendo();
			if (!data.HasValue)
			{
				return null;
			}
			if (data.Value.valor == 0f)
			{
				return 0f;
			}
			ModificadorDeFloatBase.Data? data2 = TryObtenerPromedioNormalizado();
			if (!data2.HasValue)
			{
				return null;
			}
			return data2.Value.valor;
		}

		public float? TryObtenerMinimofloat()
		{
			ModificadorDeFloatBase.Data? data = TryObtenerMinimoValor();
			if (!data.HasValue)
			{
				return null;
			}
			return data.Value.valor;
		}

		public float? TryObtenerMaximoFloatAbsoluto()
		{
			ModificadorDeFloatBase.Data? data = TryObtenerMaximoValorAbsoluto();
			if (!data.HasValue)
			{
				return null;
			}
			return data.Value.valor;
		}
	}
}
