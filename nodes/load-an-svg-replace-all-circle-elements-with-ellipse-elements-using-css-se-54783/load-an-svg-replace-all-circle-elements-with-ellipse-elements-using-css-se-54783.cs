// Task: Load an SVG, replace all <circle> elements with <ellipse> elements using CSS selector "circle", and
//       save the output.

// Program.cs
// Loads an SVG file, replaces every <circle> with an equivalent <ellipse>, and saves the result.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the edited SVG output
        const string outputPath = "output.svg";

        // SVG namespace URI used when creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all <circle> elements in the document
            NodeList circles = document.QuerySelectorAll("circle");

            // Iterate over a snapshot of the list (we will modify the DOM while iterating)
            foreach (Node node in circles)
            {
                // Cast the node to its concrete type
                SVGCircleElement circle = node as SVGCircleElement;
                if (circle == null) continue;

                // Create a new <ellipse> element
                SVGEllipseElement ellipse = (SVGEllipseElement)document.CreateElementNS(SvgNamespace, "ellipse");

                // Transfer geometry attributes (center and radius)
                ellipse.Cx.BaseVal.Value = circle.Cx.BaseVal.Value;
                ellipse.Cy.BaseVal.Value = circle.Cy.BaseVal.Value;
                ellipse.Rx.BaseVal.Value = circle.R.BaseVal.Value;
                ellipse.Ry.BaseVal.Value = circle.R.BaseVal.Value;

                // Preserve the element's id (if any)
                if (!string.IsNullOrEmpty(circle.Id))
                {
                    ellipse.Id = circle.Id;
                }

                // Preserve other presentation attributes
                foreach (string attrName in circle.GetAttributeNames())
                {
                    // Skip the geometry attributes already handled
                    if (attrName == "cx" || attrName == "cy" || attrName == "r") continue;
                    string value = circle.GetAttribute(attrName);
                    ellipse.SetAttribute(attrName, value);
                }

                // Insert the new ellipse into the same parent as the circle
                Node parentNode = circle.ParentNode;
                if (parentNode is Element parentElement)
                {
                    parentElement.AppendChild(ellipse);
                }

                // Remove the original circle from the DOM
                circle.Remove();
            }

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
