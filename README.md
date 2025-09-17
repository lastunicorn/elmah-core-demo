# ElmahCore Demo (with SQL Server)

`ElmahCore` is a framework for logging errors in a ASP.NET Core application.

- https://github.com/ElmahCore/ElmahCore

## 1) Install NuGet Packages

```powershell
Install-Package ElmahCore
Install-Package ElmahCore.Sql
```

## 2) Setup Elmah

Configure Elmah services to write error logs into an SQL Server database. For other storage types see another branch.

Then, add the Elmah middleware.

```cs
public static void Main(string[] args)
{
    ...

    builder.Services.AddElmah<XmlFileErrorLog>(options =>
    {
        options.ConnectionString = "...";
    });
    
    ...

    app.UseElmah();
}
```

## 3) Throw an Exception

Just throw an exception from any endpoint of the application.

```csharp
public IActionResult Test()
{
    throw new InvalidOperationException("The cake is a lie!");
}
```

Call that endpoint.

## 4) Open the Web Dashboard

To access Elmah Dashboard, add `/elmah` to the URL of your web application.

Example:

- `https://localhost:7055/elmah`

The exception should be displayed in the Dashboard.

---

# Donations

 If you like my work and want to support me, you can buy me a coffee:

 [![ko-fi](https://www.ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/Y8Y62EZ8H)
