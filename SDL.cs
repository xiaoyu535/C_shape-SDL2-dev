using System;
using System.Runtime.InteropServices;

namespace SDL2
{
	public static partial class SDL
	{
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int SDL_Init(uint flags);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_Quit();
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_Delay(uint ms);

	}
}