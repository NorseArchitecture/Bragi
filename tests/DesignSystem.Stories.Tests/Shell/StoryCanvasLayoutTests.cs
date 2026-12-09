using Bunit;
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FluentUI.AspNetCore.Components;
using Norse.AuthN.Components.FluentUI;
using Norse.AuthN.Components.FluentUI.Manage;
using Norse.DesignSystem.Stories.Shell;

namespace Norse.DesignSystem.Stories.Tests.Shell;

/// <summary>
///     The canvas guard. BlazingStory applies its default layout through a <see cref="LayoutView" />, so these
///     facts compose the layout the same way; <c>StoryCatalog.RenderStory</c> renders a template alone and
///     never applies it.
/// </summary>
public sealed class StoryCanvasLayoutTests : InteractiveBunitContext
{
	const string
		CanvasMove = "iframe.html?viewMode=story&id=authentication-login--default&args=&globals=",
		Notice = "[data-story-navigation]";

	public StoryCanvasLayoutTests()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		Services.AddFluentUIComponents();
		Services
			.AddLogging()
			.AddNorseStoryFakes();
	}

	BunitNavigationManager Navigation =>
		Services.GetRequiredService<BunitNavigationManager>();

	[Fact]
	void A_navigation_out_of_the_canvas_is_prevented_and_named()
	{
		var canvas = RenderCanvas();

		Navigation.NavigateTo("/Account/ForgotPasswordConfirmation");

		AssertHeld(canvas, "/Account/ForgotPasswordConfirmation");
	}

	[Fact]
	void A_forced_load_out_of_the_canvas_is_prevented_too()
	{
		var canvas = RenderCanvas();

		Navigation.NavigateTo("/", forceLoad: true);

		AssertHeld(canvas, "/");
	}

	[Fact]
	void A_canvas_move_succeeds_and_clears_the_notice()
	{
		var canvas = RenderCanvas();
		Navigation.NavigateTo("/");
		AssertHeld(canvas, "/");

		Navigation.NavigateTo(CanvasMove);

		canvas.WaitForAssertion(() =>
		{
			Navigation.History.First().State.ShouldBe(NavigationState.Succeeded);
			canvas.FindAll(Notice).ShouldBeEmpty();
		});
	}

	[Fact]
	void A_later_prevented_navigation_replaces_the_notice()
	{
		var canvas = RenderCanvas();
		Navigation.NavigateTo("/");
		AssertHeld(canvas, "/");

		Navigation.NavigateTo("Account/Login");

		canvas.WaitForAssertion(() =>
			canvas.FindAll(Notice).ShouldHaveSingleItem().GetAttribute("data-story-navigation").ShouldBe("/Account/Login"));
	}

	// The static HttpNavigationManager throws on a navigation lock, so a static render must register none.
	// bUnit's manager tolerates the lock, so the observable here is the navigation: with no handler it succeeds.
	[Fact]
	async Task A_static_render_registers_no_guard()
	{
		await using BunitContext context = new();
		context.Renderer.SetRendererInfo(new("Static", false));
		var canvas = context.Render<LayoutView>(parameters => parameters
			.Add(view => view.Layout, typeof(StoryCanvasLayout))
			.AddChildContent("<p>story</p>"));
		var navigation = context.Services.GetRequiredService<BunitNavigationManager>();

		navigation.NavigateTo("/");

		canvas.WaitForAssertion(() =>
			navigation.History.ShouldHaveSingleItem().State.ShouldBe(NavigationState.Succeeded));
		canvas.FindAll(Notice).ShouldBeEmpty();
	}

	// The four playground forms whose success is a soft navigation, submitted where a reader submits them.
	[Fact]
	async Task Register_submitted_in_the_canvas_stays_on_its_story()
	{
		var canvas = RenderCanvas<Register>();
		Fill(canvas, "designer@example.com", "aaaaaaaa");

		await canvas.Find("form").SubmitAsync();

		AssertHeld(canvas, "/");
		canvas.FindAll("form").ShouldHaveSingleItem();
	}

	[Fact]
	async Task Forgot_password_submitted_in_the_canvas_stays_on_its_story()
	{
		var canvas = RenderCanvas<ForgotPassword>();
		Fill(canvas, "designer@example.com");

		await canvas.Find("form").SubmitAsync();

		AssertHeld(canvas, "/Account/ForgotPasswordConfirmation");
		canvas.FindAll("form").ShouldHaveSingleItem();
	}

	[Fact]
	async Task Reset_password_submitted_in_the_canvas_stays_on_its_story()
	{
		var canvas = RenderCanvas<ResetPasswordForm>(form => form.Add(reset => reset.Code, "story"));
		Fill(canvas, "designer@example.com", "aaaaaaaa");

		await canvas.Find("form").SubmitAsync();

		AssertHeld(canvas, "/Account/ResetPasswordConfirmation");
		canvas.FindAll("form").ShouldHaveSingleItem();
	}

	[Fact]
	async Task A_passkey_rename_submitted_in_the_canvas_stays_on_its_story()
	{
		var canvas = RenderCanvas<RenamePasskey>(page => page.Add(rename => rename.Id, "cred-one"));
		Fill(canvas, "Home desktop");

		await canvas.Find("form").SubmitAsync();

		AssertHeld(canvas, "/Account/Manage/Passkeys?status=passkey-updated");
		canvas.FindAll("form").ShouldHaveSingleItem();
	}

	IRenderedComponent<LayoutView> RenderCanvas() =>
		Render<LayoutView>(parameters => parameters
			.Add(view => view.Layout, typeof(StoryCanvasLayout))
			.AddChildContent("<p>story</p>"));

	IRenderedComponent<LayoutView> RenderCanvas<TStory>(
		Action<ComponentParameterCollectionBuilder<TStory>>? story = null)
		where TStory : IComponent =>
		Render<LayoutView>(parameters => parameters
			.Add(view => view.Layout, typeof(StoryCanvasLayout))
			.AddChildContent(story));

	// One history entry, prevented, and the notice naming the target in both its hook and its text.
	void AssertHeld(IRenderedComponent<LayoutView> canvas, string target) =>
		canvas.WaitForAssertion(() =>
		{
			Navigation.History.ShouldHaveSingleItem().State.ShouldBe(NavigationState.Prevented);
			var notice = canvas.FindAll(Notice).ShouldHaveSingleItem();
			notice.GetAttribute("role").ShouldBe("status");
			notice.GetAttribute("data-story-navigation").ShouldBe(target);
			notice.TextContent.ShouldContain(target);
		});
}
