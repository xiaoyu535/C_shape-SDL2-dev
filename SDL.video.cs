using System;
using System.Runtime.InteropServices;

namespace SDL2
{
	public static partial class SDL
	{
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SDL_CreateWindow(string title,
			int x, int y, int w, int h, uint flags);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_DestroyWindow(IntPtr window);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_SetWindowFullscreen(IntPtr window,
			uint flags);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern uint SDL_GetWindowFlags(IntPtr window);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr SDL_GetWindowTitle(IntPtr window);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_SetWindowTitle(IntPtr window, 
			string title);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_GetWindowSize(IntPtr window,
			out int w, out int h);
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern void SDL_SetWindowSize(IntPtr window, int w, int h);
	}
}