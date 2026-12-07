// Task: Load an SVG, edit radialGradient stop-color values to update the middle stop to hexadecimal #00FFFF,
//       then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the radial gradient by its ID.
            Element radialGradient = document.QuerySelector("radialGradient#radialGradient1");
            if (radialGradient == null)
                throw new InvalidOperationException("Radial gradient with ID 'radialGradient1' not found.");

            // Get all <stop> elements inside the gradient.
            var stops = radialGradient.QuerySelectorAll("stop");
            int count = stops.Length;

            if (count < 2)
                throw new InvalidOperationException("The gradient does not contain enough stop elements.");

            // If there are exactly two stops, insert a new middle stop.
            if (count == 2)
            {
                const string svgNs = "http://www.w3.org/2000/svg";

                // Create the new stop element.
                SVGStopElement newStop = (SVGStopElement)document.CreateElementNS(svgNs, "stop");
                newStop.SetAttribute("offset", "50%");
                newStop.SetAttribute("stop-color", "#00FFFF");

                // Insert it before the second existing stop.
                Element secondStop = (Element)stops[1];
                radialGradient.InsertBefore(newStop, secondStop);
            }
            else
            {
                // Modify the existing middle stop.
                int middleIndex = count / 2;
                Element middleStop = (Element)stops[middleIndex];
                middleStop.SetAttribute("stop-color", "#00FFFF");
            }

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
