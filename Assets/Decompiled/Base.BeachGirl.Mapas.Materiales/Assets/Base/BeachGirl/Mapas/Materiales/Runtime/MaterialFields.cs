using System;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[Serializable]
	[Obsolete("Usar MaterialFieldsDeLayer")]
	public class MaterialFields<T>
	{
		public T mainTexture;

		public T mainTextureColor;

		public T mainNormalTexture;

		public T mainNormalFuerza;

		public T mainOclusionTexture;

		public T mainOclusionFuerza;

		public T secondTexture;

		public T secondTextureColor;

		public T smoothMax;

		public T secondaryNormalFuerza;

		[Obsolete]
		public T smoothParticleSize;

		[Obsolete]
		public T smoothParticleColor;

		[Obsolete]
		public T smoothParticleDensity;

		public T secondaryBrilloLerp;

		public T Obtener(MaterialFieldsTextures field)
		{
			return field switch
			{
				MaterialFieldsTextures.None => default(T), 
				MaterialFieldsTextures.mainTexture => mainTexture, 
				MaterialFieldsTextures.mainNormalTexture => mainNormalTexture, 
				_ => throw new ArgumentOutOfRangeException(field.ToString()), 
			};
		}
	}
}
