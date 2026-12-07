// Task: Ensure @font-face src points to local .otf file, render subtitles, then save SVG.

// Program.cs
using System;
using System.IO;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // 1. Locate a real .otf font file (fallback to .ttf) in the system fonts folder.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string fontPath = Directory.GetFiles(fontsFolder, "*.otf").FirstOrDefault()
                         ?? Directory.GetFiles(fontsFolder, "*.ttf").FirstOrDefault();

        if (fontPath == null)
            throw new FileNotFoundException("No .otf or .ttf font file found in the system fonts folder.");

        // 2. Copy the font to the working directory with a known name.
        string localFontFile = "customfont" + Path.GetExtension(fontPath).ToLowerInvariant();
        File.Copy(fontPath, localFontFile, overwrite: true);

        // 3. Build a minimal SVG markup that defines @font-face pointing to the local font file,
        //    adds a style rule for <text>, and places a subtitle text element.
        string svgContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""400"" height=""100"">
  <defs>
    <style type=""text/css""><![CDATA[
      @font-face {{
        font-family: 'CustomFont';
        src: url('{localFontFile}');
      }}
      text {{
        fill: navy !important;
        font-size: 24px !important;
        font-family: 'CustomFont' !important;
      }}
    ]]></style>
  </defs>
  <text x=""10"" y=""60"">Subtitle Example</text>
</svg>";

        // 4. Write the SVG markup to a temporary file.
        string tempSvgPath = "temp.svg";
        File.WriteAllText(tempSvgPath, svgContent);

        // 5. Load the temporary SVG with Aspose.SVG, then save it as the final output.
        using (SVGDocument document = new SVGDocument(tempSvgPath))
        {
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }

        // Clean up the temporary file (optional).
        File.Delete(tempSvgPath);
    }
}
