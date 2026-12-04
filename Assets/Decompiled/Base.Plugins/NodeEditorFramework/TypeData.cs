using System;
using NodeEditorFramework.Utilities;
using UnityEngine;

namespace NodeEditorFramework
{
	public class TypeData
	{
		public IConnectionTypeDeclaration declaration { get; private set; }

		public Type Type { get; private set; }

		public Color Color { get; private set; }

		public Texture2D InKnobTex { get; private set; }

		public Texture2D OutKnobTex { get; private set; }

		internal TypeData(IConnectionTypeDeclaration typeDecl)
		{
			declaration = typeDecl;
			Type = declaration.Type;
			Color = declaration.Color;
			InKnobTex = ResourceManager.GetTintedTexture(declaration.InKnobTex, Color);
			OutKnobTex = ResourceManager.GetTintedTexture(declaration.OutKnobTex, Color);
			if (InKnobTex == null || InKnobTex == null)
			{
				throw new UnityException("Invalid textures for default typeData " + declaration.Identifier + "!");
			}
		}

		internal TypeData(Type type)
		{
			declaration = null;
			Type = type;
			Color = Color.white;
			InKnobTex = ResourceManager.GetTintedTexture("Textures/In_Knob.png", Color);
			OutKnobTex = ResourceManager.GetTintedTexture("Textures/Out_Knob.png", Color);
			if (InKnobTex == null || InKnobTex == null)
			{
				throw new UnityException("Invalid textures for default typeData " + type.ToString() + "!");
			}
		}

		internal TypeData()
		{
			declaration = null;
			Type = typeof(object);
			Color = Color.white;
			InKnobTex = ResourceManager.LoadTexture("Textures/In_Knob.png");
			OutKnobTex = ResourceManager.LoadTexture("Textures/Out_Knob.png");
			if (InKnobTex == null || InKnobTex == null)
			{
				throw new UnityException("Invalid textures for default typeData!");
			}
		}

		public bool isValid()
		{
			if (Type != null && InKnobTex != null)
			{
				return OutKnobTex != null;
			}
			return false;
		}
	}
}
