// Task: Read design.svg, add new radial gradient, repoint circle fill, render to PNG via
//       Converter.ConvertSVG, save design_png.png.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        const string sourcePath = "design.svg";
        const string outputPath = "design_png.png";

        // Ensure the source SVG exists; create a simple one if it does not.
        if (!File.Exists(sourcePath))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                                      <circle id='circle1' cx='100' cy='100' r='50' fill='red' />
                                  </svg>";
            File.WriteAllText(sourcePath, minimalSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            const string svgNs = "http://www.w3.org/2000/svg";

            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create (or reuse) a <defs> element and add it to the root
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(svgNs, "defs");
            svgRoot.AppendChild(defs);

            // Create a new radial gradient
            SVGRadialGradientElement radial = (SVGRadialGradientElement)document.CreateElementNS(svgNs, "radialGradient");
            radial.Id = "NewRadial";
            radial.Cx.BaseVal.ValueAsString = "0.5";
            radial.Cy.BaseVal.ValueAsString = "0.5";
            radial.R.BaseVal.ValueAsString = "0.5";
            defs.AppendChild(radial);

            // Add two color stops to the gradient
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(svgNs, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "yellow");
            radial.AppendChild(stop1);

            SVGStopElement stop2 = (SVGStopElement)document.CreateElementNS(svgNs, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "red");
            radial.AppendChild(stop2);

            // Find the circle to modify (assumes an element with id="circle1" exists)
            SVGCircleElement circle = document.GetElementById("circle1") as SVGCircleElement;
            if (circle != null)
            {
                // Repoint the circle's fill to the new gradient
                circle.SetAttribute("fill", "url(#NewRadial)");
            }

            // Prepare PNG save options
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the edited SVG to PNG
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine("Saved design_png.png");
    }
}
