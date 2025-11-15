using System;
using System.Runtime.InteropServices;

namespace SDL2
{
	public static partial class SDL
	{
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SDL_CreateRenderer(IntPtr window,
			int index, uint flags);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_DestroyRenderer(IntPtr renderer);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_RenderClear(IntPtr renderer);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_RenderPresent(IntPtr renderer);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_RenderDrawPoint(IntPtr renderer,
			int x, int y);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SDL_RenderCopy(IntPtr renderer,
			IntPtr texture, IntPtr srcrect, IntPtr dstrect);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SDL_RenderCopyEx(IntPtr renderer,
			IntPtr texture, IntPtr srcrect, IntPtr dstrect,
			double angle, IntPtr center, uint flip);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_RenderDrawLine(IntPtr renderer,
			int x1, int y1, int x2, int y2);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SDL_RenderDrawRect(IntPtr renderer,
			IntPtr rect);
	}
}