// Task: Use a custom ResourceHandler to embed local JavaScript files when saving the SVG to a file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace EmbedJsExample
{
    // Custom handler that embeds JavaScript resources as data URIs.
    class MyHandler : ResourceHandler
    {
        private readonly string _outputPath;

        public MyHandler(string outputPath)
        {
            _outputPath = outputPath;
        }

        // Save non‑script resources using the default file‑system handler.
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            var fallback = new FileSystemResourceHandler(_outputPath);
            fallback.HandleResource(resource, context);
        }

        // For JavaScript resources return an embedded data URI, otherwise use the default reference.
        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            // Identify a JavaScript resource by its original reference (href).
            string reference = resource.OriginalReference ?? string.Empty;
            if (reference.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
            {
                // Resolve the script file relative to the current working directory.
                string scriptPath = reference;
                if (File.Exists(scriptPath))
                {
                    byte[] data = File.ReadAllBytes(scriptPath);
                    string base64 = Convert.ToBase64String(data);
                    return $"data:application/javascript;base64,{base64}";
                }
            }

            // Fallback to the standard file‑system handling for other resources.
            var fallback = new FileSystemResourceHandler(_outputPath);
            return fallback.HandleResourceReference(resource, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // -----------------------------------------------------------------
            // 1. Prepare a simple JavaScript file that will be referenced.
            // -----------------------------------------------------------------
            const string jsFileName = "script.js";
            File.WriteAllText(jsFileName, "console.log('Hello from embedded script');");

            // -----------------------------------------------------------------
            // 2. Create an SVG that references the local JavaScript file.
            // -----------------------------------------------------------------
            const string svgFileName = "test.svg";
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <script href=""script.js""></script>
  <rect width=""100"" height=""100"" fill=""red""/>
</svg>";
            File.WriteAllText(svgFileName, svgContent);

            // -----------------------------------------------------------------
            // 3. Load the SVG document.
            // -----------------------------------------------------------------
            using (var doc = new SVGDocument(svgFileName))
            {
                // -----------------------------------------------------------------
                // 4. Save the document using the custom resource handler.
                //    The handler will embed the JavaScript file into the saved SVG.
                // -----------------------------------------------------------------
                string outputDir = Directory.GetCurrentDirectory(); // same folder
                doc.Save(new MyHandler(outputDir));
            }

            Console.WriteLine("Saved test.svg with embedded JavaScript.");
        }
    }
}
