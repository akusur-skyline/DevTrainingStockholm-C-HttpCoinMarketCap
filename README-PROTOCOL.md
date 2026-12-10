# Teaching this protocol: a beginner's overview

Use this guide to introduce DataMiner connector development through the
CoinMarketCap example. The goal is to follow one request from scheduling to a
visible table, not to memorize every XML tag.

This guide describes `protocol.xml` and its QActions. See the
[README](README.md) for element configuration, API calls, and response-processing
details.

## 1. Start with the mental model

A **connector**, also called a protocol or driver, tells DataMiner how to
communicate with an external system, store its data, and display it.
An **element** is an instance of that connector with its own destination,
configuration, and values.

Here, the connector consists of:

| File or folder | What to teach |
|---|---|
| `protocol.xml` | The blueprint: data slots, pages, HTTP requests, and execution wiring. |
| `QAction_1\Responses` | Shared C# response models and JSON parsing. QAction 1 is declared as precompiled code. |
| `QAction_2\QAction_2.cs` | C# that reads responses and updates tables. |
| `QAction_3\QAction_3.cs` | C# that handles the category row's refresh command. |
| `QAction_Helper\QAction_Helper.cs` | Generated parameter constants and typed table-row helpers; do not hand-edit it. |
| `Example Responses` and `QAction_Tests` | Example API payloads and automated checks to explore after understanding the flow. |

XML declares **what exists and how it is connected**. C# handles the data
processing that would be awkward to express in XML.

## 2. Parameters: the connector's data slots

Start in `<Params>`. A parameter has an ID, a name, a type, and optionally
display and persistence settings. Its ID is how other protocol sections and
QActions refer to it.

| Example in this protocol | Purpose |
|---|---|
| PID 20, `apiKey` | Read parameter holding the configured API key; `save="true"` persists it. |
| PID 70, `apiKey` | Matching write control with `setter="true"` to update the read value. Both use a password-style display. |
| PIDs 100/101 | HTTP status and raw JSON body for latest listings. |
| PIDs 110/111 | HTTP status and raw JSON body for categories. |
| PIDs 120/121 | HTTP status and raw JSON body for one category. |
| PID 130 | Hidden relative request URL for the selected category. |
| PID 131 | Hidden refresh token used to fire a change event. |
| PIDs 2 and 3 | Visible Fetch buttons. See their actual behavior below. |

Explain that **read** does not mean "read directly from the API": a read
parameter can also hold internal state written by a QAction.
Likewise, a **write** parameter is an input/control, not necessarily a device
setting sent over the network.

Inside a parameter, `<Interprete>` describes its value representation,
`<Measurement>` describes its UI control or measurement, and `<Display>`
controls visibility and placement. Hidden parameters are still usable by logic.
Password masking is a display feature, not a substitute for access control.

## 3. Tables: parameters with rows and columns

There are currently two tables:

- **Latest Listings**, PID 1000: coin ID, name, symbol, rank, price, market cap,
  volume, percentage change, and last update.
- **Categories**, PID 1100: category ID, name, title, token count, market cap,
  volume, and average percentage change.

An array parameter defines the table; separate parameters define its columns.
`<ArrayOptions>` connects the columns through their PIDs and zero-based
`idx` positions. The first column is the row's primary key: the API's ID.
`<NamingFormat>` uses a name column as the human-readable display key.

Teach the difference between **data order** and **visual order**:
`ColumnOption idx` determines the row-array layout used by C#, while
`tab=columns:...` configures the displayed column order.
The generated `LatestlistingsQActionRow` and `CategoriesQActionRow` helpers
make those mappings easier to read than anonymous arrays.

## 4. Sessions: what request to send

The `<HTTP>` section defines three sessions:

| Session ID | Request path | Status/body PIDs |
|---|---|---|
| 1 | `/v3/cryptocurrency/listings/latest` | 100 / 101 |
| 2 | `/v1/cryptocurrency/categories` | 110 / 111 |
| 3 | Dynamic path read from PID 130 for `/v1/cryptocurrency/category?id=...` | 120 / 121 |

Each session contains a connection, a GET request, request headers, and a
response mapping. All three read the API key from PID 20 into the
`X-CMC_PRO_API_KEY` header. The element supplies the API destination;
`<PortSettings>` supplies a default port of 443.

