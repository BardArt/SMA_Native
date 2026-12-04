using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Fingers", "US")]
	public sealed class AlteracionesDeMeshDeDedosGeneral : HolderDeAlteradores<AlteradorDePosicionLocalEnAxisDeBoneV2>
	{
		[Serializable]
		public class Desplazamientos
		{
			public float indiceNegativo = 0.002f;

			public float indicePositivo = 0.002f;

			public float corazonNegativo = 0.002f;

			public float corazonPositivo = 0.002f;

			public float angularNegativo = 0.002f;

			public float angularPositivo = 0.002f;

			public float meñiqueNegativo = 0.002f;

			public float meñiquePositivo = 0.002f;
		}

		public Desplazamientos desplazamientos = new Desplazamientos();

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDePosicionLocalEnAxisDeBoneV2> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			AlteradorDePosicionLocalEnAxisDeBoneV2 item = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_indice_L, HumanBodyBones.LeftIndexProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.indiceNegativo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_indice_R, HumanBodyBones.RightIndexProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.indicePositivo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 item2 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Corazon_L, HumanBodyBones.LeftMiddleProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.corazonNegativo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV2 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Corazon_R, HumanBodyBones.RightMiddleProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.corazonPositivo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 item3 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Angular_L, HumanBodyBones.LeftRingProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.angularNegativo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV3 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Angular_R, HumanBodyBones.RightRingProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.angularPositivo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 item4 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Meñique_L, HumanBodyBones.LeftLittleProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.meñiqueNegativo);
			AlteradorDePosicionLocalEnAxisDeBoneV2 alteradorDePosicionLocalEnAxisDeBoneV4 = EXTHolderDeAlteradoresEXT.ProducirLocalAxisV2(this, componentInChildren, DiccionarioDeNombresDeAlteradoresFemeninos.Desplazador_Meñique_R, HumanBodyBones.RightLittleProximal, Axis.x, desplazamientos.indicePositivo, desplazamientos.meñiquePositivo);
			bool flag = (alteradorDePosicionLocalEnAxisDeBoneV4.inverAxisX = true);
			bool flag3 = (alteradorDePosicionLocalEnAxisDeBoneV3.inverAxisX = flag);
			bool inverAxisX = (alteradorDePosicionLocalEnAxisDeBoneV2.inverAxisX = flag3);
			alteradorDePosicionLocalEnAxisDeBoneV.inverAxisX = inverAxisX;
			resultado.Add(item);
			resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV);
			resultado.Add(item2);
			resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV2);
			resultado.Add(item3);
			resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV3);
			resultado.Add(item4);
			resultado.Add(alteradorDePosicionLocalEnAxisDeBoneV4);
		}
	}
}
