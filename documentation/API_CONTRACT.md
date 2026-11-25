# PetGuardian API Contract

**Version:** 0.9 (public home-page reviews)
**Last updated:** 2026-11-24
**Maintained by:** backend. Every endpoint or DTO change MUST update this file in the same pull request.

---

## 1. Basics

| Item | Value |
|---|---|
| Base URL (development) | `http://localhost:5153/api/v1` |
| Base URL (production) | to be decided at deployment |
| Format | JSON, **camelCase** property names |
| IDs | UUID strings, e.g. `"66e2449d-e984-46b2-b197-b02a49541a40"` |
| Dates/times | ISO-8601 in **UTC**, e.g. `"2026-11-18T16:54:30.779+00:00"`. Display in `Asia/Dhaka` |
| Enums | sent and received as **strings**, e.g. `"Owner"` |
| Money | numbers in **BDT** |
| CORS | in development the frontend must run on **`http://localhost:3000`** |

---

## 2. Authentication

The backend never sees passwords. Login and signup happen in the frontend with **Supabase Auth** (`@supabase/supabase-js` / `@supabase/ssr`).

### Flow

1. **Sign up:** `supabase.auth.signUp({ email, password, options: { data: { full_name } } })`
   - A database trigger creates the user's profile automatically (role empty).
2. **Log in:** `supabase.auth.signInWithPassword({ email, password })`
3. **Call the API** with the current access token on **every** request:

~~~
Authorization: Bearer <session.access_token>
~~~

   Tokens expire after about 1 hour; supabase-js refreshes them. Always read the **current** session right before calling the API.
4. **Right after login**, call `GET /profiles/me`:
   - `isOnboarded: false` -> show the onboarding screen -> `POST /profiles/me/onboarding`
   - `isOnboarded: true` -> go to the dashboard for `role`

### Roles

- `role` comes **only** from `GET /profiles/me`. Do **not** read roles from the JWT: its `role` claim is always `"authenticated"`.
- Hiding buttons by role in the UI is fine, but the backend enforces every rule anyway.

---

## 3. Errors

All errors use the same **ProblemDetails** shape:

~~~json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Onboarding has already been completed.",
  "traceId": "0HNQ5IHCHIBT4:00000003"
}
~~~

| Status | Meaning | Suggested frontend behaviour |
|---|---|---|
| 400 | Validation failed: see `errors` | show each message under its form field |
| 401 | Missing, invalid or expired token | refresh the session, or send to login |
| 403 | Logged in but not allowed (e.g. **account suspended**) | show "not allowed" / "account suspended" |
| 404 | Resource not found | "not found" message |
| 409 | Conflicts with current state (e.g. already onboarded, time slot taken) | show `detail` |
| 422 | Business rule broken | show `detail` |
| 500 | Unexpected server error | generic message; include `traceId` in bug reports |

### Validation errors (400)

`errors` maps **camelCase field names** to lists of messages:

~~~json
{
  "title": "Validation failed",
  "status": 400,
  "errors": {
    "fullName": ["Full name is required."],
    "phoneNumber": ["Phone number must contain 7 to 15 digits, optionally starting with +."]
  },
  "traceId": "..."
}
~~~

---

## 4. Enums

| Enum | Values |
|---|---|
| UserRole | `Owner`, `Caregiver`, `Admin` |
| BookingStatus | `Pending`, `Accepted`, `Rejected`, `InProgress`, `Completed`, `Cancelled`, `Expired` |
| VerificationStatus | `NotSubmitted`, `Pending`, `Approved`, `Rejected` |
| ServiceType | `Boarding`, `HouseSitting`, `DropInVisit`, `DayCare`, `DogWalking`, `Grooming`, `Training` |
| PriceUnit | `PerHour`, `PerVisit`, `PerDay`, `PerNight` |
| PetSpecies | `Dog`, `Cat`, `Bird`, `Rabbit`, `Fish`, `Other` |
| PetSex | `Unknown`, `Male`, `Female` |
| DocumentType | `NationalId`, `Certificate`, `Other` |
| NotificationType | `BookingRequested`, `BookingAccepted`, `BookingRejected`, `BookingCancelled`, `BookingStarted`, `BookingCompleted`, `BookingExpired`, `NewMessage`, `NewReview`, `VerificationApproved`, `VerificationRejected`, `AccountSuspended` |

