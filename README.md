# dotnet_asp_core_htmx_study2

## 概要

* ASP.NET Core (.NET 10) + Razor Pages (SSR) + htmx v4 + AdminLTE
* 前回の構成に AdminLTE を導入して見た目をそれっぽくする
* 前回: [dotnet_asp_core_htmx_study1](https://github.com/Tobotobo/dotnet_asp_core_htmx_study1)

### 参照

AdminLTE  
https://adminlte.io/  
> 最高のオープンソース管理ダッシュボード＆コントロールパネルテーマ。Bootstrapをベースに構築されたAdminLTEは、レスポンシブで再利用可能、かつ一般的に使用される様々なコンポーネントを提供します。

## 詳細

### 目次

* [プロジェクト作成](#プロジェクト作成)
* [htmx と AdminiLTE の導入](#htmx-と-adminilte-の導入)
* [Razor Pages と 静的アセットを有効化](#razor-pages-と-静的アセットを有効化)
* [共通レイアウトを追加](#共通レイアウトを追加)
* [Index ページの追加](#index-ページの追加)
* [Counter ページの追加](#counter-ページの追加)
* [実行](#実行)

### プロジェクト作成

```sh
dotnet new globaljson --sdk-version 10.0.405 --roll-forward latestFeature
dotnet new gitignore
dotnet new web --no-https
```

### htmx と AdminiLTE の導入

wwwroot/js と wwwroot/css/fonts フォルダを作成
```sh
New-Item -ItemType Directory -Force wwwroot/js
New-Item -ItemType Directory -Force wwwroot/css/fonts
```

htmx の導入
```sh
curl.exe -fL "https://cdn.jsdelivr.net/npm/htmx.org@4.0.2/dist/htmx.min.js" -o wwwroot/js/htmx.min.js
curl.exe -fL "https://raw.githubusercontent.com/bigskysoftware/htmx/v4.0.2/LICENSE" -o wwwroot/js/htmx.LICENSE.txt
```

AdminiLTE の導入
```sh
curl.exe -fL "https://cdn.jsdelivr.net/npm/admin-lte@4.10.5/dist/css/adminlte.min.css" -o wwwroot/css/adminlte.min.css
curl.exe -fL "https://cdn.jsdelivr.net/npm/admin-lte@4.10.5/dist/js/adminlte.min.js" -o wwwroot/js/adminlte.min.js
curl.exe -fL "https://raw.githubusercontent.com/ColorlibHQ/AdminLTE/v4.10.5/LICENSE" -o wwwroot/css/adminlte.LICENSE.txt
curl.exe -fL "https://raw.githubusercontent.com/twbs/bootstrap/v5.3.9/LICENSE" -o wwwroot/css/bootstrap.LICENSE.txt
```

Bootstrap Icons の導入
```sh
$base = "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.2"
curl.exe -fL "$base/font/bootstrap-icons.min.css" -o wwwroot/css/bootstrap-icons.min.css
curl.exe -fL "$base/font/fonts/bootstrap-icons.woff2" -o wwwroot/css/fonts/bootstrap-icons.woff2
curl.exe -fL "$base/font/fonts/bootstrap-icons.woff" -o wwwroot/css/fonts/bootstrap-icons.woff
curl.exe -fL "$base/LICENSE" -o wwwroot/css/bootstrap-icons.LICENSE.txt
```

### Razor Pages と 静的アセットを有効化

Program.cs を変更
```cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.MapGet("/hello", () => Results.Content(
    $"""
    <div class="alert alert-success mb-0" role="alert">
        <i class="bi bi-dice-5 me-2"></i>
        Random number: {Random.Shared.Next(1, 101)}
    </div>
    """,
    "text/html"));

app.Run();
```

### 共通レイアウトを追加

AdminLTE 4 - Docs - Layout Blueprint  
https://adminlte.io/themes/v4/docs/layout-blueprint.html  

![alt text](docs/images/2026-12-16T08-12-21-276Z.png)

Pages/Shared/_Layout.cshtml を追加
```html
<!DOCTYPE html>
<html lang="ja" data-bs-theme="light">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@ViewData["Title"]</title>
    <link rel="stylesheet" href="/css/adminlte.min.css">
    <link rel="stylesheet" href="/css/bootstrap-icons.min.css">
    <script src="/js/htmx.min.js"></script>
    <script src="/js/adminlte.min.js" defer></script>
</head>

<body class="layout-fixed sidebar-expand-lg bg-body-tertiary">
    <div class="app-wrapper">

        <!-- Header -->
        <nav class="app-header navbar navbar-expand bg-body">
            <div class="container-fluid">
                <ul class="navbar-nav">
                    <li class="nav-item">
                        <button type="button"
                                class="nav-link"
                                data-lte-toggle="sidebar"
                                aria-label="サイドバーの開閉">
                            <i class="bi bi-list" aria-hidden="true"></i>
                        </button>
                    </li>
                    <li class="nav-item">
                        <a href="/" class="nav-link">Home</a>
                    </li>
                </ul>
            </div>
        </nav>

        <!-- Sidebar -->
        <aside class="app-sidebar bg-body-secondary shadow"
               data-bs-theme="dark">

            <div class="sidebar-brand">
                <a href="/" class="brand-link">
                    <span class="brand-text fw-light">MyApp</span>
                </a>
            </div>

            <div class="sidebar-wrapper">
                <nav class="mt-2" aria-label="Main navigation">
                    <ul class="nav sidebar-menu flex-column">
                        <li class="nav-item">
                            <a href="/counter" class="nav-link">
                                <p>Counter</p>
                            </a>
                        </li>
                    </ul>
                </nav>
            </div>

        </aside>

        <!-- Main -->
        <main class="app-main">

            <div class="app-content-header">
                <div class="container-fluid">
                    <h3 class="mb-0">@ViewData["Title"]</h3>
                </div>
            </div>

            <div class="app-content">
                <div class="container-fluid">
                    @RenderBody()
                </div>
            </div>

        </main>

        <!-- Footer -->
        <footer class="app-footer">
            <div class="float-end d-none d-sm-inline">
                Version 1.0.0
            </div>
            <strong>&copy; @DateTime.Now.Year MyApp</strong>
        </footer>

    </div>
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
@{
    ViewData["Title"] = "Home";
}

<div class="card">
    <div class="card-header">
        <h3 class="card-title">
            <i class="bi bi-lightning-charge me-2"></i>
            Hello, htmx!
        </h3>
    </div>

    <div class="card-body">
        <p class="text-body-secondary">
            ボタンをクリックすると、サーバーからメッセージを取得します。
        </p>

        <button type="button"
                class="btn btn-primary"
                hx-get="/hello"
                hx-target="#result">
            <i class="bi bi-arrow-repeat me-1"></i>
            クリック
        </button>

        <div id="result" class="mt-3"></div>
    </div>
</div>
```

### Counter ページの追加

Pages/Counter.cshtml  
```html
@page
@model MyApp.Pages.CounterModel
@{
    ViewData["Title"] = "Counter";
}

<div class="card">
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

Pages/Counter.cshtml.cs
```cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class CounterModel : PageModel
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

### 実行

```sh
dotnet run
```

![alt text](docs/images/2026-12-18T07-06-51-783Z.png)

![alt text](docs/images/2026-12-18T07-07-00-593Z.png)

![alt text](docs/images/2026-12-18T07-07-10-091Z.png)

![alt text](docs/images/2026-12-18T07-07-19-307Z.png)