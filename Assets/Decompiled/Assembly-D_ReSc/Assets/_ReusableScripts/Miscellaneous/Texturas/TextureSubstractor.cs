using System;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Texturas
{
	public class TextureSubstractor : AplicableBehaviour
	{
		public Texture2D @base;

		public Texture2D substrayente;

		[Header("OJO no poner texturas, se borraran")]
		public Texture2D resultado;

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Substract(@base, substrayente, ref resultado);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Substraer"
			};
		}

		public static void Substract(Texture2D @base, Texture2D substrayente, ref Texture2D resultado)
		{
			if (resultado != null && (resultado.width != @base.width || resultado.height != @base.height || !resultado.isReadable))
			{
				UnityEngine.Object.DestroyImmediate(resultado);
				resultado = null;
			}
			if (!@base.isReadable)
			{
				throw new NotSupportedException("Testura base tiene que poderse leer");
			}
			if (!substrayente.isReadable)
			{
				throw new NotSupportedException("Testura substrayente tiene que poderse leer");
			}
			if (@base.width != @base.height)
			{
				throw new NotSupportedException();
			}
			if (substrayente.width != substrayente.height)
			{
				throw new NotSupportedException();
			}
			if (substrayente.width > @base.width)
			{
				throw new NotSupportedException();
			}
			int num = @base.width / substrayente.width;
			if (resultado == null)
			{
				resultado = UnityEngine.Object.Instantiate(@base);
			}
			for (int i = 0; i < substrayente.width; i++)
			{
				for (int j = 0; j < substrayente.height; j++)
				{
					Color pixel = substrayente.GetPixel(i, j);
					for (int k = 0; k < num; k++)
					{
						int x = i + k;
						int y = j + k;
						Color pixel2 = @base.GetPixel(x, y);
						pixel2 += pixel;
						resultado.SetPixel(x, y, pixel2);
					}
				}
			}
			resultado.Apply();
		}
	}
}
