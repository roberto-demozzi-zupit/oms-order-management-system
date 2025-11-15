# Order Management System – Regeneration Prompt & Keycloak Configuration Guide

## 1. AI Regeneration Prompt
Paste the following prompt into your AI coding assistant to regenerate the current full-stack solution (Angular + .NET + PostgreSQL + Keycloak) as implemented here:

```
Build a production-ready Order Management System with:

Stack:
- Backend: ASP.NET Core (.NET 8 or latest), EF Core (PostgreSQL), Serilog logging, AutoMapper, Repository + Unit of Work pattern, JWT Bearer auth against Keycloak.
- Frontend: Angular 18, Angular Material (M2 theming), keycloak-angular with PKCE (S256), role-based route guards.
- Auth: Keycloak realm "OMS-Realm" with realm roles: admin, supervisor, operative, customer. Two clients: "oms-frontend" (public PKCE, redirect http://localhost:4200/*) and "oms-backend" (bearer-only).
- Database: PostgreSQL with two schemas/data sets: application data and Keycloak's own DB.

Backend Requirements:
- Entities: Order (Id, Title, Description, Status, CreateDate, AssignedToUserId), Comment (Id, OrderId, Content, CreatedByUserId, CreateDate).
- DTOs: CreateOrderDto, UpdateOrderDto, UpdateOrderStatusDto, AssignOrderDto, OrderDto (includes nested CommentDto collection), CommentDto, CreateCommentDto.
- Services: OrderService (CRUD + status + assignment), CommentService (CRUD + list by order), KeycloakUserService (basic user listing if needed).
- Repositories: GenericRepository<T>, OrderRepository (with eager load comments & specialized queries), CommentRepository, UnitOfWork.
- Auth configuration: JWT Bearer against Keycloak Authority; map realm roles from access token's realm_access.roles JSON into ClaimsIdentity Role claims; NameClaimType = preferred_username.
- Middleware: Global exception handler returning problem details; structured Serilog request logging.
- Authorization: [Authorize] at controller level; fine-grained [Authorize(Roles="admin,supervisor,operative")] where needed (e.g., order status update, assignment, deletion).
- Swagger enabled in Development.

Frontend Requirements:
- Angular workspace with lazy modules: OrdersModule, UsersModule.
- Components: Orders list, order detail (show comments), order create dialog, comment list/add, users list, user create dialog, navbar with theme toggle (light/dark), shared loading spinner, confirm dialog, page header.
- Theming: Angular Material M2 light & dark theme via SCSS using m2-define-dark-theme utilities.
- Auth: keycloak-angular initialization (public client, PKCE S256), AuthGuard for protected routes, RoleGuard for role-restricted routes.
- Services: AuthService (login/logout, token roles extraction), OrderService (CRUD + status + assignment + comments), UserService (basic user operations + enable/disable), Comment operations inside OrderService or dedicated service.
- Model interfaces aligned with backend DTOs; Comment uses content + createdBy.

Keycloak Realm Expectations:
- Realm: OMS-Realm (enabled).
- Roles: admin, supervisor, operative, customer.
- Clients: oms-frontend (public, standard flow, PKCE S256, redirectUris [http://localhost:4200/*], webOrigins [http://localhost:4200]); oms-backend (bearerOnly true).
- Users: admin (admin123), supervisor1 (supervisor123), operative1 (operative123), customer1 (customer123) assigned appropriate realm roles.

Security & Claims Mapping:
- Map realm_access.roles array into Role claims at token validation time.
- Accept initial audience 'account' (disable strict audience validation) but document how to enforce audience once tokens carry oms-backend.

Infrastructure:
- Docker Compose: postgres:16-alpine + keycloak:latest. Mount realm JSON import file; create Keycloak DB via init script; start keycloak with `start-dev --import-realm`.
- Environment script (PowerShell) verifying Node, npm, Angular CLI, .NET SDK, Docker services, Keycloak availability, backend build, frontend dependencies.

Outcomes:
- Endpoints: /api/orders (CRUD, assign, status), /api/comments (create, list by order).
- Role gating: Delete & assign require admin or supervisor; status update requires admin, supervisor, or operative.
- Logging: Serilog informational logs for key actions (create order, update status, create comment).

Provide complete code (backend & frontend), configuration files, Docker Compose, realm JSON, and README summarizing setup & role matrix.
```

