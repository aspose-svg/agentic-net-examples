// Task: Read layout.svg, edit radial gradient colors, then render to PNG using Converter.ConvertSVG, save
//       layout_render.png.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string inputPath = "layout.svg";
        const string outputPath = "layout_render.png";

        // Ensure a sample SVG with a radial gradient exists
        if (!File.Exists(inputPath))
        {
            string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='300' height='200'>
  <defs>
    <radialGradient id='myRG' cx='0.5' cy='0.5' r='0.9' fx='0.5' fy='0.5' spreadMethod='pad'>
      <stop offset='0%' stop-color='BISQUE' />
      <stop offset='60%' stop-color='CADETBLUE' />
    </radialGradient>
  </defs>
  <rect x='20' y='20' width='260' height='160' fill='url(#myRG)' stroke='#222222' stroke-width='2'/>
</svg>";
            File.WriteAllText(inputPath, sampleSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the radial gradient (by id or tag)
            Element gradient = document.QuerySelector("radialGradient#myRG");
            if (gradient != null)
            {
                // Update stop colors
                foreach (Element stop in gradient.QuerySelectorAll("stop"))
                {
                    string offset = stop.GetAttribute("offset")?.Trim();
                    if (offset == "0%")
                        stop.SetAttribute("stop-color", "red");
                    else if (offset == "60%")
                        stop.SetAttribute("stop-color", "blue");
                }
            }

            // Prepare PNG save options (default format is PNG)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the edited SVG to PNG
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
