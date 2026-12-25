// Plain .NET MAUI in a console app: the iOS, Android and Windows handlers show or hide the tab bar by reading IShellItemController.ShowTabs.
using System.Reflection;

DispatcherProvider.SetCurrent(new InlineDispatcherProvider());
Routing.RegisterRoute("details", typeof(DetailsPage));

string[] placesAboveThePage = ["Shell", "TabBar", "Tab", "ShellContent"];

var repro = args is [var first, ..] ? first : "bug";
Console.WriteLine($".NET MAUI {typeof(Shell).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");

var isAsExpected = true;
switch (repro)
{
	case "bug":
		foreach (var place in placesAboveThePage)
		{
			isAsExpected &= await IsTabBarShownOnDetailsPage(place);
		}

		break;
	case "page-wins":
		foreach (var place in placesAboveThePage)
		{
			isAsExpected &= !await IsTabBarShownOnDetailsPage(place);
		}

		break;
	case "control":
		isAsExpected = !await IsTabBarShownOnDetailsPage(placeOfTrue: null);
		break;
	default:
		throw new ArgumentException("Use bug, control or page-wins.");
}

Console.WriteLine($"{repro}: {(isAsExpected ? "as expected" : "NOT as expected")}");
return isAsExpected ? 0 : 1;

static async Task<bool> IsTabBarShownOnDetailsPage(string? placeOfTrue)
{
	var tabBar = new TabBar
	{
		Items =
		{
			new ShellContent { Title = "Home", Content = new ContentPage() },
			new ShellContent { Title = "Settings", Content = new ContentPage() }
		}
	};
	var shell = new Shell();

	BindableObject? target = placeOfTrue switch
	{
		"Shell" => shell,
		"TabBar" => tabBar,
		"Tab" => tabBar.Items[0],
		"ShellContent" => tabBar.Items[0].Items[0],
		_ => null
	};
	target?.SetValue(Shell.TabBarIsVisibleProperty, true);

	shell.Items.Add(tabBar);
	await shell.GoToAsync("details");

	var isTabBarShown = ((IShellItemController)tabBar).ShowTabs;
	Console.WriteLine($"{(placeOfTrue is null ? "No value above the page" : $"True on {placeOfTrue}")}, False on {shell.CurrentPage.GetType().Name}: ShowTabs = {isTabBarShown}");
	return isTabBarShown;
}

sealed class DetailsPage : ContentPage
{
	public DetailsPage() => Shell.SetTabBarIsVisible(this, false);
}
