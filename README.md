# dotnet_asp_core_htmx_study2

## 概要


### 参照

AdminLTE  
https://adminlte.io/  

## 詳細

### プロジェクト作成

```sh
dotnet new globaljson --sdk-version 10.0.405 --roll-forward latestFeature
dotnet new gitignore
dotnet new web --no-https
```

### htmx と AdminiLTE の導入

htmx の導入
```sh
New-Item -ItemType Directory -Force wwwroot/js
curl.exe -fL "https://cdn.jsdelivr.net/npm/htmx.org@4.0.2/dist/htmx.min.js" -o wwwroot/js/htmx.min.js
curl.exe -fL "https://raw.githubusercontent.com/bigskysoftware/htmx/v4.0.2/LICENSE" -o wwwroot/js/htmx.LICENSE.txt
```

AdminiLTE の導入
```sh
New-Item -ItemType Directory -Force wwwroot/css
curl.exe -fL "https://cdn.jsdelivr.net/npm/admin-lte@4.10.5/dist/css/adminlte.min.css" -o wwwroot/css/adminlte.min.css
curl.exe -fL "https://raw.githubusercontent.com/ColorlibHQ/AdminLTE/v4.10.5/LICENSE" -o wwwroot/css/adminlte.LICENSE.txt
curl.exe -fL "https://raw.githubusercontent.com/twbs/bootstrap/v5.3.9/LICENSE" -o wwwroot/css/bootstrap.LICENSE.txt
```

### Razor Pages と 静的アセットを有効化

Program.cs を変更
```cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.Run();
```

### 共通レイアウトを追加

Pages/Shared/_Layout.cshtml を追加
```html
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@ViewData["Title"]</title>
    <link rel="stylesheet" href="/css/adminlte.min.css">
    <script src="/js/htmx.min.js"></script>
</head>
<body class="bg-body-tertiary">
    <main class="container py-4">
        @RenderBody()
    </main>
</body>
</html>
```

Pages/_ViewStart.cshtml を追加
```html
@{
    Layout = "_Layout";
}
```

### Index ページの追加

Pages/Index.cshtml
```html
@page
@model MyApp.Pages.IndexModel
@{
    ViewData["Title"] = "Counter";
}

<div class="card">
    <div class="card-header">
        <h1 class="card-title">Counter</h1>
    </div>

    <div class="card-body">
        <form id="counter"
              hx-post="?handler=Increment"
              hx-target="this"
              hx-select="#counter"
              hx-swap="outerHTML">

            @Html.AntiForgeryToken()

            <input type="hidden" name="count" value="@Model.Count">

            <p>Current count: @Model.Count</p>

            <button type="submit" class="btn btn-primary">
                Click me
            </button>
        </form>
    </div>
</div>
```

Pages/Index.cshtml.cs
```cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public int Count { get; set; }

    public void OnPostIncrement()
    {
        Count++;
    }
}
```

### ここまでで一旦実行

```sh
dotnet run
```

![alt text](docs/images/2026-12-16T08-02-21-791Z.png)

### デクリメントを追加

Pages/Index.cshtml
```html
@page
@model MyApp.Pages.IndexModel
@{
    ViewData["Title"] = "Counter";
}

<div class="card">
    <div class="card-header">
        <h1 class="card-title">Counter</h1>
    </div>

    <div class="card-body">
        <form id="counter"
              hx-target:inherited="#counter"
              hx-select:inherited="#counter"
              hx-swap:inherited="outerHTML">

            @Html.AntiForgeryToken()

            <input type="hidden" name="count" value="@Model.Count">

            <p>Current count: @Model.Count</p>

            <button type="button"
                    class="btn btn-primary"
                    hx-post="?handler=Increment">
                +1
            </button>

            <button type="button"
                    class="btn btn-secondary"
                    hx-post="?handler=Decrement">
                -1
            </button>
        </form>
    </div>
</div>
```

Pages/Index.cshtml.cs
```cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public int Count { get; set; }

    public void OnPostIncrement()
    {
        Count++;
    }

    public void OnPostDecrement()
    {
        Count--;
    }
}
```

実行
```sh
dotnet run
```

![alt text](docs/images/2026-12-16T08-07-42-345Z.png)

