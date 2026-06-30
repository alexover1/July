using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace July.Components;

public abstract class Component : TagHelper
{
	private readonly IHtmlHelper _htmlHelper;

	protected Component(IHtmlHelper htmlHelper)
	{
		_htmlHelper = htmlHelper;
	}

	[ViewContext]
	[HtmlAttributeNotBound]
	public ViewContext ViewContext { get; set; } = null!;

	[HtmlAttributeNotBound]
	public IHtmlContent ChildContent { get; set; } = null!;

	// Defines where to look for the view.
	// Default convention looks in the standard Shared folder: ~/Views/Shared/Components/{ClassName}.cshtml
	// Override this property in derived classes if you want a custom path.
	protected virtual string ViewName => $"Components/{GetType().Name}";

	public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
	{
		// Contextualize the HTML helper so it knows about the current request/view.
		if (_htmlHelper is IViewContextAware viewContextAware)
		{
			viewContextAware.Contextualize(ViewContext);
		}

		// Extract and store the inner HTML of the custom tag.
		ChildContent = await output.GetChildContentAsync();

		// Render the corresponding .cshtml view, passing 'this' (the component itself) as the model.
		var content = await _htmlHelper.PartialAsync(ViewName, this);

		// Remove the output custom tag wrapper (e.g., <alert-box> is removed).
		output.TagName = null;

		// Output the rendered Razor view content.
		output.Content.SetHtmlContent(content);
	}
}
