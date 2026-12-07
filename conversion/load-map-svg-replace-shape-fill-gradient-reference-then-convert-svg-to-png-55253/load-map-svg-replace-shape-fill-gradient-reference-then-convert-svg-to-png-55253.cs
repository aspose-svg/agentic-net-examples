// Task: Load map.svg, replace shape fill gradient reference, then convert SVG to PNG using
//       Converter.ConvertSVG, save map_final.png.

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
        const string inputFile = "map.svg";
        const string outputFile = "map_final.png";

        // Ensure the source SVG exists; create a simple example if it does not.
        if (!File.Exists(inputFile))
        {
            string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <linearGradient id='grad1' x1='0%' y1='0%' x2='100%' y2='0%'>
      <stop offset='0%' stop-color='#ff0000'/>
      <stop offset='100%' stop-color='#0000ff'/>
    </linearGradient>
  </defs>
  <rect x='10' y='10' width='180' height='180' fill='url(#grad1)'/>
</svg>";
            File.WriteAllText(inputFile, sampleSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Old and new gradient references
            const string oldGradientRef = "url(#grad1)";
            const string newGradientRef = "url(#newBrandGradient)";

            // Ensure a <defs> element exists
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Create a new linear gradient definition
            Element newGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            newGradient.SetAttribute("id", "newBrandGradient");
            newGradient.SetAttribute("x1", "0%");
            newGradient.SetAttribute("y1", "0%");
            newGradient.SetAttribute("x2", "100%");
            newGradient.SetAttribute("y2", "0%");

            // First color stop
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "#1a237e");

            // Second color stop
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "#26c6da");

            newGradient.AppendChild(stop1);
            newGradient.AppendChild(stop2);
            defs.AppendChild(newGradient);

            // Replace fill attributes that reference the old gradient
            foreach (Element element in document.QuerySelectorAll("[fill]"))
            {
                string fill = element.GetAttribute("fill")?.Trim();
                if (fill == oldGradientRef)
                {
                    element.SetAttribute("fill", newGradientRef);
                }
            }

            // Set up PNG conversion options (default format is PNG)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the edited SVG to PNG
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
