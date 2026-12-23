# Page boundaries for backend changes

Each commit must change exactly one file. Write a clear subject describing the action and its purpose. Commit related files separately, even for the same page. Use the table to choose a message scope.

Group changes by the user-facing screen they implement. Trace the Angular route and component to the service call, then identify the corresponding API behavior. A controller, table or domain can support several pages.

| Screen | Example scope | Related behavior |
| --- | --- | --- |
| Member directory | `members-list` | Search, filters, paging and last visit in the results |
| Member profile | `member-profile` | Contact details and the current subscription shown on the profile |
| Freeze membership | `freeze-membership` | Freeze eligibility, dates and recording the freeze |
| Plans list | `plans-list` | Plan filters, result rows and total count |
| Plan details | `plan-details` | Loading and saving the plan form |
| Class schedule | `class-schedule` | Schedule filters and class capacity summaries |
| Book session | `book-session` | Recording a booking and enforcing capacity |

Use the same approach for other screens. Treat view, create and edit modes of one form as one page when they share the same component and purpose. Keep a dialog with its owning page. Give a standalone workflow such as New Check-in its own scope.

Commit each controller, DTO, service, migration, snapshot and test file separately.
