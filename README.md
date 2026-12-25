# Shell.TabBarIsVisible on a page is ignored

A page's `Shell.TabBarIsVisible` is ignored when its `ShellContent`, `Tab`, `TabBar` or `Shell` also sets it. This is a regression in .NET MAUI 10.0.70.

```shell
dotnet run -c Release -- bug
```

It needs only the .NET SDK 11.0.100 or later (no workload or device). The package is Microsoft.Maui.Controls 11.0.20.

| Case | What it does | Expected from the run |
|---|---|---|
| `bug` | `True` on the `Shell`, `TabBar`, `Tab` or `ShellContent`, and `False` on a pushed page | The tab bar stays |
| `control` | `False` on the pushed page only | The tab bar hides |
| `page-wins` | The same as `bug` | The tab bar hides. Passes with 10.0.60, and fails until the bug is fixed |

A case exits with code 0 when it behaves as the table says. CI is green only when `bug` passes with 11.0.20 and 10.0.70, `control` with 11.0.20 and `page-wins` with 10.0.60.

To try another version: `dotnet run -c Release -p:MauiVersion=10.0.60 -- page-wins`

- Issue: https://github.com/dotnet/maui/issues/42448
- CI run: https://github.com/TheCodeTraveler/maui-shell-tabbar-visibility-stuck-repro/actions/runs/51824915873

Drafted by Brandon's Claude (AI) on Brandon's behalf.
