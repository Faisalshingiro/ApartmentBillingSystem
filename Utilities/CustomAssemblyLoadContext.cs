using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

namespace ApartmentBillingSystem.Utilities
{
    public class CustomAssemblyLoadContext : AssemblyLoadContext, IDisposable
    {
        private IntPtr _nativeDllHandle = IntPtr.Zero;

        public CustomAssemblyLoadContext() : base("DinkToPdfAssemblyLoadContext", isCollectible: true)
        {
        }

        public void LoadUnmanagedLibrary(string absolutePath)
        {
            if (string.IsNullOrEmpty(absolutePath))
                throw new ArgumentNullException(nameof(absolutePath));

            if (!File.Exists(absolutePath))
            {
                throw new FileNotFoundException($"The required library could not be found at: {absolutePath}");
            }

            try
            {
                _nativeDllHandle = NativeLibrary.Load(absolutePath);
                if (_nativeDllHandle == IntPtr.Zero)
                {
                    throw new InvalidOperationException($"Failed to load native library: {absolutePath}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error loading native library: {ex.Message}", ex);
            }
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            return _nativeDllHandle;
        }

        protected override Assembly Load(AssemblyName assemblyName)
        {
            return null; // Let the default context handle managed assemblies
        }

        public void Dispose()
        {
            if (_nativeDllHandle != IntPtr.Zero)
            {
                try
                {
                    NativeLibrary.Free(_nativeDllHandle);
                }
                catch
                {
                    // Suppress exceptions during disposal
                }
                _nativeDllHandle = IntPtr.Zero;
            }
        }
    }
}
