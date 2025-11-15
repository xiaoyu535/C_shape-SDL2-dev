using System;
using System.Runtime.InteropServices;

namespace SDL2
{
	public static partial class SDL
	{
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SDL_CreateTexture(IntPtr renderer,
														uint format, int access,
														int w, int h);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void IMG_LoadTexture(IntPtr renderer, string file);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_DestroyTexture(IntPtr texture);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_FreeSurface(IntPtr surface);
	}
}