---

## 5. Endpoints

### 5.1 `GET /profiles/me`

Returns the logged-in user's own profile.

- **Auth:** logged in, account active (any role, or none yet)
- **Response 200:** `ProfileDto`

~~~json
{
  "id": "66e2449d-e984-46b2-b197-b02a49541a40",
  "email": "owner.rahim@example.com",
  "fullName": "Rahim Ahmed",
  "role": "Owner",
  "isOnboarded": true,
  "phoneNumber": "+8801700000001",
  "city": "Dhaka",
  "area": "Badda",
  "isActive": true,
  "averageRating": 5.00,
  "reviewCount": 1,
  "createdAt": "2026-11-17T05:49:25.994816+00:00"
}
~~~

- `role` is `null` and `isOnboarded` is `false` until onboarding is done.
- **Errors:** 401, 403 (suspended / no profile), 404

### 5.2 `POST /profiles/me/onboarding`

Chooses the user's role and fills in contact details. **Allowed only once.**

- **Auth:** logged in, account active, not yet onboarded
- **Request:**

~~~json
{
  "role": "Caregiver",
  "fullName": "Karim Hossain",
  "phoneNumber": "+8801711111111",
  "city": "Dhaka",
  "area": "Dhanmondi"
}
~~~

| Field | Rules |
|---|---|
| `role` | required; `Owner` or `Caregiver` only (`Admin` is rejected) |
| `fullName` | required; 1-100 characters |
| `phoneNumber` | optional; 7-15 digits, optional leading `+` |
| `city` | max 100; **required when role is `Caregiver`** |
| `area` | optional; max 100 |

- **Response 200:** the updated `ProfileDto` (`isOnboarded: true`)
- Choosing `Caregiver` also creates an empty caregiver profile with `verificationStatus: NotSubmitted`.
- **Errors:** 400 (validation), 401, 403, 409 (already onboarded)

### 5.3 `PUT /profiles/me`

Updates the logged-in user's editable details.

- **Auth:** logged in, account active
- **This is a full replacement.** Send **all** fields; a field you leave out becomes `null`. Pre-fill the form with the current values from `GET /profiles/me`.
- `email` and `role` **cannot** be changed here.

~~~json
{
  "fullName": "Karim Hossain",
  "phoneNumber": "+8801711111111",
  "city": "Dhaka",
  "area": "Mirpur"
}
~~~

| Field | Rules |
|---|---|
| `fullName` | required; 1-100 characters |
| `phoneNumber` | optional; 7-15 digits, optional leading `+` |
| `city` | optional; max 100 |
| `area` | optional; max 100 |

- **Response 200:** the updated `ProfileDto`
- **Errors:** 400, 401, 403

### 5.4 `GET /health` (no `/api/v1` prefix)

Public. Returns `Healthy`. Used by hosting providers.

---

### 5.5 Pets (owners only)

All pet endpoints require role **Owner**. Caregivers/admins get **403**.
A pet that doesn't exist **or belongs to someone else** returns **404**.

| Method | URL | Body | Success |
|---|---|---|---|
| GET | `/pets` | - | 200, `PetDto[]` sorted by name |
| GET | `/pets/{id}` | - | 200, `PetDto` |
| POST | `/pets` | `PetRequest` | 201, `PetDto` (+ `Location` header) |
| PUT | `/pets/{id}` | `PetRequest` (full replacement) | 200, `PetDto` |
| DELETE | `/pets/{id}` | - | 204 (soft delete) |

**PetRequest**

~~~json
{
  "name": "Bruno",
  "species": "Dog",
  "breed": "Labrador Retriever",
  "sex": "Male",
  "dateOfBirth": "2021-05-10",
  "weightKg": 28.5,
  "isVaccinated": true,
  "medicalNotes": null,
  "behaviorNotes": "Pulls on the leash."
}
~~~

| Field | Rules |
|---|---|
| `name` | required, max 50 |
| `species` | required, `PetSpecies` |
| `sex` | `PetSex`, default `Unknown` |
| `breed` | optional, max 100 |
| `dateOfBirth` | optional, `YYYY-MM-DD`, not in the future |
| `weightKg` | optional, > 0 and <= 200 |
| `isVaccinated` | boolean |
| `medicalNotes`, `behaviorNotes` | optional, max 2000 each |

