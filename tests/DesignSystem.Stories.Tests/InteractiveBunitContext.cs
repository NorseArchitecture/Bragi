using Bunit;
using Bunit.Rendering;
using Microsoft.AspNetCore.Components;

namespace Norse.DesignSystem.Stories.Tests;

// Every platform form reads RendererInfo (Disabled="!CanSubmit", and the base's submit gate), and bUnit
// throws MissingRendererInfoException until one is set. It cannot be set in a constructor: setting it
// creates the renderer, which locks the service provider before the test registers its services. So
// it is applied on render, through bUnit's virtual Render overloads (the parameter-builder overload
// routes through the fragment one). Interactive is the state a form is in once Blazor boots; a
// static-render test derives from BunitContext directly, since this base would overwrite its choice.
public abstract class InteractiveBunitContext : BunitContext
{
	public override IRenderedComponent<TComponent> Render<TComponent>(RenderFragment renderFragment)
	{
		SetRendererInfo(new("Server", true));
		return base.Render<TComponent>(renderFragment);
	}

	public override IRenderedComponent<ContainerFragment> Render(RenderFragment renderFragment)
	{
		SetRendererInfo(new("Server", true));
		return base.Render(renderFragment);
	}

	// Mirrors storyDriver.js: fill every text input the story exposes, in order. The driver also skips
	// disabled inputs; callers with a read-only display field target the editable one directly.
	protected static void Fill<TComponent>(IRenderedComponent<TComponent> story, params string[] values)
		where TComponent : IComponent
	{
		var inputs = story.FindAll("fluent-text-input");
		for (var index = 0; index < values.Length; index++)
			inputs[index].Change(values[index]);
	}
}
