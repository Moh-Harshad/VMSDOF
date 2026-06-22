# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**VMS DoF New** — ASP.NET Web Forms portal (frontend) for the Visitor Management System used by the UAE Department of Finance. This is the user-facing application; it communicates with the backend ASMX services in `Vms_DofServices` via SOAP web service calls — pages do not query the database directly.

## Tech Stack

- VB.NET / ASP.NET Web Forms (.NET Framework 4.6.1)
- Telerik Web UI (commercial — requires license key in `Web.config`)
- Crystal Reports v13 for reporting
- OWIN / WsFederation for authentication
- QRCoder, ClosedXML, AjaxControlToolkit
- SQL Server at `192.168.3.12`, database `Vms_DofNew30062022`

## Build & Deploy

```
# Open Vms_DofNew.sln in Visual Studio and build normally, or:
msbuild website.publishproj /p:Configuration=Release
```

Deploy to IIS. Debug port is 59581. No unit test framework present.

## Architecture

All pages inherit from `BilingualPage` (in `App_Code/General/`), which handles session validation, Arabic/English switching, and CSRF protection. Pages call backend SOAP services rather than accessing the database directly.

### Service Proxy Pattern

Pages use generated SOAP clients (in `App_Code/Services/` and page-level references) to call `Vms_DofServices` endpoints:

```
*.aspx.vb (Page code-behind)
  └── SOAP client proxy (e.g. SysUsersService, VisitorService, VisitService)
        └── Vms_DofServices ASMX backend
```

### Module Layout

| Folder | Purpose |
|---|---|
| `Visits/` | Core visitor workflow — request, process, check-in/out, face verification, card print, evacuation list, dashboard |
| `VIP/` | VIP-specific visit requests, follow-up, dashboard |
| `Admin/` | Master data config — buildings, floors, rooms, gates, divisions, watchlist, email/SMS |
| `Security/` | User and group management, approval groups |
| `RPT/` | Crystal Reports viewer and report definitions |
| `Default/` | Login, NormalLogin, Logout pages |
| `UserControls/` | Reusable `.ascx` controls |
| `Handler/` | HTTP handlers |
| `Services/` | AutoComplete.asmx, EIDAService.asmx (Emirates ID card reader) |

### App_Code Structure

- **`Security/`** — Role-based access (SYSUsers, SYSGroups, SYSPrivilege, SYSForms), license validation
- **`Lookup/`** — DAL + entity classes for reference data (nationalities, document types, etc.)
- **`UTILITIES/`** — `CtlCommon` (grid binding, error handling), `SessionVariables`, `SmartSecurity`
- **`General/`** — `BilingualPage` base class, `ErrorLog`, `MySettings`, startup/auth handlers

### Key Patterns

- **All pages extend `BilingualPage`** — never bypass it for session/auth logic
- **State stored in ViewState** — page-level properties use ViewState backing
- **Bilingual UI** — Arabic/English via `App_GlobalResources` and `CultureInfo`; use existing resource keys
- **Centralized error logging** — use `CtlCommon` / `ErrorLog` for all error handling, not bare `Try/Catch` with silent swallows
- **QR codes** — generated via QRCoder for visitor cards

## Key Configuration (`Web.config`)

- `ConnectionString` name: `VMS_DofCS` (SQL Server SA user at `192.168.3.12`)
- EIDA card reader endpoint: `http://localhost:8000` (local kiosk service)
- Upload size limit: 100MB; file upload size: 1MB
- Session: InProc, 60 min timeout, HttpOnly cookies
- Auth: Windows mode with Forms fallback; OWIN WsFederation middleware active
- Security headers: HSTS, X-Frame-Options sameorigin, X-XSS-Protection
- Telerik CDN: disabled (self-hosted under `Scripts/` and `Styles/`)
- Source control: TFS at `192.168.4.16:8080`
