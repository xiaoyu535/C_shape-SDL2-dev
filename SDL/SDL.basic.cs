using System;
using System.Runtime.InteropServices;

namespace SDL2
{
	public static class SDLSystem
	{
		//是否初始化
		private static bool isInit = false;
		public enum Flag
		{
			SDL_INIT_TIMER = 0x00000001,
			SDL_INIT_AUDIO = 0x00000010,
			SDL_INIT_VIDEO = 0x00000020,
			SDL_INIT_JOYSTICK = 0x00000200,
			SDL_INIT_HAPTIC = 0x00001000,
			SDL_INIT_GAMECONTROLLER = 0x00002000,
			SDL_INIT_EVENTS = 0x00004000,
			SDL_INIT_SENSOR = 0x00008000,
			SDL_INIT_NOPARACHUTE = 0x00100000,
			SDL_INIT_EVERYTHING =
				(SDL_INIT_TIMER | SDL_INIT_AUDIO |
				SDL_INIT_VIDEO | SDL_INIT_EVENTS |
				SDL_INIT_JOYSTICK | SDL_INIT_HAPTIC |
				SDL_INIT_GAMECONTROLLER | SDL_INIT_SENSOR)
		}

		public static void Init(Flag flag)
		{
			SDL.SDL_Init((uint)flag);
			isInit = true;
		}

		public static void Quit()
		{
			if (isInit)
			{
				isInit = false;
				SDL.SDL_Quit();
			}
		}

		// 静态构造函数，在程序退出时自动调用Quit
		static SDLSystem()
		{
			// 注册应用程序退出事件
			AppDomain.CurrentDomain.ProcessExit += (s, e) => Quit();
		}
	}

	public class Window : IDisposable
	{
		public enum Flag
		{
			WINDOW_FULLSCREEN = 0x00000001,         /**< fullscreen window */
			WINDOW_OPENGL = 0x00000002,             /**< window usable with OpenGL context */
			WINDOW_SHOWN = 0x00000004,              /**< window is visible */
			WINDOW_HIDDEN = 0x00000008,             /**< window is not visible */
			WINDOW_BORDERLESS = 0x00000010,         /**< no window decoration */
			WINDOW_RESIZABLE = 0x00000020,          /**< window can be resized */
			WINDOW_MINIMIZED = 0x00000040,          /**< window is minimized */
			WINDOW_MAXIMIZED = 0x00000080,          /**< window is maximized */
			WINDOW_MOUSE_GRABBED = 0x00000100,      /**< window has grabbed mouse input */
			WINDOW_INPUT_FOCUS = 0x00000200,        /**< window has input focus */
			WINDOW_MOUSE_FOCUS = 0x00000400,        /**< window has mouse focus */
			WINDOW_FULLSCREEN_DESKTOP = (WINDOW_FULLSCREEN | 0x00001000),
			WINDOW_FOREIGN = 0x00000800,            /**< window not created by SDL */
			WINDOW_ALLOW_HIGHDPI = 0x00002000,      /**< window should be created in high-DPI mode if supported.
													 On macOS NSHighResolutionCapable must be set true in the
													 application's Info.plist for this to have any effect. */
			WINDOW_MOUSE_CAPTURE = 0x00004000,   /**< window has mouse captured (unrelated to MOUSE_GRABBED) */
			WINDOW_ALWAYS_ON_TOP = 0x00008000,   /**< window should always be above others */
			WINDOW_SKIP_TASKBAR = 0x00010000,   /**< window should not be added to the taskbar */
			WINDOW_UTILITY = 0x00020000,   /**< window should be treated as a utility window */
			WINDOW_TOOLTIP = 0x00040000,   /**< window should be treated as a tooltip */
			WINDOW_POPUP_MENU = 0x00080000,   /**< window should be treated as a popup menu */
			WINDOW_KEYBOARD_GRABBED = 0x00100000,   /**< window has grabbed keyboard input */
			WINDOW_VULKAN = 0x10000000,   /**< window usable for Vulkan surface */
			WINDOW_METAL = 0x20000000,   /**< window usable for Metal view */