An important XML reading exercise: `<Response statusCode="100">` means
**store the received status in parameter 100**, not "accept HTTP status 100."
`<Content pid="101" />` similarly stores the body in parameter 101.
The session transports the response; it does not deserialize the JSON.

## 5. Groups and timers: what runs, and when

A **group** is an execution unit. Here, all three are `poll` groups containing
one HTTP session each:

| Group ID | Work |
|---|---|
| 2 | Run session 1: latest listings. |
| 3 | Run session 2: categories. |
| 4 | Run session 3: selected category. |

Timer 1 schedules groups 2 and 3. Its `<Time initial="true">300000</Time>`
requests an initial run and then a five-minute polling cycle.
`<Interval>75</Interval>` sets the spacing between scheduling its groups;
it is **not** the five-minute refresh period. Both values are milliseconds.

Poll groups enter the protocol execution queue, so scheduled work may wait for
earlier work to finish. A timer does not guarantee an exact response time.
Group 4 is deliberately absent from the timer: a user selection schedules it.

The first flow to teach is:

```text
Timer 1 -> group 2 -> session 1 -> status 100 and body 101
                                      |
                                      v
                              QAction 2 -> table 1000
```

Then ask the learner to trace categories using group 3, session 2,
parameters 110/111, and table 1100.

## 6. QActions: where XML hands over to C#

A **QAction** is C# logic registered in `<QActions>`. It is not the same thing
as an XML `<Action>`.

QAction 2 declares `triggers="2;3;101;111;121"`. Its entry point uses
`GetTriggerParameter()` to choose which processing method to run.
For received data it:

1. Checks the corresponding HTTP status and body.
2. Calls the shared `ResponseParser` to deserialize and validate the JSON.
3. Maps the response properties to generated table-row objects.
4. Writes the result through `SLProtocolExt`.

Latest listings and the full category list use `FillArray` with
`SaveOption.Full`: the returned rows replace the table snapshot.
An individual category response uses `SetRow` with the category ID:
only that category's row is updated. Its returned coins are parsed, but no
separate coin table is populated in this revision.

**Teaching caveat:** the Fetch buttons (PIDs 2 and 3) currently call these same
processing methods on the already stored response. They do not execute an HTTP
session or queue a polling group. Use this to distinguish "process cached data"
from "fetch fresh data"; do not promise a new network call from those buttons.

## 7. Triggers and actions: the row-refresh chain

A **trigger** describes the event to react to. An XML **action** describes
the operation to perform. This connector has one of each:

```text
Select a Categories row -> Refresh Category
  -> write control 1199 -> QAction 3
  -> set request URL in PID 130
  -> trigger 1 trigered by 130 set to a new value
  -> action 1 (execute one, targeting group 4)
  -> group 4 -> session 3 -> status 120 and body 121
  -> QAction 2 -> SetRow in Categories table 1100
```

The table's `ctxMenu=1199` option connects its menu to the write parameter.
The menu's `Refresh` value matches the custom `CategoryAction.Refresh` enum
used by QAction 3. That QAction takes the selected row key and URL-encodes it.

Why a separate token? Selecting the same category twice produces the same URL.
Toggling PID 131 between `"0"` and `"1"` ensures a change event even when the
URL is unchanged. The token is an event signal, not the category identifier.

## 8. Finish with UI, errors, and a small lesson exercise

The root `<Display>` declares General, Categories, and Configuration pages.
Parameter positions place controls and tables on those pages. Alarming is
disabled on the main data parameters shown here and trending is explicitly
disabled on the tables and their columns; displaying a number does not by
itself configure historical trending or meaningful alarm thresholds.

For troubleshooting, follow the same chain rather than starting in the
`foreach` loop: **was work scheduled, did the session respond, did the status
and body arrive, did parsing succeed, and was the correct table written?**
QActions log failures; a rejected response leaves the previous table data
visible, so visible data is not proof of a successful recent poll.

Suggested first lesson: trace latest listings end to end, then trace one
category refresh. Have the learner explain why each hop exists and identify
where they would change the polling frequency, endpoint, or displayed column.
Leave threading details, advanced alarm templates, other communication types,
and deployment internals for later.

For further reading, start with the official
[connector fundamentals](https://docs.dataminer.services/develop/devguide/Connector/ConnectorFundamentals.html)
and [connector logic](https://docs.dataminer.services/develop/devguide/Connector/Logic.html).
