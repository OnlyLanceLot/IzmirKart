# İzmir Kart Otomasyonu

İzmir Ekonomi Üniversitesi Algoritma ve Programlama dersi için Windows Forms örneği. Bu paket yalnızca **İzmir Kart** projesini içerir.

## Çalıştırma

1. **SSMS**’i açıp SQL Server’a Windows Authentication ile bağlanın. Girişte kullandığınız **Server name** değerini not alın.
2. SSMS’te `IzmirKart_Kurulum.sql` dosyasını açıp **Execute**’a basın. Bu dosya, yoksa `izmirkartDb` veritabanını ve `dbo.kayitTbl` tablosunu oluşturur. `id` otomatik verilir. Mevcut tabloya veya kayıtlara dokunmaz.
3. Windows’ta Visual Studio ile `IzmirKart.csproj` dosyasını açın. Makinede .NET 8 SDK ve **.NET masaüstü geliştirme** iş yükü bulunmalı. NuGet geri yüklemesinin bitmesini bekleyin.
4. `BaglantiAyarlari.cs` dosyasında **Sunucu** satırındaki `@".\SQLEXPRESS"` yerine, gerekiyorsa SSMS’teki Server name’i aynı biçimde yazın. Örnek: `@"LABPC12\SQLEXPRESS"`.
5. **F5** ile çalıştırın. İlk ekran `Form2` (Giriş Sayfası). **Kayıt Ol** bağlantısı `Form1`’i açar. Örnek bir ad ve şifreyle kayıt oluşturup kayıt ekranını kapatın. Aynı bilgilerle giriş yapınca `Form3` açılır.

## Slayttaki kod nerede?

| Güncel ders sunumu | Dosya | Metot / bölüm |
|---|---|---|
| 52–53 | `IzmirKart_Kurulum.sql`, `BaglantiAyarlari.cs` | Tablo şeması ve SQL Server bağlantısı |
| 55 | `Form1.cs` | `Form1_Load`, `button1_Click` (kayıt) |
| 56 | `Form2.cs` | `linkLabel1_LinkClicked`, `button1_Click` (giriş) |
| 58 | `Form3.cs` | `Form3_Load`, `button1_Click`–`button3_Click` (50/100/150 TL) |
| 59 | `Form3.cs` | `button4_Click` (bakiye yükleme) |
| 61–63 | `Form3.cs` | `button5_Click` (30 TL Öğrenci, 40 TL Tam, yetersiz bakiye ve biniş sonucu) |

Kayıt, giriş ve bakiye metotları sunumdaki SQL sorgularını, kontrol adlarını ve işlem sırasını korur. Sunumdaki bilgisayara özel SQL Server adı tek bir ayar dosyasına taşındı. Açılış kodu, form tasarımları ve olay bağlantıları projeyi tamamlamak için eklendi. Yerel ders demosunda örnek şifre ve kayıt kullanın.

## Sınıfta hızlı kontrol

- **Öğrenci** kartı açınca başlangıç bakiyesi **100 TL**. **50 TL** düğmesi sadece tutar kutusunu doldurur. **BAKİYE YÜKLE** ile **150 TL**, ardından **Metroya Bin** ile **120 TL** görünmeli.
- **Tam** kartla 100 TL’den bir biniş sonrası **60 TL** kalmalı. Yetersiz bakiyeyle biniş, bakiyeyi değiştirmemeli.
- Uygulamayı kapatıp aynı hesapla girince son bakiyenin geri geldiğini kontrol edin.
- Elle tutar girerken pozitif, tam TL tutarı kullanın (ders kodu `Convert.ToInt16` kullanır).
