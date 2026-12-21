# Page boundaries for backend changes

Group changes by the user-facing screen they implement. Trace the Angular route and component to the service call, then identify the corresponding API behavior. A controller, table or domain can support several pages.

| Screen | Example scope | Changes that belong together |
| --- | --- | --- |
| Member directory | `members-list` | Search, filters, paging and last visit in the results |
| Member profile | `member-profile` | Contact details and the current subscription shown on the profile |
| Freeze membership | `freeze-membership` | Freeze eligibility, dates and recording the freeze |
| Plans list | `plans-list` | Plan filters, result rows and total count |
| Plan details | `plan-details` | Loading and saving the plan form |
| Class schedule | `class-schedule` | Schedule filters and class capacity summaries |
| Book session | `book-session` | Recording a booking and enforcing capacity |

Use the same approach for other screens. Treat view, create and edit modes of one form as one page when they share the same component and purpose. Keep a dialog with its owning page. Give a standalone workflow such as New Check-in its own scope.

Keep a page's endpoint, DTOs, validation, persistence changes, migration and relevant tests together. Split shared files by behavior. Include a reusable prerequisite once with the first page that needs it, then add the next page's specific behavior in its own commit. Recheck any EF migration and model snapshot against that boundary.

If the user requests only non-page work such as agent documentation, describe that independent scope directly. Never use a generic scope such as `shared` to combine page work.
