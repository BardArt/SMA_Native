using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.ChatMapper
{
	[Serializable]
	public class Assets
	{
		[XmlArrayItem("Actor")]
		[XmlArray("Actors")]
		public List<Actor> Actors = new List<Actor>();

		[XmlArrayItem("Item")]
		[XmlArray("Items")]
		public List<Item> Items = new List<Item>();

		[XmlArrayItem("Location")]
		[XmlArray("Locations")]
		public List<Location> Locations = new List<Location>();

		[XmlArrayItem("Conversation")]
		[XmlArray("Conversations")]
		public List<Conversation> Conversations = new List<Conversation>();

		[XmlArrayItem("UserVariable")]
		[XmlArray("UserVariables")]
		public List<UserVariable> UserVariables = new List<UserVariable>();
	}
}
