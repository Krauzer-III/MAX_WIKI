using MySqlConnector;

var cs = "Server=89.111.171.26;Port=3306;Database=MadMaxDb;Uid=lunka;Pwd=LUNKA!QAZxsw2;CharSet=utf8mb4;Connection Timeout=60;";
Console.OutputEncoding = System.Text.Encoding.UTF8;

using var connection = new MySqlConnection(cs);
connection.Open();

using (var delete = connection.CreateCommand())
{
    delete.CommandText = "DELETE FROM `Articles` WHERE `Title` LIKE 'Тест изображения%';";
    var affected = delete.ExecuteNonQuery();
    Console.WriteLine($"Удалено тестовых статей: {affected}");
}

using (var list = connection.CreateCommand())
{
    list.CommandText = "SELECT `Id`,`Title`,CHAR_LENGTH(`HtmlContent`) FROM `Articles` ORDER BY `Id`;";
    using var reader = list.ExecuteReader();
    Console.WriteLine("Осталось в базе:");
    while (reader.Read())
    {
        Console.WriteLine($"  id={reader.GetInt32(0)} title='{reader.GetString(1)}' htmlLen={reader.GetInt64(2)}");
    }
}
