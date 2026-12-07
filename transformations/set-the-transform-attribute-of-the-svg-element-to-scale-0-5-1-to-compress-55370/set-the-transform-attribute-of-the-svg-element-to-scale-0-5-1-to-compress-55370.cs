// Task: Set the transform attribute of the <svg> element to "scale(0.5,1)" to compress width while keeping
//       height unchanged; load or create the SVG document, apply the change to an attached shape, and save a
//       local SVG file.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG (exists in the sandbox). If it does not exist,
        // the program will create a new empty document instead.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document if the file is present; otherwise create a new one.
        using (SVGDocument document = File.Exists(inputPath)
            ? new SVGDocument(inputPath)
            : new SVGDocument())
        {
            // Root <svg> element of the document.
            SVGSVGElement svgRoot = document.RootElement;

            // Apply a non‑uniform scale to compress the width (0.5) while keeping height (1).
            svgRoot.SetAttribute("transform", "scale(0.5,1)");

            // Save the modified SVG to the working directory.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
