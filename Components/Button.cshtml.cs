using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace July.Components;

[HtmlTargetElement("btn")]
public class Button(IHtmlHelper htmlHelper) : Component(htmlHelper)
{
	public string Type { get; set; } = "success";

	protected override string ViewName => "~/Button.cshtml";
}
