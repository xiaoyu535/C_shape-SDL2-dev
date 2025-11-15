using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDL2
{
	public class Texture : IDisposable
	{
		public IntPtr Handle { set; get; }
		public Texture(IntPtr handle)
		{
			this.Handle = handle;
		}
		public void Dispose()
		{
			if (Handle != IntPtr.Zero)
			{
				SDL.SDL_DestroyTexture(Handle);
			}
		}
	}
	public class Surface : IDisposable
	{
		public IntPtr Handle { set; get; }
		public Surface(IntPtr handle)
		{
			this.Handle = handle;
		}
		public void Dispose()
		{
			if (Handle != IntPtr.Zero)
			{
				SDL.SDL_FreeSurface(Handle);
			}
		}
	}
}
