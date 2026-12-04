using System;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem.ChatMapper;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class Actor : Asset
	{
		public Texture2D portrait;

		public List<Texture2D> alternatePortraits = new List<Texture2D>();

		public bool IsPlayer
		{
			get
			{
				return LookupBool("IsPlayer");
			}
			set
			{
				Field.SetValue(fields, "IsPlayer", value);
			}
		}

		public string TextureName
		{
			get
			{
				return LookupTextureName();
			}
			set
			{
				SetTextureName(value);
			}
		}

		public Actor()
		{
		}

		public Actor(Actor sourceActor)
			: base(sourceActor)
		{
			portrait = sourceActor.portrait;
			alternatePortraits = new List<Texture2D>(sourceActor.alternatePortraits);
		}

		public Actor(PixelCrushers.DialogueSystem.ChatMapper.Actor chatMapperActor)
		{
			Assign(chatMapperActor);
		}

		public void Assign(PixelCrushers.DialogueSystem.ChatMapper.Actor chatMapperActor)
		{
			if (chatMapperActor != null)
			{
				Assign(chatMapperActor.ID, chatMapperActor.Fields);
			}
		}

		public Texture2D GetPortraitTexture(int i)
		{
			if (i == 1)
			{
				return portrait;
			}
			int num = i - 2;
			return (0 > num || num >= alternatePortraits.Count) ? null : alternatePortraits[num];
		}

		private string LookupTextureName()
		{
			Field field = Field.Lookup(fields, "Pictures");
			if (field == null || field.value == null)
			{
				return null;
			}
			string[] array = field.value.Split('[', ';', ']');
			return (array.Length < 2) ? null : array[1];
		}

		private void SetTextureName(string value)
		{
			Field.SetValue(fields, "Pictures", "[" + value + "]");
		}
	}
}
