// Task: Load an SVG, add an @font-face rule referencing a local font folder, apply the font to text, and
//       save the SVG with its local font resources through a resource handler.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using Aspose.Svg.Services;
using Url = Aspose.Svg.Url;

class MyHandler : ResourceHandler
{
    private bool _firstResource = true;

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // The first resource is the SVG document itself.
        if (_firstResource)
        {
            _firstResource = false;
            var outputUrl = new Url("output.svg", "memory:///");
            using (var stream = new FileStream("output.svg", FileMode.Create, FileAccess.Write))
            {
                resource.WithOutputUrl(outputUrl).Save(stream, context);
            }
        }
        else
        {
            // Save other resources (fonts, images) next to the SVG file.
            string sourceReference = resource.OriginalReference ?? string.Empty;
            string fileName = Path.GetFileName(sourceReference);
            if (string.IsNullOrEmpty(fileName))
                fileName = Guid.NewGuid().ToString() + ".bin";

            var outputUrl = new Url(fileName, "memory:///");
            using (var stream = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                resource.WithOutputUrl(outputUrl).Save(stream, context);
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Prepare a real font file (copy from system fonts to the working folder)
        // -----------------------------------------------------------------
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFont = Path.Combine(fontsFolder, "arial.ttf");

        if (!File.Exists(sourceFont))
        {
            // Fallback: pick any .ttf file from the system fonts folder
            string[] ttfFiles = Directory.GetFiles(fontsFolder, "*.ttf");
            if (ttfFiles.Length == 0)
                throw new Exception("No TrueType font found in the system fonts folder.");

            sourceFont = ttfFiles[0];
        }

        string destFont = "f.ttf";
        File.Copy(sourceFont, destFont, true);

        // -----------------------------------------------------------------
        // 2. Build a minimal SVG markup that references the copied font
        // -----------------------------------------------------------------
        string svgMarkup = @"
<svg xmlns='http://www.w3.org/2000/svg' width='300' height='100'>
  <style>
    @font-face { font-family: F; src: url('f.ttf'); }
    text { font-family: F; fill: navy; font-size: 24px; }
  </style>
  <text x='10' y='50'>Sample Text</text>
</svg>";

        // -----------------------------------------------------------------
        // 3. Configure Aspose.SVG to look for fonts in the current folder
        // -----------------------------------------------------------------
        var configuration = new Configuration();
        configuration.GetService<IUserAgentService>()
                     .FontsSettings
                     .SetFontsLookupFolder(Directory.GetCurrentDirectory());

        // -----------------------------------------------------------------
        // 4. Load the SVG document from the markup string using the configuration
        // -----------------------------------------------------------------
        using (var document = new SVGDocument(svgMarkup, ".", configuration))
        {
            // -----------------------------------------------------------------
            // 5. Save the document together with its resources via a custom handler
            // -----------------------------------------------------------------
            document.Save(new MyHandler());
        }

        Console.WriteLine("Saved output.svg");
    }
}
