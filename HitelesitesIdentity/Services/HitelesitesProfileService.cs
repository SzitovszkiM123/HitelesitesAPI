using System.Security.Claims;
using Duende.IdentityServer.Extensions;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using HitelesitesIdentity.Models;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesIdentity.Services;

public class HitelesitesProfileService : IProfileService
{
    private readonly HitelesitContext _context;

    public HitelesitesProfileService(HitelesitContext context)
    {
        _context = context;
    }

    public Task GetProfileDataAsync(ProfileDataRequestContext context)
        => GetProfileDataAsync(context, CancellationToken.None);

    public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
    {
        if (!TryGetUserId(context.Subject, out int userId)) return;

        // Csak a szükséges mezőt kérjük le (a jelszó hash-t nem töltjük be)
        string? loginName = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.LoginName)
            .FirstOrDefaultAsync(ct);

        if (loginName == null) return;

        // A jogosultságok a userrole / role táblából jönnek (pl. "Admin"),
        // így működik az API-n a [Authorize(Roles = "Admin")]
        List<string> roles = await _context.Userroles
            .AsNoTracking()
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role.Megnevezes)
            .ToListAsync(ct);

        context.IssuedClaims.Add(new Claim("name", loginName));
        context.IssuedClaims.AddRange(roles.Select(r => new Claim("role", r)));
    }

    public Task IsActiveAsync(IsActiveContext context)
        => IsActiveAsync(context, CancellationToken.None);

    public async Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
    {
        if (!TryGetUserId(context.Subject, out int userId))
        {
            context.IsActive = false;
            return;
        }

        // Gyors SQL EXISTS ellenőrzés a teljes rekord betöltése nélkül
        context.IsActive = await _context.Users
            .AnyAsync(u => u.Id == userId && u.Active, ct);
    }

    private static bool TryGetUserId(ClaimsPrincipal subject, out int userId)
        => int.TryParse(subject.GetSubjectId(), out userId);
}
