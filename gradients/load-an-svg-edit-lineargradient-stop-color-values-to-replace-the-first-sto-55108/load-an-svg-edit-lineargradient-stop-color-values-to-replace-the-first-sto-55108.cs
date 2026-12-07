// Task: Load an SVG, edit linearGradient stop-color values to replace the first stop with hexadecimal
//       #FF0000, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <stop> element inside any <linearGradient>.
            var stops = document.QuerySelectorAll("linearGradient stop");
            if (stops.Length > 0)
            {
                Element firstStop = (Element)stops[0];

                // Replace its stop-color with the required hex value.
                firstStop.SetAttribute("stop-color", "#FF0000");
            }

            // Save the modified SVG to a new file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
