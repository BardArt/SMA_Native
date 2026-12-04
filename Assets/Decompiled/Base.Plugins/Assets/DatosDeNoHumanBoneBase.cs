using System;
using UnityEngine;

namespace Assets
{
	public abstract class DatosDeNoHumanBoneBase : DatosDeBoneBase
	{
		public void Init(Animator anim, string boneFieldName, IMapaDeHuesosDeCharacter mapa)
		{
			if (mapa == null)
			{
				throw new ArgumentNullException("mapa", "mapa null reference.");
			}
			Transform bone = mapa.ObtenerHueso(boneFieldName, anim);
			OnInit(anim, bone);
		}
	}
}
