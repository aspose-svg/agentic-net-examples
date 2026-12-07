// Task: Transform an SVG diagram with embedded fonts to pure vector paths by enabling
//       SVGSaveOptions.VectorizeText and save the SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Configure Aspose.SVG to look for fonts in the system fonts folder.
        using var cfg = new Configuration();
        cfg.GetService<IUserAgentService>()
           .FontsSettings
           .SetFontsLookupFolder(Environment.GetFolderPath(Environment.SpecialFolder.Fonts));

        // Ensure a real font file exists for the @font-face rule.
        // Copy a known system font (e.g., arial.ttf) to the working directory as "myfont.ttf".
        string systemFontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(systemFontsDir, "arial.ttf");
        string targetFontPath = "myfont.ttf";

        if (File.Exists(sourceFontPath) && !File.Exists(targetFontPath))
        {
            File.Copy(sourceFontPath, targetFontPath, overwrite: true);
        }

        // Load the SVG document that contains text.
        using var document = new SVGDocument("input.svg", cfg);

        // Embed the font via an @font-face rule inside a <style> element.
        var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        style.TextContent = "@font-face { font-family: 'MyFont'; src: url('myfont.ttf'); }";
        document.RootElement.AppendChild(style);

        // Set the save options to vectorize all text elements.
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        // Save the transformed SVG – all text will be converted to <path> outlines.
        document.Save("output.svg", saveOptions);
    }
}
