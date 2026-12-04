using System;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	public class MaterialFieldsDeLayer<T>
	{
		public T texture;

		public T textureColor;

		public T textureColorUnlit;

		public T normalTexture;

		public T normalFuerza;

		public T maskMapTexture;

		public T speccTexture;

		public T oclusionMin;

		public T oclusionMax;

		public T smooth;

		public T smoothMin;

		public T smoothMax;

		public T secondaryNormalFuerza;

		public T secondarySmoothFuerza;

		public T detailTexture;

		public T Obtener(MaterialFieldsTextures field)
		{
			return field switch
			{
				MaterialFieldsTextures.None => default(T), 
				MaterialFieldsTextures.mainTexture => texture, 
				MaterialFieldsTextures.mainNormalTexture => normalTexture, 
				_ => throw new ArgumentOutOfRangeException(field.ToString()), 
			};
		}
	}
}
