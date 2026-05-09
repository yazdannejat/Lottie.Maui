using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Lottie.Maui
{
    public static class AnimationViewExtensions
    {
        public static async Task<Stream> GetStreamFromAssembly(this AnimationView animationView)
        {
            if (animationView == null)
                throw new ArgumentNullException(nameof(animationView));

            if (animationView.Animation is string embeddedAnimation)
            {
                Assembly assembly = null;
                string resourceName = null;

                if (embeddedAnimation.StartsWith("resource://", StringComparison.OrdinalIgnoreCase))
                {
                    var uri = new Uri(embeddedAnimation);

                    var parts = uri.OriginalString.Substring(11).Split('?');
                    resourceName = parts.First();

                    if (parts.Length > 1)
                    {
                        var name = Uri.UnescapeDataString(uri.Query.Substring(10));
                        var assemblyName = new AssemblyName(name);
                        assembly = Assembly.Load(assemblyName);
                    }

                    if (assembly == null)
                    {
                        var callingAssemblyMethod = typeof(Assembly).GetTypeInfo().GetDeclaredMethod("GetCallingAssembly");
                        assembly = (Assembly)callingAssemblyMethod.Invoke(null, Array.Empty<object>());
                    }
                }

                if (assembly == null)
                    assembly = Application.Current.GetType().Assembly;

                if (string.IsNullOrEmpty(resourceName))
                    resourceName = embeddedAnimation;
                var filename = $"{assembly.GetName().Name}.{resourceName}";
                var stream = await FileSystem.OpenAppPackageFileAsync(resourceName);//assembly.GetManifestResourceStream(filename);

                if (stream == null)
                {
                    return null;
                    //throw new FileNotFoundException("Cannot find file.", embeddedAnimation);
                }
                //var s = stream.Result;
                //using var reader = new StreamReader(s);

                //var content = reader.ReadToEnd();
                //var reader = new StreamReader(stream);
                //var content = reader.ReadToEnd();

                return stream;
                //return stream.Result;
                //return content;
            }
            return null;
        }
    }
}
