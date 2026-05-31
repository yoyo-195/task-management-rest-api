# Run in VS Code

1. Open this folder in VS Code.
2. Open Terminal > New Terminal.
3. Run:

```powershell
dotnet restore
```

4. Run the API:

```powershell
dotnet run --project src/TaskManagement.Api/TaskManagement.Api.csproj
```

5. Open Swagger in your browser. The terminal will show a URL such as:

```text
https://localhost:7xxx/swagger
```

6. Login with seed account:

```text
admin@example.com
Admin123!
```

7. Copy the token and click **Authorize** in Swagger.