## 2. Automatic Keycloak Configuration (Avoiding Misconfiguration)

### Recommended Strategy
1. Idempotent Realm Import:
   - Keep a single canonical realm file: `keycloak-realm-export.json` stored under project root or `keycloak/realm/OMS-Realm.json`.
   - Mount it read-only into the container at `/opt/keycloak/data/import/OMS-Realm.json`.
   - Use `command: start-dev --import-realm` for development; for production switch to `start --import-realm` with hardened settings.
2. Pin Keycloak Version:
   - Replace `latest` with a tested tag (e.g., `quay.io/keycloak/keycloak:26.0.5`) to avoid schema drift.
3. Post-Startup Verification Script:
   - Add a lightweight container (or init job) that polls `http://keycloak:8080/health/ready` then calls the Admin REST API to verify presence of required clients/roles/users.
   - If any are missing, log a clear error (fail fast rather than silently continuing).
4. Deterministic Client & Role Provisioning:
   - Although realm import should create them, provisioning script ensures consistency if someone edits the realm manually.
   - Example provisioning steps (Admin REST):
     - Acquire admin token via password grant to `admin-cli`.
     - GET `/admin/realms/OMS-Realm/clients?clientId=oms-frontend`; if 404 create.
     - Same for `oms-backend` (bearerOnly).
     - Verify roles list; if missing create with POST `/admin/realms/OMS-Realm/roles`.
5. Audience Enforcement:
   - Create a client scope (if not already) or add protocol mapper to `oms-backend` to push its clientId into the `aud` claim.
   - Once tokens show `"aud": ["account", "oms-backend"]` re-enable `ValidateAudience = true` and set `ValidAudience = "oms-backend"`.
6. Token Role Mapper:
   - Ensure default "roles" client scope is assigned to both clients so realm roles appear in access tokens.
7. Configuration Drift Prevention:
   - Keep realm JSON under version control; changes must go through PR review.
   - Add CI check that diffs live exported realm (fetched via admin CLI) against committed file.

### Enhanced Docker Compose Snippet
```yaml
services:
  keycloak:
    image: quay.io/keycloak/keycloak:26.0.5
    container_name: oms-keycloak
    environment:
      KEYCLOAK_ADMIN: admin
      KEYCLOAK_ADMIN_PASSWORD: admin
      KC_DB: postgres
      KC_DB_URL: jdbc:postgresql://postgres:5432/keycloak
      KC_DB_USERNAME: postgres
      KC_DB_PASSWORD: postgres123
      KC_HOSTNAME_STRICT: false
      KC_HOSTNAME_STRICT_HTTPS: false
      KC_HTTP_ENABLED: true
    command: start-dev --import-realm --spi-connections-http-client-default-client-timeout=5000
    volumes:
      - ./keycloak/realm/OMS-Realm.json:/opt/keycloak/data/import/OMS-Realm.json:ro
    depends_on:
      - postgres
    ports: ["8080:8080"]
```

