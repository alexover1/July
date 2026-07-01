using Microsoft.AspNetCore.Mvc.Rendering;

namespace July.Components;

public class AlertBox(IHtmlHelper htmlHelper) : Component(htmlHelper)
{
	public string Type { get; set; } = "success";
	public string Title { get; set; } = string.Empty;
}
