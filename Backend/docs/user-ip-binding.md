# User IPv4 binding

On `/identity/user-create`, an authorized administrator can save one IPv4 address for a user. That account can then log in, refresh tokens, and make protected requests only from that address. Clearing the field stores `NULL` and removes the IP restriction. Other authentication and permission rules still apply.

The API enforces the current database value for existing tokens. It also checks authenticated chat connections and invocations, and disconnects disallowed connections on this API instance when an administrator saves a changed binding. All roles, including administrators, follow the same rule.

## Deployment

1. Apply [`alter-AspNetUsers-add-IpAddress.sql`](../alter-AspNetUsers-add-IpAddress.sql) to the identity database **before restarting the API with this code**. It adds a nullable `NVARCHAR(15)` column and can safely be run again. Existing accounts remain unrestricted.
2. Deploy the backend and frontend. The custom `/Identity/GetToken` and `/Identity/GetRefreshToken` routes are the supported authentication routes. The unused built-in Identity endpoint mapping was removed so `/login` and `/refresh` cannot bypass this session policy.
3. For a reverse proxy on another machine, configure `ForwardedHeaders:KnownProxies` with its actual IP addresses. Set `ForwardedHeaders:ForwardLimit` to the expected number of proxy hops. Loopback proxy defaults are retained. Do not trust arbitrary forwarding headers or all peers. IIS hosting integration and any upstream proxies must preserve the correct client address.
4. Verify a test account from matching and nonmatching source IPs through the real deployment path. Keep an authorized administrator unrestricted while testing so an incorrect binding can be cleared.

An example configuration for one trusted remote proxy:

```json
"ForwardedHeaders": {
  "ForwardLimit": 1,
  "KnownProxies": ["192.168.10.5"]
}
```

Replace that example with the actual proxy address. When there is no remote proxy, leave `KnownProxies` empty. The framework's loopback trust defaults still apply.

## Address and session behavior

- Only full dotted-decimal IPv4 addresses can be saved. IPv6, CIDR/ranges, lists, ports, hostnames, and ambiguous leading-zero forms are rejected.
- If the server represents an IPv4 connection as IPv4-mapped IPv6, it is normalized to IPv4 for comparison. Localhost's `::1` is also normalized to `127.0.0.1`, so that binding works regardless of which loopback protocol the browser chooses. Other native IPv6 addresses do not match IPv4 bindings. Saved bindings still accept IPv4 only.
- Use the IP visible to the API after trusted proxy processing. An internet deployment generally sees a public/VPN egress IP, while an internally routed deployment may see a LAN IP. A binding does not identify a unique device behind a shared NAT address.
- An omitted IP property on an update preserves the current binding; explicit `null`, empty text, or whitespace clears it. The current form always submits the field.
- A rejected IP produces HTTP `401` with reason `IpAddressNotAllowed`. The browser ends that session and shows an explanation on the login page, without retrying token refresh for the denial.
- New tokens distinguish access from refresh use. Refresh now validates the current account, stamp, disabled status, and IP, and preserves the real user identity in replacement tokens. Sessions created before this deployment may require one new login when their access token expires, because older refresh tokens lack the purpose claim.
- Hub disconnection tracking is local to the API process, consistent with the existing in-memory chat connection tracking. Multiple API instances require distributed connection revocation before relying on immediate disconnection of idle connections on other instances; every new protected request and hub invocation still checks the database binding.

If a binding locks out an account, an authorized administrator can clear it. If every administrator is locked out, use the established database administration procedure to set only the affected user's `AspNetUsers.IpAddress` to `NULL`.

## Verification

Backend regression tests cover IPv4 validation, null/blank behavior, mapped addresses, trusted and untrusted forwarding, management authorization, login, refresh, security stamps, existing JWT access after changes, and active connection revocation. Run:

```powershell
dotnet test rab.Api.Tests/rab.Api.Tests.csproj
```

For the opt-in SQL persistence check, set `ROFIMS_IP_BINDING_TEST_DB` to the intended development/test identity database connection string before running the tests. It creates temporary records inside a transaction and rolls them back; without the variable, only that SQL test is skipped.

Frontend regression tests cover loading the saved IP into Edit from either API property casing, switching to an unrestricted user, the optional validator, and terminal IP rejection versus ordinary token expiry/permission failures. From `ROFIMS-Frontend`, using a Node version supported by its Angular CLI:

```powershell
npm run test:ip-binding
npm run build
```

Complete a manual create/edit/clear workflow and verify two real source IPs through the configured hosting path before production rollout. Automated forwarding tests simulate trusted and untrusted peers; they do not validate the deployment's proxy configuration.
