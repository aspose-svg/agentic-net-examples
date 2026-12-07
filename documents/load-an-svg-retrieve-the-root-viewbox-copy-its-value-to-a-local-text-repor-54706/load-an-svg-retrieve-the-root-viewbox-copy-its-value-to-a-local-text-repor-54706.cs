// Task: Load an SVG, retrieve the root viewBox, copy its value to a local text report, and save the report.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the SVG file that exists in the sandbox
        const string inputSvgPath = "input.svg";
        // Path for the text report that will be created
        const string reportPath = "viewbox_report.txt";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputSvgPath))
        {
            // Access the root <svg> element
            SVGSVGElement rootSvg = document.RootElement;

            // Retrieve the value of the viewBox attribute
            // (Element.GetAttribute is part of the DOM API)
            string viewBox = rootSvg.GetAttribute("viewBox");

            // Write the viewBox value to a text file
            File.WriteAllText(reportPath, viewBox ?? string.Empty);
        }

        // Inform the user about the created report
        Console.WriteLine($"Saved {reportPath}");
    }
}
