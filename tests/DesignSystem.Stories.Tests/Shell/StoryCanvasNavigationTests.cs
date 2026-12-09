using Microsoft.AspNetCore.Components;
using Norse.DesignSystem.Stories.Shell;

namespace Norse.DesignSystem.Stories.Tests.Shell;

public sealed class StoryCanvasNavigationTests
{
	const string
		Root = "http://localhost/",
		PathBase = "http://localhost/catalog/";

	// BlazingStory's own canvas moves, in every spelling a target can arrive in.
	[Theory]
	[InlineData(Root, "iframe.html?viewMode=story&id=authentication-login--default&args=&globals=")]
	[InlineData(Root, "./iframe.html?viewMode=story&id=authentication-login--default")]
	[InlineData(Root, "/iframe.html")]
	[InlineData(Root, "http://localhost/iframe.html?id=authentication-login--default")]
	[InlineData(Root, "http://localhost:80/iframe.html?id=authentication-login--default")]
	[InlineData(PathBase, "iframe.html?id=authentication-login--default")]
	[InlineData(PathBase, "/catalog/iframe.html")]
	void A_target_on_the_canvas_page_stays_in_the_canvas(string baseUri, string target)
	{
		CanvasNavigation navigation = new(baseUri);

		navigation.StaysInCanvas(target).ShouldBeTrue();
	}

	// Wrong path: every destination a story component has been seen to reach for.
	[Theory]
	[InlineData(Root, "/")]
	[InlineData(Root, "/Account/ForgotPasswordConfirmation")]
	[InlineData(Root, "/Account/ResetPasswordConfirmation")]
	[InlineData(Root, "/Account/Manage/Passkeys?status=passkey-updated")]
	[InlineData(Root, "Account/Login")]
	[InlineData(Root, "./?path=/custom/scenarios")]
	[InlineData(Root, "iframe.htmlx")]
	[InlineData(Root, "sub/iframe.html")]
	[InlineData(PathBase, "/iframe.html")]
	void A_target_off_the_canvas_page_is_not_in_the_canvas(string baseUri, string target)
	{
		CanvasNavigation navigation = new(baseUri);

		navigation.StaysInCanvas(target).ShouldBeFalse();
	}

	// Right path, wrong origin. The path alone is not the canvas.
	[Theory]
	[InlineData("https://other.example/iframe.html")]
	[InlineData("//other.example/iframe.html")]
	[InlineData("http://localhost:81/iframe.html")]
	[InlineData("https://localhost/iframe.html")]
	void The_canvas_path_on_another_origin_is_not_in_the_canvas(string target)
	{
		CanvasNavigation navigation = new(Root);

		navigation.StaysInCanvas(target).ShouldBeFalse();
	}

	// The notice names a same-origin target by path and query, anything else in full.
	[Theory]
	[InlineData(Root, "/", "/")]
	[InlineData(Root, "Account/Login", "/Account/Login")]
	[InlineData(Root, "/Account/Manage/Passkeys?status=passkey-updated", "/Account/Manage/Passkeys?status=passkey-updated")]
	[InlineData(Root, "http://localhost/Account/Register", "/Account/Register")]
	[InlineData(PathBase, "Account/Login", "/catalog/Account/Login")]
	[InlineData(Root, "https://other.example/iframe.html", "https://other.example/iframe.html")]
	[InlineData(Root, "//other.example/start?x=1", "http://other.example/start?x=1")]
	void A_target_is_described_by_path_and_query_on_this_origin_and_in_full_off_it(
		string baseUri, string target, string description)
	{
		CanvasNavigation navigation = new(baseUri);

		navigation.DescribeTarget(target).ShouldBe(description);
	}

	// A NavigationManager needs only its base and current URIs to resolve a target; it never navigates here.
	sealed class CanvasNavigation : NavigationManager
	{
		internal CanvasNavigation(string baseUri) =>
			Initialize(baseUri, $"{baseUri}iframe.html?viewMode=story&id=story");
	}
}
