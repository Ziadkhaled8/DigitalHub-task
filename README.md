# Room Booking

A small web app for booking office meeting rooms without double bookings. Employees can see the rooms, check a
room's bookings for a day, book a slot, cancel a booking and search for free rooms.

| Part | Stack |
|---|---|
| Backend | ASP.NET Core Web API on .NET 10, EF Core 10 with SQLite, Swashbuckle (Swagger), xUnit |
| Frontend | Angular 22 (standalone components, signals, zoneless), reactive forms, plain CSS (no UI library), Vitest |

```
backend/
  RoomBooking.sln
  RoomBooking.Api/       Controllers, Services, Repositories, Data (DbContext, migration, seed), Dtos, Exceptions, Options
  RoomBooking.Tests/     Unit tests (fakes + FakeTimeProvider) and API integration tests (WebApplicationFactory)
frontend/
  src/app/
    core/                models, HTTP services, error interceptor, error helper, shared slot validator
    rooms/               rooms page
    schedule/            room schedule page + cancel panel
    booking/             booking form
    availability/        free-rooms search
```

## Screenshots

| Rooms | Booking rejected with 409 | Cancel with wrong email (403) | Free-rooms search |
|---|---|---|---|
| ![Rooms page](docs/screenshots/01-rooms-page.png) | ![Conflict](docs/screenshots/05-conflict-409.png) | ![Cancel 403](docs/screenshots/07-cancel-wrong-email-403.png) | ![Availability](docs/screenshots/09-availability.png) |