### Optional Provisioner (Bash Script Example)
```bash
#!/usr/bin/env bash
set -euo pipefail
KC_URL="http://keycloak:8080"
REALM="OMS-Realm"
ADMIN_TOKEN=$(curl -s -X POST "$KC_URL/realms/master/protocol/openid-connect/token" \
  -H 'Content-Type: application/x-www-form-urlencoded' \
  -d 'client_id=admin-cli&grant_type=password&username=admin&password=admin' | jq -r .access_token)

headers=( -H "Authorization: Bearer $ADMIN_TOKEN" -H 'Content-Type: application/json' )

# Ensure frontend client
if ! curl -s "$KC_URL/admin/realms/$REALM/clients?clientId=oms-frontend" "${headers[@]}" | jq -e '.[0]'; then
  curl -s -X POST "$KC_URL/admin/realms/$REALM/clients" "${headers[@]}" -d '{
    "clientId":"oms-frontend","publicClient":true,"standardFlowEnabled":true,
    "redirectUris":["http://localhost:4200/*"],"webOrigins":["http://localhost:4200"],
    "attributes":{"pkce.code.challenge.method":"S256"}
  }' >/dev/null
  echo "Created oms-frontend"
fi

# Ensure backend client
if ! curl -s "$KC_URL/admin/realms/$REALM/clients?clientId=oms-backend" "${headers[@]}" | jq -e '.[0]'; then
  curl -s -X POST "$KC_URL/admin/realms/$REALM/clients" "${headers[@]}" -d '{"clientId":"oms-backend","bearerOnly":true}' >/dev/null
  echo "Created oms-backend"
fi

# Ensure roles
for role in admin supervisor operative customer; do
  if ! curl -s "$KC_URL/admin/realms/$REALM/roles/$role" "${headers[@]}" | jq -e .name >/dev/null 2>&1; then
    curl -s -X POST "$KC_URL/admin/realms/$REALM/roles" "${headers[@]}" -d "{\"name\":\"$role\"}" >/dev/null
    echo "Created role $role"
  fi
done

echo "Keycloak provisioning complete"
```
Mount the script via volume and call it from a lightweight init container or a one-off `docker run` after `keycloak` is healthy.

## 3. Roles & Claim Mapping Explanation

### Realm Roles vs Client Roles
- Realm Roles (used here): Defined at realm level; appear under `realm_access.roles` in the access token.
- Client Roles: Namespaced per client; when included appear under `resource_access.{clientId}.roles`.
We chose realm roles for simplicity and global applicability.

### Token Structure (Sample)
```json
{
  "preferred_username": "supervisor1",
  "realm_access": {
    "roles": ["supervisor", "offline_access", "uma_authorization", "default-roles-oms-realm"]
  },
  "aud": ["account"],
  "sub": "<user-uuid>",
  "iss": "http://localhost:8080/realms/OMS-Realm"
}
```

### Mapping Strategy in .NET
1. Disable strict audience temporarily (`ValidateAudience = false`) while tokens only carry `account`.
2. On `OnTokenValidated` event parse the `realm_access` JSON string claim:
   - Extract `roles` array.
   - For each role add `Claim(ClaimTypes.Role, roleName)` to `ClaimsIdentity`.
3. ASP.NET Core Authorization then matches `[Authorize(Roles="admin,supervisor,operative")]` against added role claims.

### Hardening / Improvements
- Add Keycloak protocol mapper to include `oms-backend` in `aud`; re-enable `ValidateAudience`.
- Filter roles before adding (skip `offline_access`, `uma_authorization`, `default-roles-oms-realm`).
- Consider caching Keycloak JWKS keys aggressively; default validation already handles discovery.
- Implement token introspection fallback for edge cases (if bearer-only client usage expands).

### Example Filtered Role Mapping (Pseudo-code)
```csharp
var allowed = new HashSet<string>{"admin","supervisor","operative","customer"};
foreach (var r in roles)
  if (allowed.Contains(r)) identity.AddClaim(new Claim(ClaimTypes.Role, r));
```

## 4. Checklist to Avoid Misconfiguration
- [ ] Pin Keycloak image version
- [ ] Single authoritative realm JSON committed
- [ ] Automatic import via mounted file + `--import-realm`
- [ ] Post-start provisioner verifies clients and roles
- [ ] Audience mapper configured and enforced
- [ ] Role filtering implemented in API
- [ ] CI diff of live export vs committed file

## 5. Quick Commands
```powershell
# Recreate Keycloak with pinned version and mounted realm
docker compose down
docker compose up -d keycloak

# Run provisioner (assuming script at scripts/keycloak-provision.sh)
docker run --rm --network order-manager_oms-network -v "${PWD}/scripts:/scripts" alpine:3.20 sh -c "apk add --no-cache curl jq; /scripts/keycloak-provision.sh"
```

## 6. Developer Notes
- Tokens currently include `aud=["account"]`; enabling audience enforcement requires mapper or switching to confidential client with proper scope.
- For production, remove `start-dev` and configure TLS termination plus `KC_PROXY=edge` if behind a reverse proxy.

---
This document provides both a regeneration prompt and operational guidance to keep Keycloak consistent and authorization reliable.
