# Verification checklist
Build: .NET 10, zero errors and warnings. A test driver invoked the production refresh command and exporter against the supplied local API on port 5081. Interactive checks remain as indicated.

|Scenario|Observed result or remaining check|
|---|---|
|AC-01 - passed|With All selected, we clicked Refresh and confirmed that the table displayed five shipments for BR-001, from HUB-1001 through HUB-1005. The tracking numbers, origins, destinations, statuses, and update times matched the records in the browser.|
|AC-02 - passed|We checked each status filter. Pending showed 1 shipment, InTransit showed 2, Delivered showed 1, and Exception showed 1. The two InTransit shipments were HUB-1001 and HUB-1005. Selecting All displayed all five shipments again.|
|AC-03 - passed|The branch summary stayed at 5 total shipments as we changed filters. Even when the table showed only the two InTransit rows, the summary still showed 1 Pending, 2 InTransit, 1 Delivered, and 1 Exception.|
|AC-04 - passed|During the delayed refresh, the app displayed a loading message and blocked a second refresh. We could move the window while waiting. All five shipments appeared after about 10 seconds.|
|AC-05 - passed|With the timeout set to 3 seconds, the delayed request produced a timeout message. The bad-request test displayed HTTP 400, and the server-error test displayed HTTP 500. When we stopped the server and clicked Refresh, the app reported a connection failure. After we restarted the server, clicking Refresh in the same app window retrieved all five shipments.|
|AC-06 - passed|For the empty response, the app reported that the branch had no shipments, displayed an empty table, and showed zero for every count. For the invalid JSON response, the app displayed a refresh error.|
|AC-07 - passed|We opened both exported CSV files. The InTransit CSV contained exactly two shipment rows, HUB-1001 and HUB-1005, and the All CSV contained five. Both used the header TrackingNumber,Origin,Destination,Status,LastUpdatedUtc. For HUB-1004, the full origin Butuan, Agusan del Norte appeared in one field, and the destination Depot "North" retained its quotation marks.|
|AC-08 - passed|When we tried to export to a locked CSV file, the app displayed an export failure message and remained responsive. After we released the file lock, the export succeeded.|
