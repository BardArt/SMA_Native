using System.Collections.Generic;
using UnityEngine;

namespace Battlehub.Utils
{
	public class CursorHelper
	{
		private object m_locker;

		private Texture2D m_texture;

		private readonly Dictionary<KnownCursor, Texture2D> m_knownCursorToTexture = new Dictionary<KnownCursor, Texture2D>();

		private Texture2D m_defaultCursorTexture;

		private Vector2 m_defaultCursorHotspot;

		public Texture2D DefaultCursorTexture => m_defaultCursorTexture;

		public Vector2 DefaultCursorHotspot => m_defaultCursorHotspot;

		public void Map(KnownCursor cursorType, Texture2D texture)
		{
			m_knownCursorToTexture[cursorType] = texture;
		}

		public void SetDefaultCursor(Texture2D texture, Vector2 hotspot)
		{
			m_defaultCursorTexture = texture;
			m_defaultCursorHotspot = hotspot;
			ResetCursor(null);
		}

		public void Reset()
		{
			m_knownCursorToTexture.Clear();
		}

		public void SetCursor(object locker, KnownCursor cursorType)
		{
			SetCursor(locker, cursorType, new Vector2(0.5f, 0.5f), CursorMode.Auto);
		}

		public void SetCursor(object locker, KnownCursor cursorType, Vector2 hotspot, CursorMode mode)
		{
			if (!m_knownCursorToTexture.TryGetValue(cursorType, out var value))
			{
				value = null;
			}
			SetCursor(locker, value, hotspot, mode);
		}

		public void SetCursor(object locker, Texture2D texture)
		{
			SetCursor(locker, texture, new Vector2(0.5f, 0.5f), CursorMode.Auto);
		}

		public void SetCursor(object locker, Texture2D texture, Vector2 hotspot, CursorMode mode)
		{
			if (m_locker != null && m_locker != locker)
			{
				return;
			}
			if (texture != null)
			{
				hotspot = new Vector2((float)texture.width * hotspot.x, (float)texture.height * hotspot.y);
			}
			else
			{
				texture = DefaultCursorTexture;
				if (texture != null)
				{
					hotspot = new Vector2((float)texture.width * DefaultCursorHotspot.x, (float)texture.height * DefaultCursorHotspot.y);
				}
			}
			m_locker = locker;
			if (m_texture != texture)
			{
				Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
				Cursor.SetCursor(texture, hotspot, mode);
				m_texture = texture;
			}
		}

		public void ResetCursor(object locker)
		{
			if (m_locker == locker)
			{
				m_locker = null;
				SetCursor(null, DefaultCursorTexture, DefaultCursorHotspot, CursorMode.Auto);
			}
		}
	}
}
