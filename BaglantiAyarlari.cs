namespace veriTabani;

internal static class BaglantiAyarlari
{
    // SSMS giriş ekranındaki Server name farklıysa yalnızca bu satırı değiştirin.
    private const string Sunucu = @"BIRTEN\SQLEXPRESS";

    internal const string Dize =
        "Data Source=" + Sunucu + ";Initial Catalog=izmirkartDb;Integrated Security=True";
}
