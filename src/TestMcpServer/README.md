TestMcpServer
=================

Progetto ASP.NET Core minimale che espone l'endpoint `/testmcpserver/mcp`.

Esempio di esecuzione locale:

```powershell
dotnet restore src/TestMcpServer/TestMcpServer.csproj
dotnet run --project src/TestMcpServer/TestMcpServer.csproj --urls "http://localhost:5000;https://localhost:5001"
```

Endpoint (locale): `http://localhost:5000/testmcpserver/mcp`

API Management URL (esempio): `https://testservermcp.azure-api.net/testmcpserver/mcp`
