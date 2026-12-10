# CoinMarketCap HTTP connector

This connector calls CoinMarketCap's Pro API directly. It demonstrates how the
DataMiner HTTP sessions deliver response bodies to protocol parameters and how a
QAction turns those bodies into typed table rows.

For a beginner-oriented overview of parameters, timers, groups, triggers,
actions, and QActions, see [Teaching this protocol](README-PROTOCOL.md).

## Configure the element

Create the element with `pro-api.coinmarketcap.com` as its destination and port
`443`. On the **Configuration** page, enter the API key in **API Key**. The
connector sends that value in the `X-CMC_PRO_API_KEY` header.

The API key is stored in read parameter 20 and saved to the database. Write
parameter 70 provides its matching setter. Both use a password-style display;
restrict element access to users authorized to handle the credential.

## API calls and sessions

`protocol.xml` defines three HTTP sessions. Each request sets
`Accept: application/json` and adds the configured key as
`X-CMC_PRO_API_KEY`.

| Session | Request | When it runs | Response body parameter |
|---|---|---|---|
| Latest Listings | `GET /v3/cryptocurrency/listings/latest` | Every 5 minutes | `latestListingsResponse` (PID 101) |
| Categories | `GET /v1/cryptocurrency/categories` | Every 5 minutes | `categoriesResponse` (PID 111) |
| Category Details | `GET /v1/cryptocurrency/category?id=<category-id>` | On a category row refresh | `categoryResponse` (PID 121) |

For each session, the HTTP response status is written to its corresponding
status parameter (PIDs 100, 110 and 120), and the response content is written to
the body parameter in the table. These parameters are the hand-off between the
HTTP layer and QAction 2; the HTTP session itself does not map JSON fields into
the data tables.

The connector's protocol type is HTTP, with port 443 as its default. Set the
element destination to the API host so the relative request paths resolve
against `pro-api.coinmarketcap.com`.

## Polling and category refresh

The timer runs polling groups 2 and 3 immediately at startup and then every
5 minutes. Those groups each contain one session: group 2 runs Latest Listings
and group 3 runs Categories. Category Details is not part of the timer; group 4
contains only that session and is scheduled by the refresh flow.

The Categories table includes a **Refresh Category** row context-menu action.
QAction 3 uses `ContextMenu<CategoryAction>` to obtain the selected row's
category ID. It URL-encodes the ID, writes the resulting relative request path
to the hidden `categoryRequestUrl` parameter (PID 130), and toggles the hidden
`categoryRefreshToken` parameter (PID 131). The token is the trigger rather
than the URL: selecting the same row twice still changes the token and therefore
queues group 4 on every click. The Category Details session reads PID 130 as its
request URL.

The **Fetch** buttons on General and Categories (PIDs 2 and 3) currently
reprocess the stored response through QAction 2. They do not queue an HTTP
request; fresh data comes from scheduled polling or the category row refresh.

## Response processing

QAction 2 is triggered when any response-body parameter changes (PIDs 101, 111
or 121), or when a Fetch button (PID 2 or 3) is used. It identifies the response
type from the trigger PID and dispatches to the matching processing method:

1. The parser reads that session's status parameter and proceeds only when the
   status contains HTTP `200`. Non-success statuses and empty bodies are logged,
   and the existing table is left intact.
2. The shared `ResponseParser` in `QAction_1\Responses` uses Newtonsoft.Json to
   deserialize the body into typed models and reject API error responses.
   The listings and categories parsers expect
   a `data` array; the category-list parser also accepts a `data.categories`
   array. The category-details parser accepts either a category object or an
   array whose first object is the category, then requires its `coins` array.
3. Each API object is mapped to a row in protocol column order. The CMC ID is
   the table index; names, symbols, rank and selected USD quote values
   populate the visible columns. Missing numeric quote values are kept null
   instead of being converted to zero.
4. For listings and the full category list, `SLProtocolExt.FillArray` writes
   the complete row set with
   `NotifyProtocol.SaveOption.Full`. This replaces the previous snapshot, so
   rows removed from the API response do not remain in the table. For a single
   category response, `SetRow` updates only the Categories row identified by
   the returned category ID, preserving the other rows.

Malformed JSON, missing required data, missing record IDs, and missing category
coin arrays are treated as errors and logged by the QAction entry point. Since
the new table contents are built before `FillArray` is called, a parsing error
does not partially replace the existing table.

## Displayed data

- **General / Latest Listings:** cryptocurrency ID, name, symbol, CMC rank, USD
  price, USD market cap, 24-hour USD volume, 24-hour percentage change, and the
  quote's last-updated timestamp.
- **Categories:** category ID, name and title, token count, USD market cap,
  24-hour USD volume, and average percentage change. The category ID is the
  row key used for refresh.

Refreshing a category updates its aggregate values in the Categories table.
The category response's coins are parsed and validated but are not displayed
in a separate table. A failed request or invalid response is logged and leaves
the last successfully populated rows visible.

## Implementation map

- `protocol.xml` declares parameters, table columns, HTTP sessions, polling
  groups, the timer, the category context menu, and the token-driven trigger.
- `QAction_1/Responses` contains shared response models, JSON parsing, and
  category-to-row mapping.
- `QAction_2/QAction_2.cs` checks HTTP responses and maps them into the two
  tables, replacing full snapshots or updating one category row.
- `QAction_3/QAction_3.cs` handles the selected category row and schedules its
  detail request.
- `QAction_Helper/QAction_Helper.cs` contains parameter and table identifiers
  generated from `protocol.xml`.
