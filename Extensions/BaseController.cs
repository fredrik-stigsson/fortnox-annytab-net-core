using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Annytab.Fortnox.Controllers;

// A base controller
public abstract class BaseController : Controller {

    #region Variables

    private readonly IRazorViewEngine view_engine;

    #endregion

    // Create a new instance
    public BaseController(IRazorViewEngine view_engine) {

        // Set values for instance variables
        this.view_engine = view_engine;

    } // End of the constructor

    // Render a view to a string from an absolute view_path
    public async Task<string> RenderViewToString(string view_path, ViewDataDictionary view_data)
    {
        // Create the string to return
        string html = "";

        using (StringWriter sw = new StringWriter()) {

            // Find the view
            ViewEngineResult result = this.view_engine.GetView("", view_path, false);

            // Create the view context
            ViewContext view_context = new ViewContext(this.ControllerContext, result?.View!, view_data, this.TempData, sw, new HtmlHelperOptions());

            // Render the view
            await result?.View?.RenderAsync(view_context)!;

            // Get the string
            html = sw.ToString();
        }

        // Return the string
        return html;

    } // End of the RenderViewToString method

    // Render a view to a stream from an absolute view path
    public async Task RenderViewToStream(string view_path, ViewDataDictionary view_data, Stream stream) {

        // Create a stream writer
        using (StreamWriter sw = new StreamWriter(stream, Encoding.UTF8, 1024, true)) {

            // Find the view
            ViewEngineResult result = this.view_engine.GetView("", view_path, false);

            // Create the view context
            ViewContext view_context = new ViewContext(this.ControllerContext, result?.View!, view_data, this.TempData, sw, new HtmlHelperOptions());

            // Render the view
            await result?.View?.RenderAsync(view_context)!;
        }

    } // End of the RenderViewToStream method

} // End of the class
