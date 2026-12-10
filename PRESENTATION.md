# Building a DataMiner HTTP connector

Speaker outline using this CoinMarketCap protocol. Each section is one slide.

---

## 1. The big picture

- **Connector / protocol** - defines how DataMiner communicates and presents data.
- **Element** - one configured instance of the connector.
- **XML** - declares the structure and execution wiring.
- **C# QActions** - process responses and handle custom behavior.

---

## 2. Find your way around the solution

- **`protocol.xml`** - parameters, UI, HTTP sessions, and scheduling.
- **`QAction_1\Responses`** - shared JSON models and parsing.
- **QAction 2** - converts responses into table rows.
- **QAction 3** - handles the selected category's refresh command.
- **QAction_Helper** - generated IDs and typed row helpers; not hand-written.

---

## 3. Parameters: where values live

- **PID** - unique parameter ID used to connect logic.
- **Read parameter** - holds a value, including internal state.
- **Write parameter** - accepts a setting or user command.
- **API key: PIDs 20 / 70** - saved read value and matching write control.
- **Status / body parameters** - hold HTTP results before parsing.

---

## 4. Tables and the UI

- **Latest Listings: PID 1000** - one row per cryptocurrency.
- **Categories: PID 1100** - one row per category.
- **Primary key** - identifies a row by the API's ID.
- **Column `idx`** - determines the row's data order.
- **Display settings** - control pages, positions, visible columns, and sorting.

---

## 5. HTTP sessions: what to send

- **Session 1** - GET latest cryptocurrency listings.
- **Session 2** - GET the category list.
- **Session 3** - GET one category using the URL stored in PID 130.
- **`X-CMC_PRO_API_KEY`** - authenticates requests using PID 20.
- **Response mapping** - stores status and JSON in parameters, not directly in tables.

---

## 6. Groups and timers: when to send it

- **Group 2 / session 1** - polls latest listings.
- **Group 3 / session 2** - polls categories.
- **Group 4 / session 3** - polls a selected category on demand.
- **Timer 1: 300000 ms** - schedules groups 2 and 3 every five minutes.
- **Initial run / 75 ms interval** - startup scheduling and spacing between groups.

---

## 7. QActions: turn JSON into useful data

- **Trigger PID** - tells QAction 2 which response to process.
- **HTTP status check** - rejects unsuccessful or empty responses.
- **ResponseParser + Newtonsoft.Json** - deserialize and validate external data.
- **Generated row objects** - map model properties to table columns.
- **`FillArray` / `SaveOption.Full`** - replace a complete table snapshot.

---

## 8. Triggers and actions: refresh one row

- **Context menu: PID 1199** - sends the selected row's refresh command.
- **QAction 3** - URL-encodes the category ID and writes PID 130.
- **Trigger 1** - reacts to a change in request URL parameter 130.
- **Action 1** - queues group 4 with `execute one`.
- **`SetRow` in QAction 2** - updates that category without replacing other rows.

---

## 9. Walk through both execution paths

- **Scheduled:** timer -> group -> HTTP session -> response parameters -> QAction 2 -> table.
- **User-driven:** row menu -> QAction 3 -> URL change -> trigger -> action -> group 4.
- **Return path:** session 3 -> response 121 -> QAction 2 -> Categories row.
- **Fetch buttons: PIDs 2 / 3** - reprocess cached responses; do not send new requests.

---

## 10. What to demonstrate and check

- **Open XML beside C#** - follow the same IDs across both.
- **Trace latest listings** - show one complete request-to-table journey.
- **Refresh a category** - contrast one-row updates with full-table replacement.
- **Inspect status, body, and logs** - locate the failing stage before changing code.
- **Example responses and tests** - check parsing without needing a live API call.
- **Existing rows after errors** - visible data can be old; it does not prove a successful poll.
