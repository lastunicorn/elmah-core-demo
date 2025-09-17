# ElmahCore Demo (with XML Files)

## 1) Install NuGet Packages

```powershell
Install-Package ElmahCore
```

## 2) Setup Elmah

Configure Elmah services to write error logs into XML files on disk. For a SQL Server example see another branch.

Then, add the Elmah middleware.

```cs
public static void Main(string[] args)
{
    ...

    builder.Services.AddElmah<XmlFileErrorLog>(options =>
    {
        options.LogPath = "~/error-logs";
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
