namespace SDL2
{
	public struct SDL_Rect
	{
		public int x, y, w, h;
		public SDL_Rect(int x, int y, int w, int h)
		{
			this.x = x; this.y = y;
			this.w = w; this.h = h;
		}

		public static SDL_Rect operator +(SDL_Rect a, SDL_Rect b)
		{
			return new SDL_Rect(a.x + b.x, a.y + b.y, a.w + b.w, a.h + b.h);
		}
		public static SDL_Rect operator -(SDL_Rect a, SDL_Rect b)
		{
			return new SDL_Rect(a.x - b.x, a.y - b.y, a.w - b.w, a.h - b.h);
		}
		public static SDL_Rect operator *(SDL_Rect a, int b)
		{
			return new SDL_Rect(a.x * b, a.y * b, a.w * b, a.h * b);
		}
		public static SDL_Rect operator /(SDL_Rect a, int b)
		{
			return new SDL_Rect(a.x / b, a.y / b, a.w / b, a.h / b);
		}
	}
}
