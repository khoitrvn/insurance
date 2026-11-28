# Known issues

## Lessons learned (do not reintroduce)

- **Never use `app.UseHttpsRedirection()`** in any service. The Gateway passes the 307 to the client, which follows it to https and drops the `Authorization` header. Dapr sidecars also call services over http. Check: `Select-String -Path src/Services/*/Program.cs -Pattern "UseHttpsRedirection"` must return nothing.
- **Pin ASP.NET Core packages to 10.0.x** (`--version 10.0.0`). The latest on NuGet (11.x) only runs on net11.0.
- **Aspire 17:** declare projects with `builder.AddDotnetProject("name", "../Services/X/X.csproj")` (paths relative to `src/AppHost`). `AddProject<Projects.X>` and the `Projects.*` class no longer exist. JS apps use `AddJavaScriptApp` (old: `AddNpmApp`).
- **Database passwords in AppHost are fixed parameters.** With `WithDataVolume`, a random Aspire password breaks the second run because the volume keeps the old password.
- `dapr/components/pubsub.yaml` uses `localhost:5672` because sidecars run on the host. Keep the RabbitMQ port fixed.
- Sidecars load components, `resiliency.yaml` and the subscription list only at startup: restart `aspire run` after changing them.
- The Angular proxy file must be named `proxy.conf.json` (not `proxy.config.json`).
- **`.ps1` files must be English only.** Windows PowerShell 5.1 misreads UTF-8 without BOM.

## Error table

| Symptom | Cause | Fix |
|---|---|---|
| `Could not find project or directory AppHost.csproj` on `dotnet sln add` | `Get-ChildItem` passes only the file name | Use `.FullName` |
| `NU1202`: JwtBearer 11.0.0 not compatible with net10.0 | `dotnet add package` takes the latest version | Pin `--version 10.0.0` |
| `CS0234`: `Projects.IdentityApi` does not exist | Aspire 17 removed `AddProject` and `Projects.*` | Add `Aspire.Hosting.Dotnet`, use `AddDotnetProject` |
| `aspire` is not recognized | Aspire CLI not installed | Run the install script, open a new terminal |
| `fork/exec ...daprd.exe: cannot find the path` | `dapr init` not run | `dapr init` (with Docker running), then `aspire run` again |
| Service returns Unauthorized with a valid token | `UseHttpsRedirection()` still present | Remove that line |
| Event never reaches the subscriber | Sidecar error, or not restarted after a component change | Check the `proposal-dapr` and `underwriting-dapr` logs; restart `aspire run` |
| `.ps1` script fails with garbled characters | Non-English text, misread by PowerShell 5.1 | Use English only in `.ps1` files |
