# EventEase — Blazor Front-End Development Project

EventEase is a Blazor web application for browsing upcoming events, editing event details with two-way data binding, registering with validated forms, maintaining user session state, and tracking event attendance.

## Features Implemented
- **Event Card Component (`Components/EventCard.razor`):** Reusable component displaying event metadata with inline editing via `@bind` two-way data binding.
- **Routing (`Pages/Events.razor`, `Pages/EventDetails.razor`):** Parameterized routing (`/events/{Id:int}`) with graceful fallback handling for invalid or missing event IDs.
- **Input Validation & Performance Optimization (`Models/RegistrationModel.cs`, `Pages/Register.razor`):** Uses `DataAnnotations`, `EditForm`, and `ValidationMessage` to validate inputs client-side before submission, plus duplicate-registration checks.
- **State Management & Attendance Tracker (`Services/UserSessionService.cs`, `Pages/Attendance.razor`):** Tracks active user session details, registrations, and live event capacity updates via event-driven state notifications (`OnChange`).

## How Microsoft Copilot Assisted in Development
1. **Component Scaffolding (Activity 1):** Used Microsoft Copilot to generate the foundational `EventCard.razor` component structure, Bootstrap card layout, and two-way data binding (`@bind` and `EventCallback`) for inline event editing.
2. **Debugging & Optimization (Activity 2):** Leveraged Copilot to identify and fix routing edge cases (adding `{Id:int}` route constraints and null checks for nonexistent events), add `DataAnnotations` validation rules, and prevent duplicate registrations for cleaner state updates.
3. **Advanced Features (Activity 3):** Collaborated with Copilot to design the `UserSessionService` state container, build the validated `Register.razor` form with pre-filled session data, and implement `Attendance.razor` with proper `IDisposable` event unsubscription to avoid memory leaks.