**PetDto** = all PetRequest fields + `id`, `createdAt`, `updatedAt`.

**Errors:** 400 validation · 404 not found / not yours · 409 delete blocked (pet in a Pending/Accepted/InProgress booking) · 422 more than 20 pets
---

### 5.6 Caregivers

**Search and public profiles:** any **onboarded** user. Only **Approved**, active caregivers are visible; anyone else returns **404**.

| Method | URL | Who | Success |
|---|---|---|---|
| GET | `/caregivers?service=&city=&area=&minPrice=&maxPrice=&minRating=&sort=&page=&pageSize=` | onboarded | 200, `PagedResult<CaregiverSummaryDto>` |
| GET | `/caregivers/{id}` | onboarded | 200, `CaregiverDetailDto` |
| GET | `/caregivers/me` | Caregiver | 200, `CaregiverDetailDto` (any status) |
| PUT | `/caregivers/me` | Caregiver | 200, body `{ bio, yearsOfExperience, city, area }` |
| PUT | `/caregivers/me/services` | Caregiver | 200, the COMPLETE list (unlisted ones are deactivated) |
| PUT | `/caregivers/me/availability` | Caregiver | 200, the COMPLETE weekly schedule (replaces the old one) |
| POST | `/caregivers/me/submit-verification` | Caregiver | 200, status becomes `Pending` |

**Search parameters** (all optional): `service` (ServiceType), `city` (exact, case-insensitive), `area` (contains), `minPrice`/`maxPrice` (BDT), `minRating` (0-5), `sort` = `rating` (default) / `price` / `experience`, `page` (default 1), `pageSize` (1-50, default 20).

**PagedResult**

~~~json
{
  "items": [
    {
      "id": "...", "fullName": "Karim Hossain", "city": "Dhaka", "area": "Dhanmondi",
      "yearsOfExperience": 4, "averageRating": 5.00, "reviewCount": 1,
      "lowestPrice": 300.00, "services": ["DogWalking", "Boarding", "DropInVisit"]
    }
  ],
  "page": 1, "pageSize": 20, "totalCount": 1, "totalPages": 1
}
~~~

`lowestPrice` is the cheapest active service (or the cheapest of the `service` you filtered by).

**CaregiverDetailDto**

~~~json
{
  "id": "...", "fullName": "Karim Hossain", "bio": "...", "yearsOfExperience": 4,
  "city": "Dhaka", "area": "Dhanmondi", "timeZone": "Asia/Dhaka",
  "verificationStatus": "Approved", "averageRating": 5.00, "reviewCount": 1,
  "services": [ { "id": "...", "serviceType": "DogWalking", "price": 300.00, "priceUnit": "PerHour", "description": "..." } ],
  "availability": [ { "dayOfWeek": "Monday", "startTime": "09:00:00", "endTime": "18:00:00" } ]
}
~~~

**Set services body**

~~~json
{ "services": [ { "serviceType": "DogWalking", "price": 300, "priceUnit": "PerHour", "description": "Around the lake" } ] }
~~~

Rules: max 7, each type once, price > 0 and <= 100000, description max 1000.

