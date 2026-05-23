using System.Data;
using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.DataAccess;

public class DbTableService
{
    public static readonly string[] AllowedTables = { "Clients", "Tutors", "Bookings", "Favorites" };

    public async Task<DataTable> LoadTableAsync(string tableName)
    {
        if (!AllowedTables.Contains(tableName))
            throw new ArgumentOutOfRangeException(nameof(tableName));
        await using var db = new TutorSearchDbContext();

        return tableName switch
        {
            "Clients" => BuildClientsTable(await db.Clients.AsNoTracking().OrderBy(x => x.Id).ToListAsync()),
            "Tutors" => BuildTutorsTable(await db.Tutors.AsNoTracking().OrderBy(x => x.Id).ToListAsync()),
            "Bookings" => BuildBookingsTable(await db.Bookings.AsNoTracking().OrderBy(x => x.Id).ToListAsync()),
            "Favorites" => BuildFavoritesTable(await db.Favorites.AsNoTracking().OrderBy(x => x.Id).ToListAsync()),
            _ => throw new ArgumentOutOfRangeException(nameof(tableName))
        };
    }

    public async Task SaveTableAsync(DataTable table)
    {
        string tableName = table.TableName;
        if (!AllowedTables.Contains(tableName))
            throw new ArgumentOutOfRangeException(nameof(tableName));

        await using var db = new TutorSearchDbContext();
        await using var tx = await db.Database.BeginTransactionAsync();

        try
        {
            switch (tableName)
            {
                case "Clients":
                    await SaveClientsAsync(db, table);
                    break;
                case "Tutors":
                    await SaveTutorsAsync(db, table);
                    break;
                case "Bookings":
                    await SaveBookingsAsync(db, table);
                    break;
                case "Favorites":
                    await SaveFavoritesAsync(db, table);
                    break;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<DataTable> GetTutorsByCityAsync(string city)
    {
        await using var db = new TutorSearchDbContext();
        var tutors = await db.Tutors
            .AsNoTracking()
            .Where(x => x.City == city && x.ApprovalStatus == "Approved" && x.FullName != "")
            .OrderBy(x => x.PricePerHour)
            .ToListAsync();

        var table = BuildTutorsTable(tutors);
        table.TableName = "TutorsByCity";
        return table;
    }

    private static DataTable BuildClientsTable(List<Client> clients)
    {
        var table = new DataTable("Clients");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("Password", typeof(string));
        table.Columns.Add("PhotoPath", typeof(string));
        table.Columns.Add("Balance", typeof(decimal));
        table.Columns.Add("IsBlocked", typeof(bool));

        foreach (var item in clients)
            table.Rows.Add(item.Id, item.Name, item.Email, item.Password, item.PhotoPath, item.Balance, item.IsBlocked);
        return table;
    }

    private static DataTable BuildTutorsTable(List<Tutor> tutors)
    {
        var table = new DataTable("Tutors");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("ShortName", typeof(string));
        table.Columns.Add("FullName", typeof(string));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("City", typeof(string));
        table.Columns.Add("PricePerHour", typeof(decimal));
        table.Columns.Add("Experience", typeof(int));
        table.Columns.Add("ApprovalStatus", typeof(string));
        table.Columns.Add("Email", typeof(string));

        foreach (var item in tutors)
            table.Rows.Add(item.Id, item.ShortName, item.FullName, item.Description, item.City, item.PricePerHour, item.Experience, item.ApprovalStatus, item.Email);
        return table;
    }

    private static DataTable BuildBookingsTable(List<Booking> bookings)
    {
        var table = new DataTable("Bookings");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("TutorId", typeof(int));
        table.Columns.Add("SlotId", typeof(int));
        table.Columns.Add("ClientId", typeof(int));
        table.Columns.Add("ClientName", typeof(string));
        table.Columns.Add("ClientEmail", typeof(string));
        table.Columns.Add("BookedAt", typeof(DateTime));

        foreach (var item in bookings)
            table.Rows.Add(item.Id, item.TutorId, item.SlotId, item.ClientId, item.ClientName, item.ClientEmail, item.BookedAt);
        return table;
    }

    private static DataTable BuildFavoritesTable(List<Favorite> favorites)
    {
        var table = new DataTable("Favorites");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("ClientId", typeof(int));
        table.Columns.Add("TutorId", typeof(int));
        table.Columns.Add("CreatedAt", typeof(DateTime));

        foreach (var item in favorites)
            table.Rows.Add(item.Id, item.ClientId, item.TutorId, item.CreatedAt);
        return table;
    }

    private static async Task SaveClientsAsync(TutorSearchDbContext db, DataTable table)
    {
        var existing = await db.Clients.ToDictionaryAsync(x => x.Id);
        var inputIds = new HashSet<int>();
        foreach (DataRow row in table.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            var id = Convert.ToInt32(row["Id"]);
            inputIds.Add(id);
            if (!existing.TryGetValue(id, out var entity))
            {
                entity = new Client { Id = id };
                db.Clients.Add(entity);
            }

            entity.Name = Convert.ToString(row["Name"]) ?? "";
            entity.Email = Convert.ToString(row["Email"]) ?? "";
            entity.Password = Convert.ToString(row["Password"]) ?? "";
            entity.PhotoPath = Convert.ToString(row["PhotoPath"]) ?? "";
            entity.Balance = Convert.ToDecimal(row["Balance"]);
            entity.IsBlocked = Convert.ToBoolean(row["IsBlocked"]);
        }

        foreach (var entity in existing.Values.Where(x => !inputIds.Contains(x.Id)))
            db.Clients.Remove(entity);
    }

    private static async Task SaveTutorsAsync(TutorSearchDbContext db, DataTable table)
    {
        var existing = await db.Tutors.ToDictionaryAsync(x => x.Id);
        var inputIds = new HashSet<int>();
        foreach (DataRow row in table.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            var id = Convert.ToInt32(row["Id"]);
            inputIds.Add(id);
            if (!existing.TryGetValue(id, out var entity))
            {
                entity = new Tutor { Id = id };
                db.Tutors.Add(entity);
            }

            entity.ShortName = Convert.ToString(row["ShortName"]) ?? "";
            entity.FullName = Convert.ToString(row["FullName"]) ?? "";
            entity.Description = Convert.ToString(row["Description"]) ?? "";
            entity.City = Convert.ToString(row["City"]) ?? "";
            entity.PricePerHour = Convert.ToDecimal(row["PricePerHour"]);
            entity.Experience = Convert.ToInt32(row["Experience"]);
            var status = Convert.ToString(row["ApprovalStatus"]);
            if (!string.IsNullOrWhiteSpace(status))
                entity.ApprovalStatus = status;
            entity.Email = Convert.ToString(row["Email"]) ?? "";
        }

        foreach (var entity in existing.Values.Where(x => !inputIds.Contains(x.Id)))
            db.Tutors.Remove(entity);
    }

    private static async Task SaveBookingsAsync(TutorSearchDbContext db, DataTable table)
    {
        var existing = await db.Bookings.ToDictionaryAsync(x => x.Id);
        var inputIds = new HashSet<int>();
        foreach (DataRow row in table.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            var id = Convert.ToInt32(row["Id"]);
            inputIds.Add(id);
            if (!existing.TryGetValue(id, out var entity))
            {
                entity = new Booking { Id = id };
                db.Bookings.Add(entity);
            }

            entity.TutorId = Convert.ToInt32(row["TutorId"]);
            entity.SlotId = Convert.ToInt32(row["SlotId"]);
            entity.ClientId = Convert.ToInt32(row["ClientId"]);
            entity.ClientName = Convert.ToString(row["ClientName"]) ?? "";
            entity.ClientEmail = Convert.ToString(row["ClientEmail"]) ?? "";
            entity.BookedAt = Convert.ToDateTime(row["BookedAt"]);
        }

        foreach (var entity in existing.Values.Where(x => !inputIds.Contains(x.Id)))
            db.Bookings.Remove(entity);
    }

    private static async Task SaveFavoritesAsync(TutorSearchDbContext db, DataTable table)
    {
        var existing = await db.Favorites.ToListAsync();
        var existingMap = existing.ToDictionary(x => (x.ClientId, x.TutorId));
        var inputKeys = new HashSet<(int ClientId, int TutorId)>();

        foreach (DataRow row in table.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            var clientId = Convert.ToInt32(row["ClientId"]);
            var tutorId = Convert.ToInt32(row["TutorId"]);
            var key = (clientId, tutorId);
            inputKeys.Add(key);

            if (!existingMap.TryGetValue(key, out var entity))
            {
                entity = new Favorite { ClientId = clientId, TutorId = tutorId };
                db.Favorites.Add(entity);
            }

            entity.CreatedAt = Convert.ToDateTime(row["CreatedAt"]);
        }

        foreach (var entity in existing.Where(x => !inputKeys.Contains((x.ClientId, x.TutorId))))
            db.Favorites.Remove(entity);
    }
}

