using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace July.Components;

[HtmlTargetElement("alert-box")]
public class AlertBox(IHtmlHelper htmlHelper) : Component(htmlHelper)
{
	public string Type { get; set; } = "info";
	public string Title { get; set; } = string.Empty;
}