			WINDOW_INPUT_GRABBED = WINDOW_MOUSE_GRABBED /**< equivalent to WINDOW_MOUSE_GRABBED for compatibility */

		}
		public enum PosFlag
		{
			WINDOWPOS_CENTERED = 0x2FFF0000,
			WINDOWPOS_UNDEFINED = 0x1FFF0000,
		}
		private IntPtr _handle;
		public IntPtr Handle { get { return _handle; } }

		public Window(string title, int width, int height,
			Flag flag = Flag.WINDOW_SHOWN)
		{
			_handle = SDL.SDL_CreateWindow(title,
				(int)PosFlag.WINDOWPOS_CENTERED,
				(int)PosFlag.WINDOWPOS_CENTERED, width, height,
				(uint)flag);
			if (_handle == IntPtr.Zero)
			{
				throw new Exception("创建窗口失败");
			}
		}
		public string Title
		{
			get
			{
				return Marshal.PtrToStringAnsi(SDL.SDL_GetWindowTitle(_handle));
			}
			set
			{
				SDL.SDL_SetWindowTitle(_handle, value);
			}
		}
		public (int width, int height) Size
		{
			get
			{
                SDL.SDL_GetWindowSize(_handle, out int w, out int h);
                return (w, h);
			}
			set
			{
				SDL.SDL_SetWindowSize(_handle, value.width, value.height);
			}
		}
		public bool FullScreen
		{
			get
			{
				return (SDL.SDL_GetWindowFlags(_handle) &
				(uint)Flag.WINDOW_FULLSCREEN) != 0; ;
			}
			set
			{
				uint flags = value ?
				(uint)Flag.WINDOW_FULLSCREEN : 0;
				SDL.SDL_SetWindowFullscreen(_handle,
					flags);
			}
		}
		public void Destory()
        {
			if (_handle != IntPtr.Zero)
			{
				SDL.SDL_DestroyWindow(_handle);
				_handle = IntPtr.Zero;
			}
		}
		public void Dispose()
		{
			Destory();
		}
	}

	public class Renderer : IDisposable
	{
		public enum SDL_RendererFlip
		{
			SDL_FLIP_NONE = 0x00000000,     /**< Do not flip */
			SDL_FLIP_HORIZONTAL = 0x00000001,    /**< flip horizontally */
			SDL_FLIP_VERTICAL = 0x00000002     /**< flip vertically */
		}
		public enum Flag
		{
			RENDERER_SOFTWARE = 0x00000001,         /**< The renderer is a software fallback */
			RENDERER_ACCELERATED = 0x00000002,      /**< The renderer uses hardware
													 acceleration */
			RENDERER_PRESENTVSYNC = 0x00000004,     /**< Present is synchronized
													 with the refresh rate */
			RENDERER_TARGETTEXTURE = 0x00000008     /**< The renderer supports*/
		}
		private IntPtr _handle;
		public IntPtr Handle { get { return _handle; } }
		public Renderer(Window window, Flag flag = Flag.RENDERER_ACCELERATED)
		{
			_handle = SDL.SDL_CreateRenderer(window.Handle, -1, (uint)flag);
		}
		public void RenderCopy(IntPtr texture, IntPtr srcrect, IntPtr dstrect)
		{
			SDL.SDL_RenderCopy(_handle, texture, srcrect, dstrect);
		}
		public void RenderCopyEx(IntPtr texture, IntPtr srcrect,
			IntPtr dstrect, float angle, IntPtr center, SDL_RendererFlip flip)
		{
			SDL.SDL_RenderCopyEx(_handle, texture, srcrect,
				dstrect, angle, center, (uint)flip);
		}
		public void RenderUpdate()
		{
			SDL.SDL_RenderPresent(_handle);
		}
		public void Dispose()
		{
			if (_handle != IntPtr.Zero)
			{
				SDL.SDL_DestroyRenderer(_handle);
				_handle = IntPtr.Zero;
			}
		}
	}
}