More in [`docs/screenshots/`](docs/screenshots/), including Swagger and a full
[walkthrough video](docs/screenshots/room-booking-walkthrough.webm).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (built with 10.0.405)
- [Node.js](https://nodejs.org/) 22.22+ or 24.15+ with npm (built with Node 22.23 and npm 10.9)

Nothing else is needed: the database is a local SQLite file that is created, migrated and seeded on first run.

## Run the API

```bash
cd backend/RoomBooking.Api
dotnet run
```

The API listens on **http://localhost:5080**. Swagger UI: **http://localhost:5080/swagger**.

The SQLite file `roombooking.db` is created next to the project with five seeded rooms. Delete it to start over.

## Run the frontend

In a second terminal:

```bash
cd frontend
npm install
npm start
```

Open **http://localhost:4200**. The frontend calls the API at `http://localhost:5080/api`
(`frontend/src/environments/environment*.ts`); the API allows CORS from `http://localhost:4200`
(`Cors:AllowedOrigins` in `appsettings.json`).

## Run with Docker

With [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine + Compose):

```bash
docker compose up --build
```

- Frontend: **http://localhost:4200** (served by Nginx, which proxies `/api/` to the API container)
- API / Swagger UI: **http://localhost:5080/swagger**

The SQLite database persists in the `roombooking-data` Docker volume. Run `docker compose down -v` to remove the volume and start with a fresh seeded database.

## Run the tests

```bash
cd backend
dotnet test          # 52 tests: booking rules, overlap, cancel, free rooms, API integration, concurrency

cd ../frontend
npx ng test --watch=false   # client-side slot validator and error-message helper
```

## API summary

All errors use [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) (`application/problem+json`). Business rule
errors put the user-facing message in `detail`; request-shape errors return `ValidationProblemDetails` with an
`errors` dictionary.

| Method | Route | Purpose | Responses |
|---|---|---|---|
| GET | `/api/rooms` | List all rooms | 200 |
| GET | `/api/rooms/{id}/bookings?date=yyyy-MM-dd` | A room's bookings on one day, ordered by start time | 200, 400 (missing/invalid date), 404 (room) |
| GET | `/api/rooms/available?start=&end=&minCapacity=1` | Rooms free for the whole slot with at least `minCapacity` seats | 200, 400 |
| GET | `/api/bookings/{id}` | One booking (target of the `Location` header) | 200, 404 |
| POST | `/api/bookings` | Create a booking | 201 + `Location`, 400, 404 (room), 409 (overlap) |
| DELETE | `/api/bookings/{id}?email=` | Cancel a booking | 204, 400, 403 (email mismatch), 404 |

Example request body for `POST /api/bookings`:

```json
{
  "roomId": 1,
  "title": "Sprint planning",
  "bookedBy": "Ali",
  "bookedByEmail": "ali@example.com",
  "startTime": "2026-12-20T09:00:00+02:00",
  "endTime": "2026-12-20T10:00:00+02:00"
}
```

### Booking rules

Implemented once in `BookingRules.ValidateSlot` and used by both booking creation and the free-rooms search:

1. **No overlap** in the same room. The check is strict (`existing.Start < new.End && existing.End > new.Start`), so
   back-to-back bookings (10:00–11:00 then 11:00–12:00) are allowed. Returns **409**.
2. **End after start**, and the booking **cannot start in the past**. Returns **400**.
3. **Working hours 08:00–20:00, same day**, evaluated in the office time zone. Exactly 08:00 and exactly 20:00 are
   allowed; an end of 00:00 the next day is rejected. Returns **400**.
4. **At most 4 hours** (exactly 4 hours is allowed). Returns **400**.

Order of checks on create: request shape (400), time rules (400), room exists (404), overlap inside a transaction (409).

## Assumptions and decisions

- **Times are stored in UTC; rules use the office time zone.** The API accepts ISO 8601 instants with an offset and
  stores them as UTC. "Working hours" and "same day" are evaluated in `Office:TimeZoneId` (default `Africa/Cairo`,
  falls back to the Windows id `Egypt Standard Time`; the app refuses to start if neither resolves). This handles
  DST correctly (there is a test for Egypt's switch to UTC+3 on 2026-04-24). Hours and max duration are also
  configurable under `Office`. A `TimeProvider` is injected so tests control "now".
- **SQLite and `DateTimeOffset`.** The SQLite provider can't compare or sort `DateTimeOffset`, so a value converter
  stores every instant as UTC ticks (`INTEGER`). Overlap and day queries run in SQL with an index on
  `(RoomId, StartTime, EndTime)`.
- **Booker identity: name and email are both required** (deviation from the spec's single "BookedBy (name or
  email)" field). The name is shown on the schedule; the email is what proves you made the booking.
- **Cancel requires the booker's email** (case-insensitive) and is allowed until the booking has **ended**, so an
  in-progress booking can still be released. Wrong email returns 403; an ended booking returns 400.
- **The booker's email is never returned by the API.** It works as the cancel credential, so responses carry only
  the name and a masked email (`z***@example.com`) that lets people recognise their own bookings.
- **No authentication** (not part of the task). The email check stops accidental cancellations, not a determined
  user. Real auth is the first item under "With more time".
- **`date` is required** on the schedule endpoint; missing or unparseable returns 400.
- **Frontend times are in the browser's local time zone.** The forms build instants with `new Date('yyyy-MM-ddTHH:mm')`
  and send them as UTC ISO strings, and the schedule displays times in local time. This is correct when users are in
  the office time zone. A user in another zone would type and see their own local times, and the API would still
  apply office-time rules. The client-side validator mirrors the API rules for fast feedback; the API remains the
  source of truth.
- **Errors in the UI.** A global HTTP interceptor shows a banner for network failures and 5xx responses. 4xx
  responses are shown inline next to the form that caused them (booking form, cancel panel, availability search),
  using `detail` or the flattened `errors` from the API. After a 409 the schedule refreshes so the user sees the slot
  that was just taken.

## Concurrency

Two people can press "Book" for the same slot at the same moment. If both requests run the overlap check before
either inserts, both would succeed.

**What is done:** the overlap check and the insert run inside one transaction started with
`IsolationLevel.Serializable`. On SQLite, `Microsoft.Data.Sqlite` maps that to `BEGIN IMMEDIATE`, which takes the
database write lock when the transaction starts. A second request waits (SQLite's busy timeout) until the first
commits, then sees the new row and returns 409.

**How it was verified:** the integration test `PostBooking_ConcurrentIdenticalRequests_ExactlyOneSucceeds` fires
ten identical POSTs at the same time against a real SQLite file and asserts exactly one 201 and nine 409s. As a
control, switching the transaction to a deferred `BEGIN` makes the test fail: two of the requests deadlock on the
lock upgrade and fail with a server error after the 30-second busy timeout. The fallback I had considered (a process-wide
semaphore) was therefore not needed.

**Limits:** this relies on SQLite's single-writer lock, which serialises all bookings, not just bookings for the
same room. That's fine at office scale but wouldn't scale to heavy write traffic. On a server database I would
enforce the rule in the database itself: an exclusion constraint on `(room_id, tstzrange(start, end))` in
PostgreSQL, or serializable isolation with retry on SQL Server, so correctness doesn't depend on application code.

## With more time

- Real authentication (e.g. JWT / company SSO) so bookings belong to a user and only the owner (or an admin) can cancel.
- Database-level overlap constraint (see Concurrency) and optimistic concurrency for edits.
- Editing a booking, recurring bookings, and a week view of the schedule.
- Pagination and date-range queries for larger datasets; room management screens.
- End-to-end tests (Playwright) in CI.
- Show and enter times explicitly in the office time zone regardless of the browser's zone.

## Missing or incomplete

- No authentication; the email check on cancel is not a security boundary.
- Frontend tests cover the validator and error helper only, not components.
