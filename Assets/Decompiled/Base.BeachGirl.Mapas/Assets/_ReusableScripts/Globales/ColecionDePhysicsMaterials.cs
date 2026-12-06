using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Globales
{
	public sealed class ColecionDePhysicsMaterials : Singleton<ColecionDePhysicsMaterials>
	{
		public PhysicsMaterial zeroFriccionZeroBounce;

		public PhysicsMaterial zeroFriccion;

		public PhysicsMaterial bouncy;

		public PhysicsMaterial skin;

		public PhysicsMaterial skinNoBounce;

		public PhysicsMaterial skinClothes;

		public PhysicsMaterial senos;

		public PhysicsMaterial pezones;

		public PhysicsMaterial cola;

		public PhysicsMaterial pene;

		public PhysicsMaterial dedo;

		public PhysicsMaterial innerVag;

		public PhysicsMaterial innerAnus;

		public PhysicsMaterial innerBoca;

		public PhysicsMaterial vagLabia;

		public PhysicsMaterial labios;

		public PhysicsMaterial touchingHand;

		public PhysicsMaterial grabingHand;

		public PhysicsMaterial semen;

		public PhysicsMaterial water;

		public PhysicsMaterial lube;

		protected override void InitData(bool esEditorTime)
		{
			if (zeroFriccionZeroBounce == null)
			{
				throw new ArgumentNullException("zeroFriccionZeroBounce", "zeroFriccionZeroBounce null reference.");
			}
			if (bouncy == null)
			{
				throw new ArgumentNullException("Bouncy", "Bouncy null reference.");
			}
			if (zeroFriccion == null)
			{
				throw new ArgumentNullException("zeroFriccion", "zeroFriccion null reference.");
			}
			if (innerVag == null)
			{
				throw new ArgumentNullException("innerVag", "innerVag null reference.");
			}
			if (innerAnus == null)
			{
				throw new ArgumentNullException("innerAnus", "innerAnus null reference.");
			}
			if (innerBoca == null)
			{
				throw new ArgumentNullException("innerBoca", "innerBoca null reference.");
			}
			if (skin == null)
			{
				throw new ArgumentNullException("skin", "skin null reference.");
			}
			if (skinNoBounce == null)
			{
				throw new ArgumentNullException("skinNoBounce", "skinNoBounce null reference.");
			}
			if (pene == null)
			{
				throw new ArgumentNullException("pene", "pene null reference.");
			}
			if (dedo == null)
			{
				throw new ArgumentNullException("dedo", "dedo null reference.");
			}
			if (touchingHand == null)
			{
				throw new ArgumentNullException("touchingHand", "touchingHand null reference.");
			}
			if (grabingHand == null)
			{
				throw new ArgumentNullException("grabingHand", "grabingHand null reference.");
			}
			if (vagLabia == null)
			{
				throw new ArgumentNullException("vagLabia", "vagLabia null reference.");
			}
			if (labios == null)
			{
				throw new ArgumentNullException("labios", "labios null reference.");
			}
			if (senos == null)
			{
				throw new ArgumentNullException("senos", "senos null reference.");
			}
			if (pezones == null)
			{
				throw new ArgumentNullException("pezones", "pezones null reference.");
			}
			if (cola == null)
			{
				throw new ArgumentNullException("cola", "cola null reference.");
			}
			if (semen == null)
			{
				throw new ArgumentNullException("semen", "semen null reference.");
			}
			if (lube == null)
			{
				throw new ArgumentNullException("lube", "lube null reference.");
			}
			if (water == null)
			{
				throw new ArgumentNullException("water", "water null reference.");
			}
			if (skinClothes == null)
			{
				throw new ArgumentNullException("skinClothes", "skinClothes null reference.");
			}
		}
	}
}
