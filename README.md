# HubLink
Repository: https://github.com/hanacrstn/DAD-PT5
Pair: Wendell Hope Pasquil & Hannah Christine Rapal
Requires Windows, .NET 10 SDK and the supplied HubLink service. Run Start-HubLink-5081.cmd on the same PC/laptop and keep it open. In HubLink.Desktop/settings.json set BaseUrl and BranchCode. The default is BR-001 on port 5081. Use /api/shipments with empty Mode for ordinary retrieval. For tests select /api/test/shipments and a documented Mode, then rebuild and restart.
From the folder containing HubLink.slnx:
```powershell
dotnet restore
dotnet build
dotnet run --project HubLink.Desktop
```
Click Refresh, select a status, then Export CSV. Counts cover the whole branch. Export includes only visible rows. A failed refresh clears stale data and allows retry.
AI assistance: OpenAI Codex assisted with client implementation, documentation and verification.
