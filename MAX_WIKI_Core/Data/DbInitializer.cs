using System.Data;
using System.Data.Common;
using MAX_WIKI_Core.Models;
using MAX_WIKI_Core.Security;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace MAX_WIKI_Core.Data;

/// <summary>
/// Создаёт базу данных и таблицы при первом запуске, обновляет схему существующей
/// базы и заводит стартовую учётную запись администратора, если администраторов нет.
/// </summary>
public static class DbInitializer
{
    public const string DefaultAdminLogin = "Мудрый_МАКС";
    public const string DefaultAdminPassword = "МАКС_яхочуоттебядетей100500";
    public const string DefaultAdminDisplayName = "Мудрый МАКС";

    private const int ConnectionAttempts = 5;

    public static void Initialize(WikiDbContext db, Action<string>? log = null)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                EnsureDatabaseExists(db, log);
                db.Database.EnsureCreated();
                EnsureSchemaUpToDate(db, log);
                log?.Invoke("Схема базы данных проверена.");
                break;
            }
            catch (Exception ex) when (attempt < ConnectionAttempts)
            {
                log?.Invoke($"Попытка {attempt}/{ConnectionAttempts} подключения к MySQL не удалась: {ex.Message}. Повтор через 3 с.");
                Thread.Sleep(TimeSpan.FromSeconds(3));
            }
        }

        if (db.AdminUsers.Any()) return;

        db.AdminUsers.Add(new AdminUser
        {
            Login = DefaultAdminLogin,
            DisplayName = DefaultAdminDisplayName,
            PasswordHash = PasswordHasher.Hash(DefaultAdminPassword),
            CreatedAt = DateTime.UtcNow
        });
        db.SaveChanges();
        log?.Invoke($"Создан стартовый администратор «{DefaultAdminLogin}».");
    }

    private static void EnsureDatabaseExists(WikiDbContext db, Action<string>? log)
    {
        var connectionString = db.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        MySqlConnectionStringBuilder builder;
        try
        {
            builder = new MySqlConnectionStringBuilder(connectionString);
        }
        catch (Exception ex)
        {
            log?.Invoke("Не удалось разобрать строку подключения: " + ex.Message);
            return;
        }

        var database = builder.Database;
        if (string.IsNullOrWhiteSpace(database)) return;

        // Подключаемся к серверу без выбранной базы и создаём её при необходимости.
        builder.Database = string.Empty;
        using var connection = new MySqlConnection(builder.ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            $"CREATE DATABASE IF NOT EXISTS `{database.Replace("`", "``")}` " +
            "CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
        command.ExecuteNonQuery();

        log?.Invoke($"База данных «{database}» доступна.");
    }

    /// <summary>
    /// Догоняем схему уже существующей базы: EnsureCreated не добавляет новые колонки
    /// в уже созданные таблицы, поэтому отсутствующие колонки добавляем вручную.
    /// </summary>
    private static void EnsureSchemaUpToDate(WikiDbContext db, Action<string>? log)
    {
        var connection = db.Database.GetDbConnection();
        var openedHere = false;

        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
            openedHere = true;
        }

        try
        {
            if (!ColumnExists(connection, "Articles", "ForAdmin"))
            {
                using var alter = connection.CreateCommand();
                alter.CommandText =
                    "ALTER TABLE `Articles` ADD COLUMN `ForAdmin` tinyint(1) NOT NULL DEFAULT 0;";
                alter.ExecuteNonQuery();
                log?.Invoke("Схема обновлена: добавлена колонка Articles.ForAdmin.");
            }

            if (!IndexExists(connection, "Articles", "IX_Articles_ForAdmin"))
            {
                using var createIndex = connection.CreateCommand();
                createIndex.CommandText =
                    "CREATE INDEX `IX_Articles_ForAdmin` ON `Articles` (`ForAdmin`);";
                createIndex.ExecuteNonQuery();
                log?.Invoke("Схема обновлена: добавлен индекс IX_Articles_ForAdmin.");
            }
        }
        finally
        {
            if (openedHere) connection.Close();
        }
    }

    private static bool ColumnExists(DbConnection connection, string table, string column)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM information_schema.columns " +
            "WHERE table_schema = DATABASE() AND table_name = @tableName AND column_name = @columnName;";

        var tableParameter = command.CreateParameter();
        tableParameter.ParameterName = "@tableName";
        tableParameter.Value = table;
        command.Parameters.Add(tableParameter);

        var columnParameter = command.CreateParameter();
        columnParameter.ParameterName = "@columnName";
        columnParameter.Value = column;
        command.Parameters.Add(columnParameter);

        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }

    private static bool IndexExists(DbConnection connection, string table, string index)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM information_schema.statistics " +
            "WHERE table_schema = DATABASE() AND table_name = @tableName AND index_name = @indexName;";

        var tableParameter = command.CreateParameter();
        tableParameter.ParameterName = "@tableName";
        tableParameter.Value = table;
        command.Parameters.Add(tableParameter);

        var indexParameter = command.CreateParameter();
        indexParameter.ParameterName = "@indexName";
        indexParameter.Value = index;
        command.Parameters.Add(indexParameter);

        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }
}
