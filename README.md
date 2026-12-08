# Gym Takip Uygulaması

C# Windows Forms ve SQL Server ile yaptığım basit bir spor salonu üyelik takip uygulaması. Üyelik paketleri ve üyeler kaydediliyor, sonra üyelere paket tanımlanıyor.

## Özellikler

- Üyelik paketi ekleme (paket adı, ücret, süre/ay)
- Üye ekleme (ad, soyad, telefon, cinsiyet)
- Açılır listeden üye ve paket seçip üyeye paket verme
- Hangi üyenin hangi pakete sahip olduğu tablo olarak listeleniyor
- Boş ad/soyad ve seçim yapılmadan işlem yapılmasına karşı kontrol

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
- Stored procedure (üyelik listesi için)

## Formlar

| Form | Görevi |
|---|---|
| Form1 | Paket ekleme, üye ekranına geçiş |
| Form2 | Üye ekleme ve üyeye paket verme |

## Veritabanı

Veritabanının adı `GYM.sql`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLPAKET | PAKETID, PAKETAD, UCRET, SUREAY |
| TBLUYELER | UYEID, AD, SOYAD, TELEFON, CINSIYET |
| TBLUYELIK | UYEID, PAKETID |

Üyelik listesi `Uyelik` prosedürü ile çekiliyor (TBLUYELIK, TBLUYELER ve TBLPAKET tablolarını birleştiriyor).

## Çalıştırma

1. SQL Server'da `GYM.sql` veritabanını, yukarıdaki tabloları ve `Uyelik` prosedürünü oluşturun.
2. Formlardaki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. `GymTakipUygylaması.sln` dosyasını Visual Studio ile açıp çalıştırın.
