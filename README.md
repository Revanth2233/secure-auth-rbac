# Secure Auth & RBAC Middleware

> **ASP.NET Core · OAuth 2.0 · JWT · RBAC · C# · TanStack Router · React · TypeScript**

Reusable, production-tested OAuth 2.0 + JWT authentication layer with role-based access control enforced at the ASP.NET Core middleware level — paired with TanStack Router loader guards on the React frontend for full-stack auth coverage.

**Outcome:** Internal audit finding resolved | Full-stack auth enforcement | Self-documenting via Swagger UI

---

## 🔐 Auth Flow

```
Client (React + TanStack Router)
  │
  │  1. Login request
  ▼
ASP.NET Core Auth Endpoint
  │  Issues JWT with role claims
  │  (Billing | Reviewer | Admin)
  ▼
JWT Bearer Middleware (every request)
  │  Validates token signature
  │  Extracts role claims
  │  Returns 401/403 on failure
  ▼
RBAC Authorization Policy
  │  Enforces role at controller/action level
  │  [Authorize(Roles = "Admin,Reviewer")]
  ▼
Protected API Resources
```

**Frontend enforcement:**
```
TanStack Router (loader guards)
  │
  ├── /billing/*    → requires "Billing" role
  ├── /review/*     → requires "Reviewer" role
  └── /admin/*      → requires "Admin" role
       │
       └── Redirect to /unauthorized if JWT role claim missing
```

---

## ✨ Key Features

- **OAuth 2.0 flow** — token issuance, refresh logic, revocation
- **JWT role claims** — Billing, Reviewer, Admin roles baked into token payload
- **Middleware enforcement** — auth checked at ASP.NET Core pipeline level, not just controllers
- **TanStack Router guards** — frontend route protection via loader functions
- **Token refresh** — silent refresh before expiry, logout on failed refresh
- **Swagger UI integration** — external teams can authenticate and test without engineering support
- **Audit compliant** — resolved internal finding of excessive data access across roles

---

## 🔑 Role Matrix

| Resource | Billing | Reviewer | Admin |
|----------|---------|----------|-------|
| Submit claims | ✅ | ❌ | ✅ |
| View claims | ✅ | ✅ | ✅ |
| Approve/deny claims | ❌ | ✅ | ✅ |
| View reports | ✅ | ✅ | ✅ |
| User management | ❌ | ❌ | ✅ |
| System configuration | ❌ | ❌ | ✅ |

---

## 🗂️ Project Structure

```
secure-auth-rbac/
├── backend/
│   ├── Auth/
│   │   ├── JwtTokenService.cs        # Token generation & validation
│   │   ├── TokenRefreshService.cs    # Silent refresh logic
│   │   └── RbacAuthorizationHandler.cs
│   ├── Middleware/
│   │   └── JwtMiddleware.cs          # Pipeline-level enforcement
│   ├── Controllers/
│   │   └── AuthController.cs         # Login, refresh, logout endpoints
│   ├── Models/
│   │   ├── LoginRequest.cs
│   │   ├── TokenResponse.cs
│   │   └── UserClaims.cs
│   └── Program.cs
├── frontend/
│   ├── src/
│   │   ├── auth/
│   │   │   ├── useAuth.ts            # Auth hook with token management
│   │   │   ├── authGuard.ts          # TanStack Router loader guard
│   │   │   └── tokenRefresh.ts       # Silent refresh
│   │   └── routes/
│   │       ├── billing.tsx           # Protected: Billing role
│   │       ├── review.tsx            # Protected: Reviewer role
│   │       └── admin.tsx             # Protected: Admin role
│   └── package.json
└── README.md
```

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core Web API (C#) |
| Auth protocol | OAuth 2.0 |
| Token format | JWT (RS256) |
| Authorization | Role-based (RBAC), ASP.NET Core policies |
| API docs | Swagger / OpenAPI with JWT auth |
| Frontend | React, TypeScript |
| Routing | TanStack Router (loader guards) |

---

*Implemented across both Trinal (JWT + TanStack guards) and Newport Med India (OAuth 2.0 RBAC audit fix).*