**Set availability body** (times are in the caregiver's own time zone, `HH:mm:ss`)

~~~json
{ "slots": [ { "dayOfWeek": "Monday", "startTime": "09:00:00", "endTime": "13:00:00" } ] }
~~~

Rules: max 28 slots, end after start, no overlapping slots on the same day.

**Submit verification:** needs a bio, at least one active service and at least one slot (**422** otherwise). **409** if already `Pending` or `Approved`.
---

### 5.7 Bookings

| Method | URL | Who | Success |
|---|---|---|---|
| POST | `/bookings` | Owner | 201, `BookingDetailDto` |
| GET | `/bookings?status=&page=&pageSize=` | Owner / Caregiver | 200, `PagedResult<BookingSummaryDto>` (my bookings, newest first) |
| GET | `/bookings/{id}` | that booking's owner or caregiver | 200, `BookingDetailDto` |
| POST | `/bookings/{id}/accept` | Caregiver | 200 (Pending -> Accepted) |
| POST | `/bookings/{id}/reject` | Caregiver | 200 (Pending -> Rejected), optional body `{ "reason": "..." }` |
| POST | `/bookings/{id}/start` | Caregiver | 200 (Accepted -> InProgress), from 30 min before start until the end |
| POST | `/bookings/{id}/complete` | Caregiver | 200 (InProgress -> Completed) |
| POST | `/bookings/{id}/cancel` | Owner (Pending/Accepted) or Caregiver (Accepted) | 200, optional body `{ "reason": "..." }`, only before the start time |

**Status flow:** `Pending` -> `Accepted` -> `InProgress` -> `Completed`. `Pending` can also become `Rejected`, `Cancelled` or `Expired` (automatic when the start time passes without an answer). `Accepted` can become `Cancelled`.

**Create request**

~~~json
{
  "caregiverId": "bde07c55-...",
  "serviceId": "b4766a20-...",
  "startsAt": "2026-12-06T10:00:00+06:00",
  "endsAt": "2026-12-06T12:00:00+06:00",
  "petIds": ["4e6f0f59-..."],
  "notes": "Bruno pulls on the leash."
}
~~~

| Field | Rules |
|---|---|
| `startsAt` | at least 30 minutes from now, at most 180 days ahead. Send with an offset (`+06:00`); responses are in UTC |
| `endsAt` | after `startsAt`; duration 15 minutes to 30 days |
| `petIds` | 1-5 of **my** pets, no duplicates |
| `notes` | optional, max 1000 |

**The server calculates the price** (`unitPrice`, `priceUnit`, `totalAmount`) from the service: PerHour = hours rounded up, PerVisit = 1, PerDay/PerNight = 24-hour periods rounded up.

**BookingDetailDto** fields: `id, status, serviceType, unitPrice, priceUnit, totalAmount, startsAt, endsAt, ownerId, ownerName, caregiverId, caregiverName, ownerNotes, cancellationReason, respondedAt, startedAt, completedAt, cancelledAt, pets[{id,name,species}], history[{fromStatus,toStatus,changedById,reason,at}], createdAt`.

**BookingSummaryDto** fields: `id, status, serviceType, startsAt, endsAt, totalAmount, ownerId, ownerName, caregiverId, caregiverName, petNames[], createdAt`.

**Errors**

| Status | When |
|---|---|
| 400 | validation (times, pets, notes, reason over 500 characters) |
| 403 | wrong role, or not allowed for this booking (e.g. owner tries to accept) |
| 404 | booking / caregiver / service not found, or not yours |
| 409 | **time slot already booked**, invalid status change, or someone else changed the booking at the same moment |
| 422 | outside the caregiver's working hours, during their time off, pets not found, or the start time has passed |
---

### 5.8 Reviews

Two-way: after a **Completed** booking the owner can rate the caregiver and the caregiver can rate the owner, once each.

| Method | URL | Who | Success |
|---|---|---|---|
| POST | `/bookings/{bookingId}/reviews` | that booking's owner or caregiver | 201, `ReviewDto` |
| GET | `/bookings/{bookingId}/reviews` | that booking's owner or caregiver | 200, `ReviewDto[]` (0-2 items, oldest first) |
| GET | `/profiles/{userId}/reviews?page=&pageSize=` | any onboarded user | 200, `PagedResult<ReviewDto>` (reviews the user **received**, newest first) |

**Create request**

~~~json
{ "rating": 5, "comment": "Very caring with Bruno." }
~~~

| Field | Rules |
|---|---|
| `rating` | integer 1-5 |
| `comment` | optional, max 1000 |

**ReviewDto** fields: `id, bookingId, reviewerId, reviewerName, reviewerRole, revieweeId, revieweeName, rating, comment, createdAt`.

After each review the reviewee's `averageRating` (2 decimals) and `reviewCount` are recalculated from their visible reviews, so caregiver search and profiles show the new values straight away. The reviewee gets a `NewReview` notification. Reviews hidden by an admin are not shown (except to their author) and don't count.

**Errors**

| Status | When |
|---|---|
| 400 | rating not 1-5, comment too long, bad paging values |
| 404 | booking not found or not yours; user not found |
| 409 | you already reviewed this booking |
| 422 | booking is not Completed, or more than 30 days have passed since completion |

---

### 5.9 Messaging (chat)

Each booking has at most one conversation, between its owner and caregiver. **Messages are always sent through the API**. The frontend only *listens* to Supabase Realtime for live updates; it never writes to the database directly.

| Method | URL | Who | Success |
|---|---|---|---|
| POST | `/conversations` body `{ "bookingId": "..." }` | that booking's owner or caregiver | **201** new or **200** existing, `ConversationSummaryDto` |
| GET | `/conversations?page=&pageSize=` | onboarded | 200, `PagedResult<ConversationSummaryDto>` (inbox, latest activity first) |
| GET | `/conversations/{id}/messages?before=&limit=` | participant | 200, `MessageDto[]` **newest first**; `limit` 1-100 (default 50) |
| POST | `/conversations/{id}/messages` body `{ "body": "..." }` | participant | 201, `MessageDto` |
| POST | `/conversations/{id}/read` | participant | 204 (unread count becomes 0, the chat's message notifications are marked read) |

**ConversationSummaryDto**: `id, bookingId, otherUserId, otherUserName, lastMessage, lastMessageAt, unreadCount, createdAt`.

**MessageDto**: `id, conversationId, senderId, senderName, body, createdAt`. Compare `senderId` with your own user id to style "my" messages.

Load earlier messages: send `before` = the `createdAt` of the oldest message you already have.

The recipient gets **one** `NewMessage` notification per chat until they read it, so a burst of messages doesn't spam them.

**Errors:** 400 empty message or longer than 2000 characters, bad `limit`/paging · 404 booking or conversation not found or not yours.

**Live updates with Supabase Realtime (frontend)**

Use the same `supabase` client the user signed in with. Row Level Security only delivers rows the user is allowed to see (their own conversations and notifications).

~~~ts
// New messages in the open chat
const channel = supabase
  .channel(`conversation:${conversationId}`)
  .on('postgres_changes',
      { event: 'INSERT', schema: 'public', table: 'messages', filter: `conversation_id=eq.${conversationId}` },
      (payload) => addMessage(payload.new))   // payload.new uses snake_case columns: id, sender_id, body, created_at
  .subscribe();

// My notifications (badge counter)
supabase
  .channel(`notifications:${userId}`)
  .on('postgres_changes',
      { event: 'INSERT', schema: 'public', table: 'notifications', filter: `recipient_id=eq.${userId}` },
      () => refreshUnreadCount())
  .subscribe();

// When leaving the page
supabase.removeChannel(channel);
~~~

A Realtime payload has no `senderName`. Use the conversation's `otherUserName`, or refetch through the API.

### 5.10 Notifications

| Method | URL | Who | Success |
|---|---|---|---|
| GET | `/notifications?unreadOnly=&page=&pageSize=` | onboarded | 200, `PagedResult<NotificationDto>`, newest first |
| GET | `/notifications/unread-count` | onboarded | 200, `{ "count": 3 }` |
| POST | `/notifications/{id}/read` | the recipient | 204 (calling it again is fine) |
| POST | `/notifications/read-all` | onboarded | 204 |

**NotificationDto**: `id, type, title, body, bookingId, conversationId, isRead, readAt, createdAt`. Use `bookingId` / `conversationId` to open the right page when the user clicks a notification.

**Types:** `BookingRequested, BookingAccepted, BookingRejected, BookingCancelled, BookingStarted, BookingCompleted, BookingExpired, NewMessage, NewReview, VerificationApproved, VerificationRejected, AccountSuspended`.

**Errors:** 404 notification not found or not yours.

---

### 5.11 Reports (any onboarded user)

| Method | URL | Success |
|---|---|---|
| POST | `/reports` | 201, `ReportDto` |

~~~json
{ "targetType": "Review", "targetId": "...", "reason": "Abusive language", "description": "optional details" }
~~~

| Field | Rules |
|---|---|
| `targetType` | `Profile`, `Review`, `Booking` or `Message` |
| `targetId` | must be something you can see: any user (not yourself), a visible review you didn't write, **your** booking, a message someone else sent in **your** chat |
| `reason` | required, max 100 (short category, e.g. "Harassment", "Fake profile", "No-show") |
| `description` | optional, max 2000 |

**ReportDto**: `id, reporterId, reporterName, targetType, targetId, reason, description, status, resolvedById, resolvedAt, resolutionNote, createdAt`.

**Errors:** 400 validation · 404 target not found or not visible to you · 409 you already have an open report on this target · 422 reporting yourself.

### 5.12 Admin (role `Admin` only, everything else gets 403)

All routes are under `/admin`. **Every change is written to the audit log** together with the change itself.

| Method | URL | Body | Success / notes |
|---|---|---|---|
| GET | `/admin/stats` | | `AdminStatsDto`: users per role, not onboarded, suspended, pending verifications, open reports, hidden reviews, `bookingsByStatus` |
| GET | `/admin/users?role=&isActive=&search=&page=&pageSize=` | | `PagedResult<AdminUserDto>`; `search` matches name or email |
| POST | `/admin/users/{id}/suspend` | `{ "reason": "..." }` required | 204. The user is blocked **on their next request**. Their Pending/Accepted bookings are cancelled and the other party is notified. 403 if the target is an admin or yourself, 409 if already suspended |
| POST | `/admin/users/{id}/reactivate` | | 204, 409 if not suspended |
| GET | `/admin/verifications?status=Pending&page=` | | `PagedResult<VerificationRequestDto>`, oldest request first |
| POST | `/admin/caregivers/{id}/approve` | | 204, the caregiver appears in search; 409 unless status is `Pending` |
| POST | `/admin/caregivers/{id}/reject` | `{ "reason": "..." }` required | 204, the caregiver is notified with the reason and can submit again; 409 unless `Pending` |
| GET | `/admin/reviews?hidden=&revieweeId=&page=` | | `PagedResult<AdminReviewDto>` (includes hidden ones) |
| POST | `/admin/reviews/{id}/hide` | `{ "reason": "..." }` required | 204, the reviewee's rating is recalculated without it |
| POST | `/admin/reviews/{id}/unhide` | | 204, the rating is recalculated |
| GET | `/admin/reports?status=&page=` | | `PagedResult<ReportDto>`, oldest first (a queue) |
| POST | `/admin/reports/{id}/resolve` | `{ "note": "..." }` optional | 204; 409 if already closed |
| POST | `/admin/reports/{id}/dismiss` | `{ "note": "..." }` optional | 204; 409 if already closed |
| GET | `/admin/bookings?status=&userId=&page=` | | `PagedResult<BookingSummaryDto>` (all bookings, newest first) |
| GET | `/admin/audit-log?targetType=&targetId=&page=` | | `PagedResult<AdminActionDto>`: `id, adminId, adminName, actionType, targetType, targetId, details, createdAt` |

Admin `pageSize` is 1-100 (default 20).

**AdminUserDto**: `id, email, fullName, role, isActive, suspendedAt, suspensionReason, verificationStatus (caregivers only), averageRating, reviewCount, createdAt`.

**VerificationRequestDto**: `caregiverId, fullName, email, phoneNumber, city, area, bio, yearsOfExperience, status, activeServices, availabilitySlots, documents, updatedAt`.

**AdminReviewDto**: `id, bookingId, reviewerId, reviewerName, revieweeId, revieweeName, rating, comment, isHidden, hiddenReason, createdAt`.

---

### 5.13 Files and images

Files are uploaded **to this API** as `multipart/form-data` with the field name `file`. The API checks the **real file type from its bytes** (renaming `virus.exe` to `cat.jpg` doesn't work), checks the size, and stores the file in Supabase Storage. The frontend never uploads to Supabase directly.

| Method | URL | Who | Body | Success |
|---|---|---|---|---|
| PUT | `/profiles/me/avatar` | onboarded | `file` (JPEG/PNG/WebP, max 5 MB) | 200 `MediaDto` |
| DELETE | `/profiles/me/avatar` | onboarded | | 204 |
| PUT | `/pets/{id}/photo` | Owner of the pet | `file` (JPEG/PNG/WebP, max 5 MB) | 200 `MediaDto` |
| DELETE | `/pets/{id}/photo` | Owner of the pet | | 204 |
| POST | `/caregivers/me/documents` | Caregiver | `file` (PDF/JPEG/PNG, max 10 MB) + `documentType` (`NationalId`, `Certificate`, `Other`) | 201 `CaregiverDocumentDto` |
| GET | `/caregivers/me/documents` | Caregiver | | 200 `CaregiverDocumentDto[]` |
| DELETE | `/caregivers/me/documents/{id}` | Caregiver | | 204; 409 if already approved |
| GET | `/admin/caregivers/{id}/documents` | Admin | | 200 `CaregiverDocumentDto[]` |
| GET | `/documents/{id}/url` | that caregiver or an admin | | 200 `{ "url": "...", "expiresAt": "..." }`, the link works for **10 minutes** |

**MediaDto**: `{ "path": "avatars/<userId>/<random>.jpg", "url": "https://...public URL..." }`.

**CaregiverDocumentDto**: `id, documentType, originalFileName, contentType, fileSizeBytes, status, rejectionReason, createdAt`. Documents are **private**: they can only be opened through the signed link above. When an admin approves or rejects the caregiver, pending documents get the same status.

**Showing images.** `ProfileDto.avatarPath`, `PetDto.photoPath` and the caregivers' `avatarPath` (search and detail) hold the storage **path**, or `null` when there is no image. Build the image URL like this:

~~~ts
const imageUrl = (path?: string | null) =>
  path ? `${process.env.NEXT_PUBLIC_SUPABASE_URL}/storage/v1/object/public/public-media/${path}` : '/placeholder.png';
~~~

Every upload gets a new file name, so a changed avatar is never served from an old browser cache.

**Upload from the browser**

~~~ts
const form = new FormData();
form.append('file', fileInput.files[0]);
await fetch(`${API}/profiles/me/avatar`, { method: 'PUT', headers: { Authorization: `Bearer ${token}` }, body: form });
// do NOT set Content-Type yourself; the browser adds the multipart boundary
~~~

**Errors:** 400 `errors.file` (empty, too large, unsupported type) or invalid `documentType` · 404 pet or document not found / not yours · 409 deleting an approved document · 422 more than 10 documents.

### 5.14 Public (no login)

#### `GET /public/reviews?limit=6`
For the home page. Works with or without a token. `limit` is 1–12 (default 6). Cached for 60 seconds.

`items` are the newest **visible** reviews with **4–5 stars** and a comment of at least 15 characters, between users who are not suspended. Names are shortened to `First L.`. The totals cover **all** visible reviews, not only the ones shown.

~~~json
{
  "items": [
    {
      "id": "…",
      "reviewerName": "Rahim A.",
      "reviewerRole": "Owner",
      "revieweeName": "Karim H.",
      "revieweeRole": "Caregiver",
      "serviceType": "DogWalking",
      "rating": 5,
      "comment": "Karim was great with Bruno. Highly recommended!",
      "createdAt": "2026-11-20T10:00:00+00:00"
    }
  ],
  "totalReviews": 2,
  "averageRating": 5.0,
  "verifiedCaregivers": 2
}
~~~

**Errors:** 400 `errors.limit` out of range.

---

## 6. Coming next

Pets, caregivers (search, services, availability), bookings, reviews, messaging (sent via the API, live updates via Supabase Realtime), notifications and admin endpoints will be added here as they are built.

## 7. Change log

| Version | Date | Change |
|---|---|---|
| 0.1 | 2026-11-18 | Initial contract: authentication flow, errors, enums, profile endpoints |
| 0.2 | 2026-11-18 | Added pet endpoints (5.5) |
| 0.3 | 2026-11-18 | Added caregiver search, profiles, services, availability (5.6) |
| 0.4 | 2026-11-19 | Added bookings (5.7) |
| 0.5 | 2026-11-19 | Added reviews (5.8) |
| 0.6 | 2026-11-24 | Added messaging with Realtime notes (5.9) and notifications (5.10) |
| 0.7 | 2026-11-24 | Added reports (5.11) and admin endpoints (5.12) |
| 0.8 | 2026-11-24 | Added file uploads (5.13); `avatarPath` on profile and caregiver DTOs, `photoPath` on PetDto |
| 0.9 | 2026-11-25 | Added public home-page reviews (5.14) |
