using MeetingNotesAPI.Identity;
using MeetingNotesAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeetingNotesAPI.Controllers;

/// <summary>
/// Egyéni címkék (W02): létrehozás, listázás, törlés. A megbeszélésekhez rendelés és
/// a címke szerinti szűrés a MeetingsController-ben van, mert ott van a megbeszélés
/// tulajdonjogát ellenőrző ClientKeyMiddleware.
/// </summary>
[ApiController]
[Route("api/tags")]
public sealed class TagsController(MeetingNotesAuthDbContext db) : ControllerBase
{
    // MIÉRT: nincs [Required]/[MaxLength] a mezőkön, mert az [ApiController] automatikus
    // modellvalidációja a mi kódunk előtt futna le, és a keretrendszer alapértelmezett,
    // angol nyelvű ValidationProblemDetails-t adna vissza a saját {"error": "..."} formánk helyett.
    // Emiatt a Name-et kézzel, egységesen validáljuk (lásd ValidateName lejjebb).
    // MIÉRT: string? (nem sima string), mert egy nem nullable rekord-paraméter hiányzó JSON
    // mezőnél magától a keretrendszertől ("The Name field is required.") kapna automatikus,
    // a mi formánktól eltérő hibát, még az attribútumok eltávolítása után is.
    public sealed record CreateTagRequest(string? Name);
    public sealed record RenameTagRequest(string? Name);

    private const int MaxNameLength = 30;

    // MIÉRT: a 30 karakteres korlát a projektterv explicit validációs szabálya (üres vagy >30 karakter → 400).
    private static IResult? ValidateName(string? rawName, out string name)
    {
        name = (rawName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return Results.Json(new { error = "A címke neve nem lehet üres." }, statusCode: 400);
        if (name.Length > MaxNameLength)
            return Results.Json(new { error = $"A címke neve legfeljebb {MaxNameLength} karakter lehet." }, statusCode: 400);
        return null;
    }

    /// <summary>Saját címkék listája.</summary>
    [HttpGet]
    public async Task<IResult> ListMine()
    {
        var user = RequestClient.Get(HttpContext);
        var tags = await db.Tags.AsNoTracking()
            .Where(x => x.OwnerId == user.OwnerId)
            .OrderBy(x => x.Name)
            .Select(x => new { id = x.Id, name = x.Name, time = x.CreatedAtUtc })
            .ToListAsync(HttpContext.RequestAborted);
        return Results.Ok(tags);
    }

    /// <summary>Új címke létrehozása. Azonos nevű saját címke esetén 409-et ad, nem duplikál.</summary>
    [HttpPost]
    public async Task<IResult> Create(CreateTagRequest? request, CancellationToken ct)
    {
        var user = RequestClient.Get(HttpContext);
        if (ValidateName(request?.Name, out var name) is { } invalid) return invalid;

        var dup = await FindDuplicateAsync(user.OwnerId, name, excludeId: null, ct);
        if (dup is not null)
            return Results.Json(new { error = "Ez a címke már létezik.", id = dup.Id, name = dup.Name }, statusCode: 409);

        var tag = new Tag { Id = Guid.NewGuid().ToString("N"), OwnerId = user.OwnerId, Name = name, CreatedAtUtc = DateTime.UtcNow };
        db.Tags.Add(tag);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // MIÉRT: egyidejű kérés esetén az egyedi (OwnerId, Name) index is elkaphatja a duplikációt.
            return Results.Json(new { error = "Ez a címke már létezik." }, statusCode: 409);
        }
        return Results.Json(new { id = tag.Id, name = tag.Name, time = tag.CreatedAtUtc }, statusCode: 201);
    }

    /// <summary>Saját címke átnevezése. Más felhasználó címkéjénél 403, ütköző saját névnél 409.</summary>
    [HttpPut("{id}")]
    public async Task<IResult> Rename(string id, RenameTagRequest? request, CancellationToken ct)
    {
        var user = RequestClient.Get(HttpContext);
        var tag = await db.Tags.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (tag is null) return Results.NotFound(new { error = "Nincs ilyen címke." });
        if (tag.OwnerId != user.OwnerId)
            return Results.Json(new { error = "Ez nem a saját címkéd." }, statusCode: 403);

        if (ValidateName(request?.Name, out var name) is { } invalid) return invalid;

        var dup = await FindDuplicateAsync(user.OwnerId, name, excludeId: id, ct);
        if (dup is not null)
            return Results.Json(new { error = "Ez a címke már létezik.", id = dup.Id, name = dup.Name }, statusCode: 409);

        tag.Name = name;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return Results.Json(new { error = "Ez a címke már létezik." }, statusCode: 409);
        }
        return Results.Ok(new { id = tag.Id, name = tag.Name, time = tag.CreatedAtUtc });
    }

    /// <summary>Saját címke törlése (és a hozzá tartozó megbeszélés-hozzárendelések törlése). Más felhasználó címkéjénél 403.</summary>
    [HttpDelete("{id}")]
    public async Task<IResult> Delete(string id, CancellationToken ct)
    {
        var user = RequestClient.Get(HttpContext);
        var tag = await db.Tags.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (tag is null) return Results.NotFound(new { error = "Nincs ilyen címke." });
        if (tag.OwnerId != user.OwnerId)
            return Results.Json(new { error = "Ez nem a saját címkéd." }, statusCode: 403);

        db.MeetingTags.RemoveRange(db.MeetingTags.Where(x => x.TagId == id));
        db.Tags.Remove(tag);
        await db.SaveChangesAsync(ct);
        return Results.Ok(new { message = "Címke törölve." });
    }

    // MIÉRT: a duplikáció-ellenőrzés kis- és nagybetű-érzéketlen (OrdinalIgnoreCase),
    // mert a SQLite beépített NOCASE csak az ASCII betűket kezeli, az ékezeteseket nem.
    // excludeId: átnevezésnél a saját (még régi nevű) sort nem szabad önmagával ütközőnek tekinteni.
    private async Task<Tag?> FindDuplicateAsync(string ownerId, string name, string? excludeId, CancellationToken ct)
    {
        var existing = await db.Tags.AsNoTracking()
            .Where(x => x.OwnerId == ownerId)
            .ToListAsync(ct);
        return existing.FirstOrDefault(x => x.Id != excludeId && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
