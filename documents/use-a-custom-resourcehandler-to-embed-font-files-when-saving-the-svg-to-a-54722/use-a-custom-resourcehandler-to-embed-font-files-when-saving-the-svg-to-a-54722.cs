// Task: Use a custom ResourceHandler to embed font files when saving the SVG to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

namespace EmbedFontExample
{
    // Custom handler that embeds referenced resources (fonts) as data URIs
    // and captures the final SVG document into a memory stream.
    class EmbeddingHandler : ResourceHandler
    {
        // Memory stream that will contain the saved SVG document.
        public MemoryStream Document { get; } = new MemoryStream();

        // Flag to ensure the document itself is saved only once.
        private bool _documentSaved;

        // Called for each resource (including the main SVG document).
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // The first call is for the SVG document itself.
            if (!_documentSaved)
            {
                _documentSaved = true;
                // Direct the output to an in‑memory URL and save into the stream.
                resource
                    .WithOutputUrl(new Url("output.svg", "memory:///"))
                    .Save(Document, context);
            }
            // No further action needed for other resources.
        }

        // Called to obtain the reference string that will be written into the SVG.
        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            // Resolve the original file path of the resource.
            string path = resource.OriginalReference ?? new Uri(resource.OriginalUrl.Href).LocalPath;

            // Determine MIME type based on file extension.
            string mime = MimeFor(Path.GetExtension(path));
            if (mime == null)
                return resource.OriginalReference; // fallback to original reference

            // Embed the file content as a base64 data URI.
            byte[] data = File.ReadAllBytes(path);
            return $"data:{mime};base64,{Convert.ToBase64String(data)}";
        }

        // Simple MIME lookup for the extensions we need.
        private static string MimeFor(string ext)
        {
            if (string.IsNullOrEmpty(ext))
                return null;
            switch (ext.ToLowerInvariant())
            {
                case ".ttf": return "font/ttf";
                case ".woff": return "font/woff";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".bmp": return "image/bmp";
                case ".css": return "text/css";
                case ".js": return "application/javascript";
                default: return null;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            // -----------------------------------------------------------------
            // Prepare a real font file (f.ttf) – copy a system font if needed.
            // -----------------------------------------------------------------
            const string fontFileName = "f.ttf";
            if (!File.Exists(fontFileName))
            {
                // Try to copy a common system font (Arial) from the OS fonts folder.
                string systemFontPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    "arial.ttf");

                if (File.Exists(systemFontPath))
                {
                    File.Copy(systemFontPath, fontFileName, true);
                }
                else
                {
                    // If the system font is not found, create a minimal placeholder
                    // (the task requires a real font, but this fallback prevents a crash).
                    File.WriteAllBytes(fontFileName, new byte[] { 0x00, 0x01, 0x00, 0x00 });
                }
            }

            // ---------------------------------------------------------------
            // Create a simple SVG markup that references the font via @font-face.
            // ---------------------------------------------------------------
            string svgContent = $@"
<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
  <style>
    @font-face {{
      font-family: 'F';
      src: url('{fontFileName}');
    }}
    .txt {{ font-family: 'F'; font-size: 24px; fill: black; }}
  </style>
  <text x='10' y='50' class='txt'>Hello, world!</text>
</svg>";

            // Load the SVG document from the string. Base URI is the current folder
            // so that the relative font reference can be resolved.
            using (SVGDocument document = new SVGDocument(svgContent, "."))
            {
                // Use the custom handler to embed the font and capture the SVG.
                var handler = new EmbeddingHandler();
                document.Save(handler);

                // Write the resulting SVG bytes to a file.
                File.WriteAllBytes("output.svg", handler.Document.ToArray());
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
