using Microsoft.AspNetCore.Components;

namespace Norse.DesignSystem.Stories.Shell;

/// <summary>
///     The story canvas's navigation rule: which targets are the canvas itself, and how a held target is named.
/// </summary>
/// <remarks>
///     Inside a canvas iframe BlazingStory navigates to exactly one page, <c>iframe.html</c> under the app base,
///     varying only the query. Every other target is a story component trying to leave its story.
/// </remarks>
static class StoryCanvasNavigation
{
	const string CanvasPage = "iframe.html";

	// HostAndPort is Host | StrongPort, so an explicit default port equals an omitted one.
	const UriComponents Origin = UriComponents.Scheme | UriComponents.HostAndPort;

	extension(NavigationManager navigation)
	{
		/// <summary>
		///     Whether a navigation target resolves to the canvas page: same scheme, host, effective port and
		///     path. The query and fragment are BlazingStory's business and are not inspected.
		/// </summary>
		/// <param name="targetLocation">
		///     The target as the navigation supplied it: absolute, relative, root-relative or scheme-relative.
		/// </param>
		internal bool StaysInCanvas(string targetLocation) =>
			Same(navigation.ToAbsoluteUri(targetLocation), navigation.ToAbsoluteUri(CanvasPage), Origin | UriComponents.Path);

		/// <summary>The target as the notice names it: path and query on this origin, the full URL off it.</summary>
		/// <param name="targetLocation">The target as the navigation supplied it.</param>
		internal string DescribeTarget(string targetLocation)
		{
			var target = navigation.ToAbsoluteUri(targetLocation);
			return Same(target, navigation.ToAbsoluteUri(CanvasPage), Origin) ?
				target.PathAndQuery :
				target.AbsoluteUri;
		}
	}

	static bool Same(Uri left, Uri right, UriComponents components) =>
		Uri.Compare(left, right, components, UriFormat.Unescaped, StringComparison.Ordinal) == 0;
}
